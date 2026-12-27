using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;

namespace ChurchManagementSystem.Core
{
    public sealed class StaffMember
    {
        /// <summary>0 for someone who is not saved yet.</summary>
        public int Id { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public DateTime? BirthDate { get; set; }
        public int? Age { get; internal set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string Address { get; set; }

        /// <summary>The picture file. When changing someone, null leaves the saved picture as it is.</summary>
        public byte[] Photo { get; set; }
    }

    /// <summary>Reads and writes the people who work for the church.</summary>
    public sealed class StaffStore
    {
        public static readonly string[] Roles = { "Pastor", "Usher", "Singer", "Drummer", "Keyboard Player", "Pre-School Teacher", "Cleaner", "Groundsman" };

        /// <summary>The choice in the list for people without one of these roles.</summary>
        public const string OtherRole = "Other or not recorded";

        // Earlier screens saved a misspelled "Postor", and could save the text of an empty choice.
        private const string RoleSql = "CASE WHEN LTRIM(RTRIM(ChurchRole)) = 'Postor' THEN 'Pastor' WHEN ChurchRole LIKE '%SelectRole%' THEN '' ELSE LTRIM(RTRIM(ChurchRole)) END";
        private readonly string _connectionString;

        public StaffStore(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        /// <summary>The first column is the record number. The search looks in the name, role, phone, email and address.</summary>
        /// <param name="role">Blank for all roles, one of <see cref="Roles"/>, or <see cref="OtherRole"/>.</param>
        /// <param name="gender">Blank for both.</param>
        public DataTable List(string search, string role, string gender)
        {
            const string sql = @"SELECT s.StaffID AS ID, s.Fullname AS Name, r.Role, s.Gender, s.Mobile, s.[Physical Address] AS Address
FROM dbo.ChurchStuff s CROSS APPLY (SELECT " + RoleSql + @" AS Role) r
WHERE (@p0 = '' OR CHARINDEX(@p0, CONCAT(s.Fullname, '|', r.Role, '|', s.Mobile, '|', s.Email, '|', s.[Physical Address])) > 0)
  AND (@p1 = '' OR r.Role = @p1 OR (@p1 = @p2 AND CHARINDEX('|' + r.Role + '|', @p3) = 0))
  AND (@p4 = '' OR s.Gender = @p4)
ORDER BY s.Fullname, s.StaffID";
            return Table(sql, (search ?? "").Trim(), role ?? "", OtherRole, "|" + string.Join("|", Roles) + "|", gender ?? "");
        }

        /// <summary>Returns null when the record no longer exists.</summary>
        public StaffMember Get(int id)
        {
            StaffMember person = Read("SELECT Fullname, Gender, [Date of Birth], Age, Mobile, Email, " + RoleSql + ", [Physical Address], Picture FROM dbo.ChurchStuff WHERE StaffID = @p0", id);
            if (person != null) person.Id = id;
            return person;
        }

        /// <summary>The names of the church members, to choose from when adding staff.</summary>
        public string[] MemberNames()
        {
            return Table("SELECT DISTINCT LTRIM(RTRIM(Fullname)) FROM dbo.NewMembers WHERE LTRIM(RTRIM(Fullname)) <> ''").Rows.Cast<DataRow>().Select(r => (string)r[0]).ToArray();
        }

        /// <summary>Copies what is known about a church member. Null when there is no member with this name.</summary>
        public StaffMember FromMember(string name)
        {
            return Read("SELECT TOP (1) Fullname, Gender, Date_of_Birth, Age, Mobile, Email, '', Physical_Address, Image FROM dbo.NewMembers WHERE Fullname = @p0 ORDER BY MemberID", (name ?? "").Trim());
        }

        /// <summary>Adds someone and returns the new number. Without a picture, the one of the church member with this name is used.</summary>
        public int Add(StaffMember person)
        {
            Check(person, null);
            using (SqlConnection connection = Open())
            using (SqlTransaction transaction = connection.BeginTransaction())
            {
                // The lock stops two people from adding the same name at the same moment.
                using (SqlCommand find = Db.Command(connection, "SELECT COUNT(*) FROM dbo.ChurchStuff WITH (TABLOCKX, HOLDLOCK) WHERE Fullname = @p0", person.Name.Trim()))
                {
                    find.Transaction = transaction;
                    if ((int)find.ExecuteScalar() > 0) throw new UserMessageException("A staff member named " + person.Name.Trim() + " already exists. Please use another name, for example with a second name.");
                }

                using (var command = new SqlCommand(@"INSERT INTO dbo.ChurchStuff (Fullname, Gender, [Date of Birth], Mobile, Email, ChurchRole, [Physical Address], Picture)
VALUES (@Name, @Gender, @Birth, @Mobile, @Email, @Role, @Address,
    COALESCE(@Photo, (SELECT TOP (1) CAST(Image AS varbinary(max)) FROM dbo.NewMembers WHERE Fullname = @Name ORDER BY MemberID), 0x));
SELECT CAST(SCOPE_IDENTITY() AS int)", connection, transaction))
                {
                    Fill(command, person);
                    command.Parameters.Add("@Name", SqlDbType.VarChar, 250).Value = person.Name.Trim();
                    int id = (int)command.ExecuteScalar();
                    transaction.Commit();
                    return id;
                }
            }
        }

        /// <summary>Saves changed details. The name stays, because recording a death finds the staff record by name.</summary>
        public void Update(StaffMember person)
        {
            StaffMember old = Get(person.Id);
            if (old == null) throw Gone();
            person.Name = old.Name;
            Check(person, old);
            using (SqlConnection connection = Open())
            using (var command = new SqlCommand(@"UPDATE dbo.ChurchStuff SET Gender = @Gender, [Date of Birth] = @Birth, Mobile = @Mobile, Email = @Email, ChurchRole = @Role,
    [Physical Address] = @Address, Picture = COALESCE(@Photo, CAST(Picture AS varbinary(max)))
WHERE StaffID = @Id", connection))
            {
                Fill(command, person);
                command.Parameters.Add("@Id", SqlDbType.Int).Value = person.Id;
                if (command.ExecuteNonQuery() == 0) throw Gone();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection connection = Open())
            using (SqlCommand command = Db.Command(connection, "DELETE FROM dbo.ChurchStuff WHERE StaffID = @p0", id))
                if (command.ExecuteNonQuery() == 0) throw Gone();
        }

        private static void Check(StaffMember person, StaffMember old)
        {
            MemberStore.Need(person.Name, old?.Name, "the full name", 250);
            MemberStore.Need(person.Gender, old?.Gender, "the gender", 10);
            MemberStore.Need(person.Role, old?.Role, "the role", 250);
            MemberStore.Need(person.Mobile, old?.Mobile, "the mobile number", 20);
            MemberStore.Need(person.Address, old?.Address, "the address", 300);
            if ((person.Email ?? "").Trim().Length > 250) throw new UserMessageException("Please use at most 250 characters for the email address.");
            if (person.BirthDate > DateTime.Today) throw new UserMessageException("A date cannot be in the future.");
            if (person.Photo != null && person.Photo.Length > MemberStore.LargestPhoto) throw new UserMessageException("This picture is larger than 10 MB. Please choose a smaller one.");
            if (old == null || person.Mobile.Trim() != old.Mobile) person.Mobile = MemberStore.Phone(person.Mobile);
        }

        private static void Fill(SqlCommand command, StaffMember person)
        {
            command.Parameters.Add("@Gender", SqlDbType.VarChar, 10).Value = (person.Gender ?? "").Trim();
            command.Parameters.Add("@Birth", SqlDbType.Date).Value = (object)person.BirthDate ?? DBNull.Value;
            command.Parameters.Add("@Mobile", SqlDbType.VarChar, 20).Value = (person.Mobile ?? "").Trim();
            command.Parameters.Add("@Email", SqlDbType.VarChar, 250).Value = (person.Email ?? "").Trim();
            command.Parameters.Add("@Role", SqlDbType.VarChar, 250).Value = (person.Role ?? "").Trim();
            command.Parameters.Add("@Address", SqlDbType.VarChar, 300).Value = (person.Address ?? "").Trim();
            command.Parameters.Add("@Photo", SqlDbType.VarBinary, -1).Value = (object)person.Photo ?? DBNull.Value;
        }

        private StaffMember Read(string sql, object key)
        {
            DataTable table = Table(sql, key);
            if (table.Rows.Count == 0) return null;
            DataRow row = table.Rows[0];
            string Text(int column) => Convert.ToString(row[column], CultureInfo.InvariantCulture).Trim();
            return new StaffMember
            {
                Name = Text(0),
                Gender = Text(1),
                BirthDate = row[2] as DateTime?,
                Age = row[3] as int?,
                Mobile = Text(4),
                Email = Text(5),
                Role = Text(6),
                Address = Text(7),
                Photo = row[8] is byte[] photo && photo.Length > 0 ? photo : null
            };
        }

        private static UserMessageException Gone()
        {
            return new UserMessageException("This staff member no longer exists. Someone else may have deleted the record.");
        }

        private SqlConnection Open()
        {
            var connection = new SqlConnection(_connectionString);
            connection.Open();
            return connection;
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
