using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;

namespace ChurchManagementSystem.Core
{
    public sealed class Member
    {
        /// <summary>0 for a member who is not saved yet.</summary>
        public int Id { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public DateTime? BirthDate { get; set; }
        public DateTime? Joined { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Group { get; set; }
        public string Marital { get; set; }
        public string Address { get; set; }
        public int? Age { get; internal set; }

        /// <summary>The picture file. When saving, null leaves the saved picture as it is.</summary>
        public byte[] Photo { get; set; }
    }

    /// <summary>Which members to list.</summary>
    public sealed class MemberFilter
    {
        private readonly string text;

        private MemberFilter(string text, string[] groups, bool others = false)
        {
            this.text = text;
            Groups = groups == null ? "" : "|" + string.Join("|", groups) + "|";
            Others = others;
        }

        internal string Groups { get; }
        internal bool Others { get; }
        public override string ToString() => text;

        public static readonly MemberFilter Everyone = new MemberFilter("All groups", null);

        public static IEnumerable<MemberFilter> All()
        {
            yield return Everyone;
            yield return new MemberFilter("Bible study (adults)", MemberStore.Groups.Skip(2).ToArray());
            foreach (string group in MemberStore.Groups) yield return new MemberFilter(group, new[] { group });
            yield return new MemberFilter("Other or not recorded", MemberStore.Groups, true);
        }
    }

    /// <summary>Reads and writes church members.</summary>
    public sealed class MemberStore
    {
        /// <summary>The groups a member can belong to. The first two are the children and youth, the others attend Bible study.</summary>
        public static readonly string[] Groups = { "Junior", "Youth", "Mother", "Father", "GrandMother", "GrandFather" };

        public const int LargestPhoto = 10 * 1024 * 1024;
        private readonly string _connectionString;

        public MemberStore(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        /// <summary>The email addresses of the members, for suggestions while typing.</summary>
        public string[] EmailAddresses()
        {
            DataTable table = Table("SELECT DISTINCT LTRIM(RTRIM(Email)) FROM dbo.NewMembers WHERE Email LIKE '%_@_%' ORDER BY 1");
            var addresses = new string[table.Rows.Count];
            for (int i = 0; i < addresses.Length; i++) addresses[i] = (string)table.Rows[i][0];
            return addresses;
        }

        /// <summary>The first column is the member's number. The search looks in the name, phone, email and address.</summary>
        /// <param name="gender">Blank for both.</param>
        public DataTable List(string search, MemberFilter filter, string gender)
        {
            const string sql = @"SELECT MemberID AS ID, Fullname AS Name, Gender, Age, Stage AS [Group], Mobile, Physical_Address AS Address
FROM dbo.NewMembers
WHERE (@p0 = '' OR CHARINDEX(@p0, CONCAT(Fullname, '|', Mobile, '|', Email, '|', Physical_Address)) > 0)
  AND (@p1 = '' OR (@p2 = 0 AND CHARINDEX('|' + LTRIM(RTRIM(ISNULL(Stage, ''))) + '|', @p1) > 0) OR (@p2 = 1 AND CHARINDEX('|' + LTRIM(RTRIM(ISNULL(Stage, ''))) + '|', @p1) = 0))
  AND (@p3 = '' OR Gender = @p3)
ORDER BY Fullname, MemberID";
            return Table(sql, (search ?? "").Trim(), filter.Groups, filter.Others ? 1 : 0, gender ?? "");
        }

        /// <summary>Returns null when the member no longer exists.</summary>
        public Member Get(int id)
        {
            DataTable table = Table(@"SELECT Fullname, Gender, Date_of_Birth, Date_of_Joining, Mobile, Email, Stage, Marital, Physical_Address, Age, Image
FROM dbo.NewMembers WHERE MemberID = @p0", id);
            if (table.Rows.Count == 0) return null;
            DataRow row = table.Rows[0];
            return new Member
            {
                Id = id,
                Name = Text(row[0]),
                Gender = Text(row[1]),
                BirthDate = row[2] as DateTime?,
                Joined = SavedDate(Text(row[3])),
                Mobile = Text(row[4]),
                Email = Text(row[5]),
                Group = Text(row[6]),
                Marital = Text(row[7]),
                Address = Text(row[8]),
                Age = row[9] as int?,
                Photo = row[10] is byte[] photo && photo.Length > 0 ? photo : null
            };
        }

        /// <summary>Adds a member and returns the new number.</summary>
        public int Add(Member member)
        {
            Check(member, null);
            using (SqlConnection connection = Open())
            using (SqlTransaction transaction = connection.BeginTransaction())
            {
                // The lock stops two people from adding the same name at the same moment.
                using (SqlCommand find = Db.Command(connection, "SELECT COUNT(*) FROM dbo.NewMembers WITH (TABLOCKX, HOLDLOCK) WHERE Fullname = @p0", member.Name.Trim()))
                {
                    find.Transaction = transaction;
                    if ((int)find.ExecuteScalar() > 0) throw new UserMessageException("A member named " + member.Name.Trim() + " already exists. Please use another name, for example with a second name.");
                }

                using (var command = new SqlCommand(@"INSERT INTO dbo.NewMembers (Fullname, Gender, Date_of_Birth, Date_of_Joining, Mobile, Email, Stage, Marital, Physical_Address, Image)
VALUES (@Name, @Gender, @Birth, @Joined, @Mobile, @Email, @Group, @Marital, @Address, @Photo);
SELECT CAST(SCOPE_IDENTITY() AS int)", connection, transaction))
                {
                    Fill(command, member);
                    command.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = member.Name.Trim();
                    int id = (int)command.ExecuteScalar();
                    transaction.Commit();
                    return id;
                }
            }
        }

        /// <summary>
        /// Saves changed details. The name stays, because teachers, staff and other records find the member by name.
        /// Details that were already missing or unusual in an old record may stay that way.
        /// </summary>
        public void Update(Member member)
        {
            Member old = Get(member.Id);
            if (old == null) throw Gone();
            member.Name = old.Name;
            Check(member, old);
            using (SqlConnection connection = Open())
            using (var command = new SqlCommand(@"UPDATE dbo.NewMembers SET Gender = @Gender, Date_of_Birth = @Birth,
    Date_of_Joining = CASE WHEN @KeepJoined = 1 THEN Date_of_Joining ELSE @Joined END, Mobile = @Mobile, Email = @Email, Stage = @Group, Marital = @Marital,
    Physical_Address = @Address, Image = CASE WHEN @Photo IS NULL THEN Image ELSE @Photo END
WHERE MemberID = @Id", connection))
            {
                Fill(command, member);
                command.Parameters.Add("@KeepJoined", SqlDbType.Bit).Value = member.Joined == old.Joined;
                command.Parameters.Add("@Id", SqlDbType.Int).Value = member.Id;
                if (command.ExecuteNonQuery() == 0) throw Gone();
            }
        }

        public void Delete(int id)
        {
            if (Run("DELETE FROM dbo.NewMembers WHERE MemberID = @p0", id) == 0) throw Gone();
        }

        /// <summary>Deletes every member and returns how many there were.</summary>
        public int DeleteAll()
        {
            return Run("DELETE FROM dbo.NewMembers");
        }

        /// <summary>Members by group and gender. The last row is the total.</summary>
        public DataTable Statistics()
        {
            DataTable counts = Table("SELECT LTRIM(RTRIM(ISNULL(Stage, ''))) AS Stage, ISNULL(Gender, '') AS Gender, COUNT(*) AS Total FROM dbo.NewMembers GROUP BY LTRIM(RTRIM(ISNULL(Stage, ''))), ISNULL(Gender, '')");
            var table = new DataTable();
            table.Columns.Add("Group", typeof(string));
            foreach (string name in new[] { "Male", "Female", "Not recorded", "Total" }) table.Columns.Add(name, typeof(int));
            const string other = "Other or not recorded";
            foreach (string group in Groups.Concat(new[] { other, "Total" })) table.Rows.Add(group, 0, 0, 0, 0);
            foreach (DataRow count in counts.Rows)
            {
                string stage = Groups.FirstOrDefault(g => g.Equals((string)count[0], StringComparison.OrdinalIgnoreCase)) ?? other;
                string gender = new[] { "Male", "Female" }.FirstOrDefault(g => g.Equals(((string)count[1]).Trim(), StringComparison.OrdinalIgnoreCase)) ?? "Not recorded";
                foreach (DataRow row in table.Rows)
                {
                    if ((string)row[0] != stage && (string)row[0] != "Total") continue;
                    row[gender] = (int)row[gender] + (int)count[2];
                    row["Total"] = (int)row["Total"] + (int)count[2];
                }
            }

            return table;
        }

        public int Ushers()
        {
            return (int)Table("SELECT COUNT(*) FROM dbo.ChurchStuff WHERE ChurchRole = 'Usher'").Rows[0][0];
        }

        /// <summary>Reads a joining date, which is saved as text. Null when it is missing or cannot be read.</summary>
        public static DateTime? SavedDate(string text)
        {
            string[] formats = { "yyyy/MM/dd", "yyyy-MM-dd", "MMM d yyyy h:mmtt" };
            string plain = string.Join(" ", text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
            return DateTime.TryParseExact(plain, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date) ? date.Date : (DateTime?)null;
        }

        private static void Check(Member member, Member old)
        {
            Need(member.Name, old?.Name, "the full name", 50);
            Need(member.Mobile, old?.Mobile, "the mobile number", 20);
            Need(member.Group, old?.Group, "the group", 30);
            Need(member.Marital, old?.Marital, "the marital status", 20);
            Need(member.Address, old?.Address, "the address", 250);
            if ((member.Email ?? "").Trim().Length > 50) throw new UserMessageException("Please use at most 50 characters for the email address.");
            if (!member.BirthDate.HasValue && (old == null || old.BirthDate.HasValue)) throw new UserMessageException("Please choose the date of birth.");
            if (!member.Joined.HasValue && (old == null || old.Joined.HasValue)) throw new UserMessageException("Please choose the joining date.");
            if (member.BirthDate > DateTime.Today || member.Joined > DateTime.Today) throw new UserMessageException("A date cannot be in the future.");
            if (member.Photo != null && member.Photo.Length > LargestPhoto) throw new UserMessageException("This picture is larger than 10 MB. Please choose a smaller one.");
            if (old == null || member.Mobile.Trim() != old.Mobile.Trim()) member.Mobile = Phone(member.Mobile);
        }

        internal static string Phone(string text)
        {
            try
            {
                return UserInput.Phone(text);
            }
            catch (FormatException ex)
            {
                throw new UserMessageException(ex.Message);
            }
        }

        internal static void Need(string value, string old, string what, int longest)
        {
            if (string.IsNullOrWhiteSpace(value) && (old == null || old.Trim() != "")) throw new UserMessageException("Please fill in " + what + ".");
            if ((value ?? "").Trim().Length > longest) throw new UserMessageException("Please use at most " + longest + " characters for " + what + ".");
        }

        private static void Fill(SqlCommand command, Member member)
        {
            command.Parameters.Add("@Gender", SqlDbType.VarChar, 10).Value = Value(member.Gender);
            command.Parameters.Add("@Birth", SqlDbType.Date).Value = (object)member.BirthDate ?? DBNull.Value;
            command.Parameters.Add("@Joined", SqlDbType.VarChar, 50).Value = Value(member.Joined?.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture));
            command.Parameters.Add("@Mobile", SqlDbType.VarChar, 20).Value = Value(member.Mobile);
            command.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = Value(member.Email);
            command.Parameters.Add("@Group", SqlDbType.VarChar, 30).Value = Value(member.Group);
            command.Parameters.Add("@Marital", SqlDbType.VarChar, 20).Value = Value(member.Marital);
            command.Parameters.Add("@Address", SqlDbType.VarChar, 250).Value = Value(member.Address);
            command.Parameters.Add("@Photo", SqlDbType.VarBinary, -1).Value = (object)member.Photo ?? DBNull.Value;
        }

        private static object Value(string text)
        {
            return string.IsNullOrWhiteSpace(text) ? DBNull.Value : (object)text.Trim();
        }

        private static string Text(object value)
        {
            return value == DBNull.Value ? "" : Convert.ToString(value, CultureInfo.InvariantCulture).Trim();
        }

        private static UserMessageException Gone()
        {
            return new UserMessageException("This member no longer exists. Someone else may have deleted the record.");
        }

        private SqlConnection Open()
        {
            var connection = new SqlConnection(_connectionString);
            connection.Open();
            return connection;
        }

        private int Run(string sql, params object[] values)
        {
            using (SqlConnection connection = Open())
            using (SqlCommand command = Db.Command(connection, sql, values)) return command.ExecuteNonQuery();
        }

        private DataTable Table(string sql, params object[] values)
        {
            using (SqlConnection connection = Open())
            using (SqlDataAdapter adapter = Db.Adapter(connection, sql, values))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }
    }
}
