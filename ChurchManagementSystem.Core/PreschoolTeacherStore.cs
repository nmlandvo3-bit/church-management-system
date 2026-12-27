using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;

namespace ChurchManagementSystem.Core
{
    public sealed class PreschoolTeacher
    {
        /// <summary>0 for someone who is not saved yet.</summary>
        public int Id { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public DateTime? BirthDate { get; set; }
        public int? Age { get; internal set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Subjects { get; set; }
        public string Address { get; set; }
        public string NationalId { get; set; }
    }

    /// <summary>Reads and writes the preschool teachers. Refuses people whose role may not see these records.</summary>
    public sealed class PreschoolTeacherStore
    {
        private readonly string _connectionString;

        public PreschoolTeacherStore(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        /// <summary>The first column is the record number. The search looks in the name, subjects, phone, email and address.</summary>
        /// <param name="gender">Blank for both.</param>
        public DataTable List(string search, string gender)
        {
            const string sql = @"SELECT PreSchoolTeacherID AS ID, Fullname AS Name, Gender, Mobile, Subjects, Physical_Address AS Address FROM dbo.PreSchoolTeacher
WHERE (@p0 = '' OR CHARINDEX(@p0, CONCAT(Fullname, '|', Subjects, '|', Mobile, '|', Email, '|', Physical_Address)) > 0) AND (@p1 = '' OR Gender = @p1)
ORDER BY Fullname, PreSchoolTeacherID";
            using (SqlConnection connection = Open())
            using (SqlDataAdapter adapter = Db.Adapter(connection, sql, (search ?? "").Trim(), gender ?? "")) return Fill(adapter);
        }

        /// <summary>Returns null when the record no longer exists.</summary>
        public PreschoolTeacher Get(int id)
        {
            const string sql = "SELECT Fullname, Gender, Date_of_Birth, Age, Mobile, Email, Subjects, Physical_Address, National_Id FROM dbo.PreSchoolTeacher WHERE PreSchoolTeacherID = @p0";
            using (SqlConnection connection = Open())
            using (SqlDataAdapter adapter = Db.Adapter(connection, sql, id))
            {
                DataRow row = Fill(adapter).Rows.Cast<DataRow>().FirstOrDefault();
                if (row == null) return null;
                string Text(int column) => Convert.ToString(row[column], CultureInfo.InvariantCulture).Trim();
                return new PreschoolTeacher
                {
                    Id = id, Name = Text(0), Gender = Text(1), BirthDate = row[2] as DateTime?, Age = row[3] as int?,
                    Mobile = Text(4), Email = Text(5), Subjects = Text(6), Address = Text(7), NationalId = Text(8)
                };
            }
        }

        public int Add(PreschoolTeacher teacher)
        {
            Check(teacher, null);
            using (SqlConnection connection = Open())
            using (SqlTransaction transaction = connection.BeginTransaction())
            {
                // The lock stops two people from adding the same name at the same moment.
                using (SqlCommand find = Db.Command(connection, "SELECT COUNT(*) FROM dbo.PreSchoolTeacher WITH (TABLOCKX, HOLDLOCK) WHERE Fullname = @p0", teacher.Name.Trim()))
                {
                    find.Transaction = transaction;
                    if ((int)find.ExecuteScalar() > 0) throw new UserMessageException("A teacher named " + teacher.Name.Trim() + " already exists. Please use another name, for example with a second name.");
                }

                using (var command = new SqlCommand(@"INSERT INTO dbo.PreSchoolTeacher (Fullname, Gender, Date_of_Birth, Mobile, Email, Subjects, Physical_Address, National_Id)
VALUES (@Name, @Gender, @Birth, @Mobile, @Email, @Subjects, @Address, @National);
SELECT CAST(SCOPE_IDENTITY() AS int)", connection, transaction))
                {
                    Fill(command, teacher);
                    command.Parameters.Add("@Name", SqlDbType.VarChar, 250).Value = teacher.Name.Trim();
                    int id = (int)command.ExecuteScalar();
                    transaction.Commit();
                    return id;
                }
            }
        }

        /// <summary>Saves changed details. The name stays, because the classes and the timetable use it.</summary>
        public void Update(PreschoolTeacher teacher)
        {
            PreschoolTeacher old = Get(teacher.Id);
            if (old == null) throw Gone();
            teacher.Name = old.Name;
            Check(teacher, old);
            using (SqlConnection connection = Open())
            using (var command = new SqlCommand(@"UPDATE dbo.PreSchoolTeacher SET Gender = @Gender, Date_of_Birth = @Birth, Mobile = @Mobile, Email = @Email, Subjects = @Subjects,
    Physical_Address = @Address, National_Id = @National WHERE PreSchoolTeacherID = @Id", connection))
            {
                Fill(command, teacher);
                command.Parameters.Add("@Id", SqlDbType.Int).Value = teacher.Id;
                if (command.ExecuteNonQuery() == 0) throw Gone();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection connection = Open())
            using (SqlCommand command = Db.Command(connection, "DELETE FROM dbo.PreSchoolTeacher WHERE PreSchoolTeacherID = @p0", id))
                if (command.ExecuteNonQuery() == 0) throw Gone();
        }

        private static void Check(PreschoolTeacher teacher, PreschoolTeacher old)
        {
            // The timetable has room for 80 characters.
            MemberStore.Need(teacher.Name, old?.Name, "the full name", old == null ? 80 : 250);
            MemberStore.Need(teacher.Gender, old?.Gender, "the gender", 10);
            MemberStore.Need(teacher.NationalId, old?.NationalId, "the national ID", 20);
            MemberStore.Need(teacher.Mobile, old?.Mobile, "the mobile number", 20);
            MemberStore.Need(teacher.Subjects, old?.Subjects, "the subjects", 250);
            MemberStore.Need(teacher.Address, old?.Address, "the address", 300);
            if (!teacher.NationalId.Trim().All(c => c >= '0' && c <= '9')) throw new UserMessageException("Please use only digits for the national ID.");
            if ((teacher.Email ?? "").Trim().Length > 250) throw new UserMessageException("Please use at most 250 characters for the email address.");
            if (teacher.BirthDate > DateTime.Today) throw new UserMessageException("A date cannot be in the future.");
            if (old == null || teacher.Mobile.Trim() != old.Mobile) teacher.Mobile = MemberStore.Phone(teacher.Mobile);
        }

        private static void Fill(SqlCommand command, PreschoolTeacher teacher)
        {
            void Text(string name, int size, string value) => command.Parameters.Add(name, SqlDbType.VarChar, size).Value = (value ?? "").Trim();
            Text("@Gender", 10, teacher.Gender);
            Text("@Mobile", 20, teacher.Mobile);
            Text("@Email", 250, teacher.Email);
            Text("@Subjects", 250, teacher.Subjects);
            Text("@Address", 300, teacher.Address);
            Text("@National", 20, teacher.NationalId);
            command.Parameters.Add("@Birth", SqlDbType.Date).Value = (object)teacher.BirthDate ?? DBNull.Value;
        }

        private static UserMessageException Gone()
        {
            return new UserMessageException("This teacher no longer exists. Someone else may have deleted the record.");
        }

        private SqlConnection Open()
        {
            return PreschoolAccess.Open(_connectionString, "Your role does not allow you to see the records of preschool teachers.");
        }

        private static DataTable Fill(SqlDataAdapter adapter)
        {
            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }
    }
}
