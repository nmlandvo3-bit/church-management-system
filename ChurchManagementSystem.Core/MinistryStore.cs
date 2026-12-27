using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace ChurchManagementSystem.Core
{
    public enum MinistryView { Services, Absences, Baptisms, Converts, Deaths, Teachers, Summary }

    /// <summary>The details of a new record. Each kind of record uses some of them.</summary>
    public sealed class MinistryRecord
    {
        /// <summary>The person, or the name of a service.</summary>
        public string Name { get; set; }

        /// <summary>The day of the service, absence, baptism, conversion or death.</summary>
        public DateTime Date { get; set; }
        public string Gender { get; set; }
        public string Age { get; set; }
        public DateTime? BirthDate { get; set; }
        public DateTime? Joined { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Class { get; set; }

        /// <summary>The pastor, or the preacher of a service.</summary>
        public string Pastor { get; set; }
        public string Scripture { get; set; }
        public string Venue { get; set; }
        public string Reason { get; set; }
        public string CertificateId { get; set; }

        /// <summary>Times are written as 09:30.</summary>
        public string StartTime { get; set; }
        public string EndTime { get; set; }
    }

    /// <summary>Church services, absences, baptisms, converts, deaths and teachers.</summary>
    public sealed class MinistryStore
    {
        /// <summary>The hidden column with the values that identify a record. Pass it to Delete.</summary>
        public const string Key = "Key";

        public static readonly string[] Classes = { "Junior Teacher", "Youth Teacher", "Bible Study Teacher" };

        private readonly string _connectionString;

        public MinistryStore(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        /// <summary>Newest first; teachers by name. The search looks in everything shown.</summary>
        /// <param name="month">Any day in the month, or null for all. Teachers have no month.</param>
        /// <param name="teacherClass">Blank for all. Used for teachers only.</param>
        public DataTable List(MinistryView view, string search, DateTime? month, string teacherClass = "")
        {
            string[] columns;
            string sql;
            Func<DataRow, object[]> show;
            Func<DataRow, DateTime?> date;
            int keys = 1;
            switch (view)
            {
                case MinistryView.Services:
                    columns = new[] { "Service", "Preacher", "Scripture", "Date", "Start", "End" };
                    sql = "SELECT ServiceID, Service_Name, Preacher, Scripture, Service_Date, StartTime, EndTime FROM dbo.AECChurchServices ORDER BY Service_Date DESC, StartTime";
                    date = r => r[4] as DateTime?;
                    show = r => new object[] { r[1], r[2], r[3], Day(date(r)), r[5], r[6] };
                    break;
                case MinistryView.Absences:
                    columns = new[] { "Name", "Mobile", "Date", "Sunday", "Reason", "Address" };
                    sql = "SELECT Name, Number, Date, Month, Address, Sunday, [Reason of Absence] FROM dbo.ChurchAbsence ORDER BY Name";
                    date = r => SavedDay(r[2], r[3]);
                    show = r => new object[] { r[0], r[1], Day(date(r)) ?? Words(r[2], r[3]), r[5], r[6], r[4] };
                    keys = 7;
                    break;
                case MinistryView.Baptisms:
                    columns = new[] { "Name", "Age", "Pastor", "Venue", "Date" };
                    sql = "SELECT Name, Age, Postor, Vanue, Month, [Day of Baptism] FROM dbo.Baptised ORDER BY Name";
                    date = r => SavedDay(r[5], r[4]);
                    show = r => new object[] { r[0], r[1], r[2], r[3], Day(date(r)) ?? Words(r[5], r[4]) };
                    keys = 6;
                    break;
                case MinistryView.Converts:
                    columns = new[] { "Name", "Age", "Pastor", "Scripture", "Address", "Date" };
                    sql = "SELECT Name, Age, Address, Postor, Scripture, [Convert Month], [Day Of Converting] FROM dbo.Converts ORDER BY Name";
                    date = r => SavedDay(r[6], r[5]);
                    show = r => new object[] { r[0], r[1], r[3], r[4], r[2], Day(date(r)) ?? Words(r[6], r[5]) };
                    keys = 7;
                    break;
                case MinistryView.Deaths:
                    columns = new[] { "Name", "Age", "Born", "Joined", "Address", "Certificate", "Date" };
                    sql = "SELECT Name, Age, [Date of Birth], Address, [Month of Death], [Date of Joining], [Certificate ID], [Day of Death] FROM dbo.Deaths ORDER BY Name";
                    date = r => SavedDay(r[7], r[4]);
                    show = r => new object[] { r[0], r[1], WithoutTime(r[2]), WithoutTime(r[5]), r[3], (int)r[6] == 0 ? "" : r[6], Day(date(r)) ?? Words(r[7], r[4]) };
                    keys = 8;
                    break;
                case MinistryView.Teachers:
                    columns = new[] { "Name", "Class", "Gender", "Born", "Mobile", "Email", "Address" };
                    sql = "SELECT TeacherID, Fullname, Gender, Date_of_Birth, Mobile, Email, Class, Physical_Address FROM dbo.ChurchTeacher ORDER BY Fullname";
                    date = r => null;
                    show = r => new object[] { r[1], r[6], r[2], WithoutTime(r[3]), r[4], r[5], r[7] };
                    break;
                default: throw new ArgumentOutOfRangeException(nameof(view));
            }

            var table = new DataTable();
            table.Columns.Add(Key, typeof(object));
            foreach (string column in columns) table.Columns.Add(column, typeof(string));
            string text = (search ?? "").Trim();
            IEnumerable<DataRow> rows = Table(sql).Rows.Cast<DataRow>();
            if (view != MinistryView.Teachers) rows = rows.OrderByDescending(r => date(r) ?? DateTime.MinValue);
            foreach (DataRow row in rows)
            {
                string[] cells = show(row).Select(c => Convert.ToString(c, CultureInfo.InvariantCulture).Trim()).ToArray();
                if (text != "" && !cells.Any(c => c.IndexOf(text, StringComparison.CurrentCultureIgnoreCase) >= 0)) continue;
                if (view == MinistryView.Teachers)
                {
                    if (!string.IsNullOrEmpty(teacherClass) && !cells[1].Equals(teacherClass, StringComparison.OrdinalIgnoreCase)) continue;
                }
                else if (month.HasValue && (date(row)?.Year != month.Value.Year || date(row)?.Month != month.Value.Month))
                {
                    continue;
                }

                table.Rows.Add(new object[] { row.ItemArray.Take(keys).ToArray() }.Concat(cells).ToArray());
            }

            return table;
        }

        /// <summary>Totals of one month and of all records. Baptisms, converts and deaths count each name once.</summary>
        public DataTable Summary(DateTime month)
        {
            var table = new DataTable();
            table.Columns.Add("Record", typeof(string));
            table.Columns.Add("Month", typeof(int));
            table.Columns.Add("All", typeof(int));
            foreach (MinistryView view in new[] { MinistryView.Baptisms, MinistryView.Converts, MinistryView.Deaths, MinistryView.Services, MinistryView.Absences })
            {
                int Count(DateTime? when)
                {
                    DataTable list = List(view, "", when);
                    if (view == MinistryView.Services || view == MinistryView.Absences) return list.Rows.Count;
                    return list.Rows.Cast<DataRow>().Select(r => (string)r["Name"]).Distinct(StringComparer.OrdinalIgnoreCase).Count();
                }

                table.Rows.Add(view == MinistryView.Services ? "Church services" : view.ToString(), Count(month), Count(null));
            }

            return table;
        }

        /// <summary>The names of all members, to choose from.</summary>
        public string[] MemberNames()
        {
            return Table("SELECT DISTINCT Fullname FROM dbo.NewMembers WHERE Fullname <> '' ORDER BY Fullname").Rows.Cast<DataRow>().Select(r => ((string)r[0]).Trim()).ToArray();
        }

        /// <summary>The member with this name, or null when there is none or more than one.</summary>
        public Member FindMember(string name)
        {
            DataTable found = Table("SELECT MemberID FROM dbo.NewMembers WHERE Fullname = @p0", (name ?? "").Trim());
            return found.Rows.Count == 1 ? new MemberStore(_connectionString).Get((int)found.Rows[0][0]) : null;
        }

        public void Add(MinistryView view, MinistryRecord r)
        {
            Need(r.Name, view == MinistryView.Services ? "the name of the service" : "the full name", view == MinistryView.Teachers ? 250 : 50);
            string name = r.Name.Trim();
            if (view == MinistryView.Services)
            {
                if (r.Date < new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)) throw new UserMessageException("A service cannot be added for an earlier month.");
            }
            else if (r.Date > DateTime.Today)
            {
                throw new UserMessageException("The date cannot be in the future.");
            }

            string day = r.Date.ToString("dd", CultureInfo.InvariantCulture), month = r.Date.ToString("MMMM yyyy", CultureInfo.InvariantCulture);
            switch (view)
            {
                case MinistryView.Services:
                    Need(r.Pastor, "the preacher", 50);
                    Need(r.Scripture, "the scripture", 70);
                    Need(r.StartTime, "the start time", 20);
                    Need(r.EndTime, "the end time", 20);
                    Run("INSERT INTO dbo.AECChurchServices (Service_Name, Preacher, Scripture, Service_Date, StartTime, EndTime) VALUES (@p0, @p1, @p2, @p3, @p4, @p5)",
                        name, r.Pastor.Trim(), r.Scripture.Trim(), r.Date.Date, r.StartTime, r.EndTime);
                    break;
                case MinistryView.Absences:
                    string mobile = Phone(r.Mobile);
                    Need(r.Address, "the address", 250);
                    Need(r.Reason, "the reason", 50);
                    if (r.Date.DayOfWeek != DayOfWeek.Sunday) throw new UserMessageException("Absence is recorded for Sundays. Please choose a Sunday.");
                    if (List(view, "", r.Date).Rows.Cast<DataRow>().Any(old => name.Equals((string)old["Name"], StringComparison.OrdinalIgnoreCase) && (string)old["Date"] == Day(r.Date)))
                        throw new UserMessageException("The absence of " + name + " on " + Day(r.Date) + " is already recorded.");
                    Run("INSERT INTO dbo.ChurchAbsence (Name, Number, Date, Month, Address, Sunday, [Reason of Absence]) VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6)",
                        name, mobile, day, month, r.Address.Trim(), "Sunday " + ((r.Date.Day - 1) / 7 + 1), r.Reason.Trim());
                    break;
                case MinistryView.Baptisms:
                    string baptismAge = Age(r.Age);
                    Need(r.Pastor, "the pastor", 50);
                    Need(r.Venue, "the venue", 50);
                    AddOnce(name, "SELECT COUNT(*) FROM dbo.Baptised WITH (TABLOCKX, HOLDLOCK) WHERE Name = @p0",
                        "INSERT INTO dbo.Baptised (Name, Age, Postor, Vanue, Month, [Day of Baptism]) VALUES (@p0, @p1, @p2, @p3, @p4, @p5)",
                        name, baptismAge, r.Pastor.Trim(), r.Venue.Trim(), month, day);
                    break;
                case MinistryView.Converts:
                    string convertAge = Age(r.Age);
                    Need(r.Pastor, "the pastor", 50);
                    Need(r.Scripture, "the scripture", 50);
                    Need(r.Address, "the address", 250);
                    AddOnce(name, "SELECT COUNT(*) FROM dbo.Converts WITH (TABLOCKX, HOLDLOCK) WHERE Name = @p0",
                        "INSERT INTO dbo.Converts (Name, Age, Address, Postor, Scripture, [Convert Month], [Day Of Converting]) VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6)",
                        name, convertAge, r.Address.Trim(), r.Pastor.Trim(), r.Scripture.Trim(), month, day);
                    break;
                case MinistryView.Deaths:
                    AddDeath(name, r, month, day);
                    break;
                case MinistryView.Teachers:
                    Need(r.Gender, "the gender", 10);
                    string phone = Phone(r.Mobile);
                    Need(r.Class, "the class", 250);
                    Need(r.Address, "the address", 300);
                    if ((r.Email ?? "").Trim().Length > 250) throw new UserMessageException("Please use at most 250 characters for the email address.");
                    AddOnce(name, "SELECT COUNT(*) FROM dbo.ChurchTeacher WITH (TABLOCKX, HOLDLOCK) WHERE Fullname = @p0",
                        "INSERT INTO dbo.ChurchTeacher (Fullname, Gender, Date_of_Birth, Mobile, Email, Class, Physical_Address) VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6)",
                        name, r.Gender, Day(r.BirthDate) ?? "", phone, (r.Email ?? "").Trim(), r.Class, r.Address.Trim());
                    break;
                default: throw new ArgumentOutOfRangeException(nameof(view));
            }
        }

        /// <summary>Records the death and removes the person from the members and the staff. All of it happens, or nothing.</summary>
        private void AddDeath(string name, MinistryRecord r, string month, string day)
        {
            string age = Age(r.Age);
            if (!r.BirthDate.HasValue) throw new UserMessageException("Please choose the date of birth.");
            if (!r.Joined.HasValue) throw new UserMessageException("Please choose the joining date.");
            if (r.BirthDate > r.Date) throw new UserMessageException("The date of birth cannot be after the date of death.");
            Need(r.Address, "the address", 250);
            int certificate = 0;
            if (!string.IsNullOrWhiteSpace(r.CertificateId) && !int.TryParse(r.CertificateId.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out certificate))
                throw new UserMessageException("The certificate number can have digits only, and at most 2147483647.");
            AddOnce(name, "SELECT COUNT(*) FROM dbo.Deaths WITH (TABLOCKX, HOLDLOCK) WHERE Name = @p0",
                "INSERT INTO dbo.Deaths (Name, Age, [Date of Birth], Address, [Month of Death], [Date of Joining], [Certificate ID], [Day of Death]) VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7)",
                (connection, transaction) =>
                {
                    int Remove(string sql)
                    {
                        using (SqlCommand command = Db.Command(connection, sql, name))
                        {
                            command.Transaction = transaction;
                            return command.ExecuteNonQuery();
                        }
                    }

                    if (Remove("DELETE FROM dbo.NewMembers WHERE Fullname = @p0") > 1 || Remove("DELETE FROM dbo.ChurchStuff WHERE Fullname = @p0") > 1)
                        throw new UserMessageException("More than one person is named " + name + ", so the right record cannot be found. Nothing was changed.");
                },
                name, age, Day(r.BirthDate), r.Address.Trim(), month, Day(r.Joined), certificate, day);
        }

        /// <summary>Deletes one record.</summary>
        /// <param name="key">The value of the Key column in the list.</param>
        public void Delete(MinistryView view, object key)
        {
            string sql;
            switch (view)
            {
                case MinistryView.Services: sql = "DELETE FROM dbo.AECChurchServices WHERE ServiceID = @p0"; break;
                case MinistryView.Teachers: sql = "DELETE FROM dbo.ChurchTeacher WHERE TeacherID = @p0"; break;

                // These tables have no record number, so every value must match.
                case MinistryView.Absences: sql = "DELETE TOP (1) FROM dbo.ChurchAbsence WHERE Name = @p0 AND Number = @p1 AND Date = @p2 AND Month = @p3 AND Address = @p4 AND Sunday = @p5 AND [Reason of Absence] = @p6"; break;
                case MinistryView.Baptisms: sql = "DELETE TOP (1) FROM dbo.Baptised WHERE Name = @p0 AND Age = @p1 AND Postor = @p2 AND Vanue = @p3 AND Month = @p4 AND [Day of Baptism] = @p5"; break;
                case MinistryView.Converts: sql = "DELETE TOP (1) FROM dbo.Converts WHERE Name = @p0 AND Age = @p1 AND Address = @p2 AND Postor = @p3 AND Scripture = @p4 AND [Convert Month] = @p5 AND [Day Of Converting] = @p6"; break;
                case MinistryView.Deaths: sql = "DELETE TOP (1) FROM dbo.Deaths WHERE Name = @p0 AND Age = @p1 AND [Date of Birth] = @p2 AND Address = @p3 AND [Month of Death] = @p4 AND [Date of Joining] = @p5 AND [Certificate ID] = @p6 AND [Day of Death] = @p7"; break;
                default: throw new ArgumentOutOfRangeException(nameof(view));
            }

            if (Run(sql, (object[])key) == 0) throw new UserMessageException("This record no longer exists. Someone else may have deleted it.");
        }

        /// <summary>Deletes every record of one kind and returns how many there were.</summary>
        public int DeleteAll(MinistryView view)
        {
            switch (view)
            {
                case MinistryView.Services: return Run("DELETE FROM dbo.AECChurchServices");
                case MinistryView.Absences: return Run("DELETE FROM dbo.ChurchAbsence");
                case MinistryView.Baptisms: return Run("DELETE FROM dbo.Baptised");
                case MinistryView.Converts: return Run("DELETE FROM dbo.Converts");
                case MinistryView.Deaths: return Run("DELETE FROM dbo.Deaths");
                case MinistryView.Teachers: return Run("DELETE FROM dbo.ChurchTeacher");
                default: throw new ArgumentOutOfRangeException(nameof(view));
            }
        }

        private static string Day(DateTime? date)
        {
            return date?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        private static string Words(object day, object month)
        {
            return (day.ToString().Trim() + " " + month.ToString().Trim()).Trim();
        }

        /// <summary>The day and the month are saved as two texts, such as "05" and "December 2026".</summary>
        private static DateTime? SavedDay(object day, object month)
        {
            string text = Words(day, month);
            foreach (CultureInfo culture in new[] { CultureInfo.InvariantCulture, CultureInfo.CurrentCulture })
            {
                if (DateTime.TryParseExact(text, "d MMMM yyyy", culture, DateTimeStyles.None, out DateTime date)) return date;
            }

            return null;
        }

        /// <summary>Earlier versions saved dates with a time, such as 12/5/1990 12:00:00 AM. The rest is shown as it was written.</summary>
        private static string WithoutTime(object text)
        {
            return Regex.Replace(text.ToString().Trim(), @"\s+(12:00:00 AM|00:00:00|0:00:00)$", "", RegexOptions.IgnoreCase);
        }

        private static void Need(string value, string what, int longest)
        {
            if (string.IsNullOrWhiteSpace(value)) throw new UserMessageException("Please fill in " + what + ".");
            if (value.Trim().Length > longest) throw new UserMessageException("Please use at most " + longest + " characters for " + what + ".");
        }

        private static string Age(string text)
        {
            Need(text, "the age", 50);
            if (int.TryParse(text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out int age) && age <= 130) return age.ToString(CultureInfo.InvariantCulture);
            throw new UserMessageException("Please enter the age as a whole number, for example 34.");
        }

        private static string Phone(string text)
        {
            Need(text, "the mobile number", 20);
            try
            {
                return UserInput.Phone(text);
            }
            catch (FormatException ex)
            {
                throw new UserMessageException(ex.Message);
            }
        }

        private void AddOnce(string name, string find, string insert, params object[] values)
        {
            AddOnce(name, find, insert, null, values);
        }

        private void AddOnce(string name, string find, string insert, Action<SqlConnection, SqlTransaction> also, params object[] values)
        {
            using (SqlConnection connection = Open())
            using (SqlTransaction transaction = connection.BeginTransaction())
            using (SqlCommand command = Db.Command(connection, find, name))
            {
                command.Transaction = transaction;
                if ((int)command.ExecuteScalar() > 0) throw new UserMessageException(name + " is already in this list. Please use another name, for example with a second name.");
                Db.SetText(command, insert, values);
                command.ExecuteNonQuery();
                also?.Invoke(connection, transaction);
                transaction.Commit();
            }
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
