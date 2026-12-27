using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;

namespace ChurchManagementSystem.Core
{
    /// <summary>A parent, a guardian, or someone who may collect the child.</summary>
    public sealed class LearnerContact
    {
        public string Name { get; set; } = "";
        public string Mobile { get; set; } = "";
        public string Work { get; set; } = "";
        public string Address { get; set; } = "";

        public bool IsEmpty => Values.All(v => v == "");
        public bool CanBeCalled => Values[0] != "" && (Values[1] != "" || Values[2] != "");
        internal string[] Values => new[] { Name, Mobile, Work, Address }.Select(v => (v ?? "").Trim()).ToArray();
    }

    public sealed class Learner
    {
        /// <summary>0 for a child who is not saved yet.</summary>
        public int Id { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public DateTime? BirthDate { get; set; }
        public int? Age { get; internal set; }
        public string Medical { get; set; }
        public string Nationality { get; set; }
        public DateTime? Admitted { get; set; }
        public string Town { get; set; }
        public string BirthCertificate { get; set; }

        /// <summary>The picture file. When changing a learner, null leaves the saved picture as it is.</summary>
        public byte[] Photo { get; set; }
        public LearnerContact Mother { get; set; } = new LearnerContact();
        public LearnerContact Father { get; set; } = new LearnerContact();
        public LearnerContact Guardian { get; set; } = new LearnerContact();

        /// <summary>Someone else who may collect the child. Only the name and mobile number are saved.</summary>
        public LearnerContact Collector { get; set; } = new LearnerContact();
    }

    /// <summary>Reads and writes preschool learners with their parents and guardians. Refuses people whose role may not see these records.</summary>
    public sealed class LearnerStore
    {
        private const string ContactColumns = "mom, mmobile, mworkmobile, momaddres, dad, dmobile, dworkmobile, dadaddres, guardname, guardnumber, guardworkno, guardaddres, OtherpeopleName, OtherpeopleNumber";
        private readonly string _connectionString;

        public LearnerStore(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        /// <summary>The first column is the record number. The search looks in the child's and the parents' names, phones, town and birth certificate.</summary>
        /// <param name="gender">Blank for both.</param>
        public DataTable List(string search, string gender)
        {
            const string sql = @"SELECT n.AdmissionID AS ID, n.Fullname AS Name, n.Gender, n.Age, n.Physical_Address AS Town,
    CASE WHEN d.mmobile <> '' THEN d.mmobile WHEN d.dmobile <> '' THEN d.dmobile ELSE ISNULL(d.guardnumber, '') END AS [Parent's phone]
FROM dbo.NewAdmissions n OUTER APPLY (SELECT TOP (1) * FROM dbo.AdditionalDetails a WHERE a.childname = n.Fullname) d
WHERE (@p0 = '' OR CHARINDEX(@p0, CONCAT(n.Fullname, '|', n.Physical_Address, '|', n.Child_ID, '|', d.mom, '|', d.dad, '|', d.guardname, '|', d.mmobile, '|', d.dmobile, '|', d.guardnumber)) > 0)
  AND (@p1 = '' OR n.Gender = @p1)
ORDER BY n.Fullname, n.AdmissionID";
            using (SqlConnection connection = Open())
            using (SqlDataAdapter adapter = Db.Adapter(connection, sql, (search ?? "").Trim(), gender ?? "")) return Fill(adapter);
        }

        /// <summary>Returns null when the record no longer exists.</summary>
        public Learner Get(int id)
        {
            using (SqlConnection connection = Open()) return Get(connection, null, id);
        }

        private static Learner Get(SqlConnection connection, SqlTransaction transaction, int id)
        {
            const string sql = "SELECT n.Fullname, n.Gender, n.Date_of_Birth, n.Age, n.Medical, n.Nationality, n.Date_of_Admission, n.Physical_Address, n.Child_ID, n.Picture, " + ContactColumns +
                " FROM dbo.NewAdmissions n OUTER APPLY (SELECT TOP (1) * FROM dbo.AdditionalDetails a WHERE a.childname = n.Fullname) d WHERE n.AdmissionID = @p0";
            using (SqlDataAdapter adapter = Db.Adapter(connection, sql, id))
            {
                adapter.SelectCommand.Transaction = transaction;
                DataTable table = Fill(adapter);
                if (table.Rows.Count == 0) return null;
                DataRow row = table.Rows[0];
                string Text(int column) => Convert.ToString(row[column], CultureInfo.InvariantCulture).Trim();
                LearnerContact Contact(int first) => new LearnerContact { Name = Text(first), Mobile = Text(first + 1), Work = Text(first + 2), Address = Text(first + 3) };
                return new Learner
                {
                    Id = id,
                    Name = Text(0),
                    Gender = Text(1),
                    BirthDate = row[2] as DateTime?,
                    Age = row[3] as int?,
                    Medical = Text(4),
                    Nationality = Text(5),
                    Admitted = SavedDate(Text(6)),
                    Town = Text(7),
                    BirthCertificate = Text(8),
                    Photo = row[9] is byte[] photo && photo.Length > 0 ? photo : null,
                    Mother = Contact(10),
                    Father = Contact(14),
                    Guardian = Contact(18),
                    Collector = new LearnerContact { Name = Text(22), Mobile = Text(23) }
                };
            }
        }

        /// <summary>Adds a learner with the parents and guardians, and returns the new number.</summary>
        public int Add(Learner learner)
        {
            Check(learner, null);
            return InTransaction((connection, transaction) =>
            {
                // The lock stops two people from adding the same name at the same moment.
                using (SqlCommand find = Command(connection, transaction, "SELECT COUNT(*) FROM dbo.NewAdmissions WITH (TABLOCKX, HOLDLOCK) WHERE Fullname = @p0", learner.Name.Trim()))
                    if ((int)find.ExecuteScalar() > 0) throw new UserMessageException("A learner named " + learner.Name.Trim() + " already exists. Please use another name, for example with a second name.");

                using (var command = new SqlCommand(@"INSERT INTO dbo.NewAdmissions (Fullname, Picture, Gender, Date_of_Birth, Medical, Nationality, Date_of_Admission, Physical_Address, Child_ID)
VALUES (@Name, COALESCE(@Photo, 0x), @Gender, @Birth, @Medical, @Nationality, @Admitted, @Town, @Certificate);
SELECT CAST(SCOPE_IDENTITY() AS int)", connection, transaction))
                {
                    Fill(command, learner);
                    command.Parameters.Add("@Name", SqlDbType.VarChar, 250).Value = learner.Name.Trim();
                    int id = (int)command.ExecuteScalar();
                    SaveContacts(connection, transaction, learner);
                    return id;
                }
            });
        }

        /// <summary>Saves changed details. The name stays, because the class lists and the register find the child by name.</summary>
        public void Update(Learner learner)
        {
            InTransaction((connection, transaction) =>
            {
                Learner old = Get(connection, transaction, learner.Id);
                if (old == null) throw Gone();
                learner.Name = old.Name;
                Check(learner, old);
                using (var command = new SqlCommand(@"UPDATE dbo.NewAdmissions SET Gender = @Gender, Date_of_Birth = @Birth, Medical = @Medical, Nationality = @Nationality,
    Date_of_Admission = CASE WHEN @KeepAdmitted = 1 THEN Date_of_Admission ELSE @Admitted END, Physical_Address = @Town, Child_ID = @Certificate,
    Picture = COALESCE(@Photo, CAST(Picture AS varbinary(max)))
WHERE AdmissionID = @Id", connection, transaction))
                {
                    Fill(command, learner);
                    command.Parameters.Add("@KeepAdmitted", SqlDbType.Bit).Value = learner.Admitted == old.Admitted;
                    command.Parameters.Add("@Id", SqlDbType.Int).Value = learner.Id;
                    if (command.ExecuteNonQuery() == 0) throw Gone();
                }

                if (!Contacts(learner).SequenceEqual(Contacts(old))) SaveContacts(connection, transaction, learner);
                return 0;
            });
        }

        /// <summary>Deletes a learner together with the details of the parents and guardians.</summary>
        public void Delete(int id)
        {
            InTransaction((connection, transaction) =>
            {
                using (SqlCommand contacts = Command(connection, transaction, @"DELETE d FROM dbo.AdditionalDetails d JOIN dbo.NewAdmissions n ON n.Fullname = d.childname
WHERE n.AdmissionID = @p0 AND NOT EXISTS (SELECT 1 FROM dbo.NewAdmissions other WHERE other.Fullname = n.Fullname AND other.AdmissionID <> n.AdmissionID)", id)) contacts.ExecuteNonQuery();
                using (SqlCommand learner = Command(connection, transaction, "DELETE FROM dbo.NewAdmissions WHERE AdmissionID = @p0", id))
                    if (learner.ExecuteNonQuery() == 0) throw Gone();
                return 0;
            });
        }

        /// <summary>Deletes every learner with the parents and guardians, and returns how many learners there were.</summary>
        public int DeleteAll()
        {
            return InTransaction((connection, transaction) =>
            {
                using (SqlCommand contacts = Command(connection, transaction, "DELETE FROM dbo.AdditionalDetails")) contacts.ExecuteNonQuery();
                using (SqlCommand learners = Command(connection, transaction, "DELETE FROM dbo.NewAdmissions")) return learners.ExecuteNonQuery();
            });
        }

        /// <summary>Reads an admission date. Earlier screens saved it as text such as "05 September 2022".</summary>
        public static DateTime? SavedDate(string text)
        {
            DateTime? date = MemberStore.SavedDate(text);
            if (date.HasValue) return date;
            foreach (CultureInfo culture in new[] { CultureInfo.InvariantCulture, CultureInfo.CurrentCulture })
                if (DateTime.TryParse(text, culture, DateTimeStyles.None, out DateTime found)) return found.Date;
            return null;
        }

        private static string[] Contacts(Learner learner)
        {
            return learner.Mother.Values.Concat(learner.Father.Values).Concat(learner.Guardian.Values).Concat(learner.Collector.Values.Take(2)).ToArray();
        }

        private static void SaveContacts(SqlConnection connection, SqlTransaction transaction, Learner learner)
        {
            object[] values = Contacts(learner).Concat(new[] { learner.Name.Trim() }).ToArray<object>();
            string[] columns = ContactColumns.Split(new[] { ", " }, StringSplitOptions.None);
            string set = string.Join(", ", columns.Select((c, i) => c + " = @p" + i));
            using (SqlCommand update = Command(connection, transaction, "UPDATE dbo.AdditionalDetails SET " + set + " WHERE childname = @p14", values))
                if (update.ExecuteNonQuery() > 0) return;
            string places = string.Join(", ", columns.Select((c, i) => "@p" + i));
            using (SqlCommand insert = Command(connection, transaction, "INSERT INTO dbo.AdditionalDetails (" + ContactColumns + ", childname) VALUES (" + places + ", @p14)", values)) insert.ExecuteNonQuery();
        }

        private static void Check(Learner learner, Learner old)
        {
            MemberStore.Need(learner.Name, old?.Name, "the child's full name", 200);
            MemberStore.Need(learner.Gender, old?.Gender, "the gender", 10);
            if (!learner.BirthDate.HasValue) throw new UserMessageException("Please choose the date of birth.");
            MemberStore.Need(learner.Nationality, old?.Nationality, "the nationality", 30);
            if (!learner.Admitted.HasValue && (old == null || old.Admitted.HasValue)) throw new UserMessageException("Please choose the date of admission.");
            MemberStore.Need(learner.Town, old?.Town, "the town or city", 250);
            if (learner.BirthDate > DateTime.Today || learner.Admitted > DateTime.Today) throw new UserMessageException("A date cannot be in the future.");
            if (learner.Admitted < learner.BirthDate && (old == null || learner.Admitted != old.Admitted || learner.BirthDate != old.BirthDate)) throw new UserMessageException("The admission cannot be before the date of birth.");
            Fits(learner.Medical, "the medical information", 150);
            Fits(learner.BirthCertificate, "the birth certificate number", 50);
            if (learner.Photo != null && learner.Photo.Length > MemberStore.LargestPhoto) throw new UserMessageException("This picture is larger than 10 MB. Please choose a smaller one.");

            Check(learner.Mother, old?.Mother, "the mother");
            Check(learner.Father, old?.Father, "the father");
            Check(learner.Guardian, old?.Guardian, "the guardian");
            Check(learner.Collector, old?.Collector, "the other person who may collect the child");
            bool Reachable(Learner child) => child.Mother.CanBeCalled || child.Father.CanBeCalled || child.Guardian.CanBeCalled;
            if (!Reachable(learner) && (old == null || Reachable(old))) throw new UserMessageException("Please fill in the name and a phone number of at least one parent or guardian.");
        }

        private static void Check(LearnerContact contact, LearnerContact old, string who)
        {
            // Unusual details in an old record may stay as they are.
            if (contact.IsEmpty || (old != null && contact.Values.SequenceEqual(old.Values))) return;
            if (contact.Values[0] == "") throw new UserMessageException("Please fill in the name of " + who + ".");
            Fits(contact.Name, "the name of " + who, 200);
            Fits(contact.Address, "the address of " + who, 250);
            contact.Mobile = Phone(contact.Mobile, old?.Mobile, who);
            contact.Work = Phone(contact.Work, old?.Work, who);
        }

        private static string Phone(string number, string old, string who)
        {
            number = (number ?? "").Trim();
            if (number == "" || number == old) return number;
            try
            {
                return UserInput.Phone(number);
            }
            catch (FormatException ex)
            {
                throw new UserMessageException("Phone number of " + who + ": " + ex.Message);
            }
        }

        private static void Fits(string value, string what, int longest)
        {
            if ((value ?? "").Trim().Length > longest) throw new UserMessageException("Please use at most " + longest + " characters for " + what + ".");
        }

        private static void Fill(SqlCommand command, Learner learner)
        {
            command.Parameters.Add("@Gender", SqlDbType.VarChar, 10).Value = (learner.Gender ?? "").Trim();
            command.Parameters.Add("@Birth", SqlDbType.Date).Value = learner.BirthDate.Value;
            command.Parameters.Add("@Medical", SqlDbType.VarChar, 150).Value = (learner.Medical ?? "").Trim();
            command.Parameters.Add("@Nationality", SqlDbType.VarChar, 30).Value = (learner.Nationality ?? "").Trim();
            command.Parameters.Add("@Admitted", SqlDbType.VarChar, 150).Value = learner.Admitted?.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture) ?? "";
            command.Parameters.Add("@Town", SqlDbType.VarChar, 250).Value = (learner.Town ?? "").Trim();
            command.Parameters.Add("@Certificate", SqlDbType.VarChar, 50).Value = (learner.BirthCertificate ?? "").Trim();
            command.Parameters.Add("@Photo", SqlDbType.VarBinary, -1).Value = (object)learner.Photo ?? DBNull.Value;
        }

        private static UserMessageException Gone()
        {
            return new UserMessageException("This learner no longer exists. Someone else may have deleted the record.");
        }

        private SqlConnection Open()
        {
            return PreschoolAccess.Open(_connectionString, "Your role does not allow you to see the records of preschool learners.");
        }

        private static SqlCommand Command(SqlConnection connection, SqlTransaction transaction, string sql, params object[] values)
        {
            SqlCommand command = Db.Command(connection, sql, values);
            command.Transaction = transaction;
            return command;
        }

        private T InTransaction<T>(Func<SqlConnection, SqlTransaction, T> work)
        {
            using (SqlConnection connection = Open())
            using (SqlTransaction transaction = connection.BeginTransaction())
            {
                T result = work(connection, transaction);
                transaction.Commit();
                return result;
            }
        }

        private static DataTable Fill(SqlDataAdapter adapter)
        {
            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }
    }
}
