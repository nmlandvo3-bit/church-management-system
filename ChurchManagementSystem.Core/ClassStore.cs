using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;

namespace ChurchManagementSystem.Core
{
    /// <summary>The subjects of one class: five days with four lessons.</summary>
    public sealed class Timetable
    {
        public const int Days = 5, Lessons = 4;
        public string Teacher { get; set; } = "";
        public string[,] Subjects { get; } = new string[Days, Lessons];
    }

    /// <summary>One learner in one week of the attendance register.</summary>
    public sealed class RegisterLine
    {
        public string Name { get; set; }

        /// <summary>Monday to Friday: P for present, A for absent, or blank.</summary>
        public string[] Days { get; } = { "", "", "", "", "" };

        /// <summary>Days in all other weeks.</summary>
        public int OtherPresent { get; internal set; }
        public int OtherAbsent { get; internal set; }

        public int Present => Days.Count(d => d == "P");
        public int Absent => Days.Count(d => d == "A");
    }

    /// <summary>The two preschool classes: lists, class teachers, subjects, timetables and the attendance register.</summary>
    public sealed class ClassStore
    {
        public const int MostLearners = 20;
        public static readonly string[] Classes = { "A", "B" };
        private static readonly string[] LessonColumns = Enumerable.Range(0, Timetable.Days).SelectMany(d => Enumerable.Range(1, Timetable.Lessons).Select(l => "time" + (d == 0 ? "" : d.ToString()) + l)).ToArray();
        private readonly string _connectionString;

        public ClassStore(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        // The names of the two tables are easily confused: Schooldays holds class A, and SchooldaysA holds class B.
        private static string ListOf(string name) => IsA(name) ? "dbo.Schooldays" : "dbo.SchooldaysA";
        private static string TeachersOf(string name) => IsA(name) ? "dbo.ClassATeacher" : "dbo.ClassBTeacher";

        private static bool IsA(string name)
        {
            if (!Classes.Contains(name)) throw new ArgumentOutOfRangeException(nameof(name));
            return name == "A";
        }

        /// <summary>The number in the class, the name, and whether the child has an admission record.</summary>
        public DataTable Learners(string className)
        {
            return Read(c => Table(c, "SELECT s.Class_ID AS [No.], s.Name, CASE WHEN EXISTS (SELECT 1 FROM dbo.NewAdmissions n WHERE n.Fullname = s.Name) THEN 'Admitted' ELSE 'No admission record' END AS Admission FROM " +
                ListOf(className) + " s ORDER BY s.Name, s.Class_ID"));
        }

        /// <summary>Admitted learners who are not in a class yet.</summary>
        public string[] WithoutClass()
        {
            return Names("SELECT DISTINCT n.Fullname FROM dbo.NewAdmissions n WHERE NOT EXISTS (SELECT 1 FROM dbo.Schooldays a WHERE a.Name = n.Fullname) AND NOT EXISTS (SELECT 1 FROM dbo.SchooldaysA b WHERE b.Name = n.Fullname) ORDER BY n.Fullname");
        }

        /// <summary>Puts an admitted learner in a class, with the next free number.</summary>
        public void AddLearner(string className, string name)
        {
            name = (name ?? "").Trim();
            if (name == "") throw new UserMessageException("Please choose a learner.");
            if (name.Length > 50) throw new UserMessageException("This name is longer than the 50 characters that a class list can hold.");
            Change(command =>
            {
                int Count(string sql) => Convert.ToInt32(Run(command, sql, name).ExecuteScalar());

                // Locks both lists, always in this order, so that two people cannot add the same child or a 21st one.
                if (Count("SELECT (SELECT COUNT(*) FROM dbo.Schooldays WITH (TABLOCKX, HOLDLOCK) WHERE Name = @p0) + (SELECT COUNT(*) FROM dbo.SchooldaysA WITH (TABLOCKX, HOLDLOCK) WHERE Name = @p0)") > 0)
                    throw new UserMessageException(name + " is already in a class.");
                if (Count("SELECT COUNT(*) FROM dbo.NewAdmissions WHERE Fullname = @p0") == 0) throw new UserMessageException(name + " has no admission record. Please admit the child first.");
                if (Count("SELECT COUNT(*) FROM " + ListOf(className)) >= MostLearners) throw new UserMessageException("Class " + className + " is full. A class has at most " + MostLearners + " learners.");
                Run(command, "INSERT INTO " + ListOf(className) + " (Class_ID, Name, Class) SELECT ISNULL(MAX(Class_ID), 0) + 1, @p0, @p1 FROM " + ListOf(className), name, className).ExecuteNonQuery();
            });
        }

        public void RemoveLearner(string className, int number)
        {
            Change(command =>
            {
                if (Run(command, "DELETE FROM " + ListOf(className) + " WHERE Class_ID = @p0", number).ExecuteNonQuery() == 0) throw new UserMessageException("This learner is no longer in the class.");
            });
        }

        /// <summary>Empties both class lists and returns how many learners there were.</summary>
        public int EmptyLists()
        {
            int count = 0;
            Change(command => count = Run(command, "DELETE FROM dbo.Schooldays").ExecuteNonQuery() + Run(command, "DELETE FROM dbo.SchooldaysA").ExecuteNonQuery());
            return count;
        }

        public string[] ClassTeachers(string className)
        {
            return Names("SELECT DISTINCT name FROM " + TeachersOf(className) + " ORDER BY name");
        }

        /// <summary>The names of all preschool teachers, to choose from.</summary>
        public string[] TeacherNames()
        {
            return Names("SELECT DISTINCT Fullname FROM dbo.PreSchoolTeacher ORDER BY Fullname");
        }

        public void AddClassTeacher(string className, string name)
        {
            name = (name ?? "").Trim();
            if (name == "") throw new UserMessageException("Please choose a teacher.");
            if (name.Length > 100) throw new UserMessageException("Please use at most 100 characters for the name.");
            Change(command =>
            {
                if ((int)Run(command, "SELECT COUNT(*) FROM " + TeachersOf(className) + " WITH (TABLOCKX, HOLDLOCK) WHERE name = @p0", name).ExecuteScalar() > 0)
                    throw new UserMessageException(name + " is already a teacher of class " + className + ".");
                Run(command, "INSERT INTO " + TeachersOf(className) + " (name) VALUES (@p0)", name).ExecuteNonQuery();
            });
        }

        public void RemoveClassTeacher(string className, string name)
        {
            Change(command => Run(command, "DELETE FROM " + TeachersOf(className) + " WHERE name = @p0", name).ExecuteNonQuery());
        }

        public string[] Subjects()
        {
            return Names("SELECT DISTINCT Subject_Names FROM dbo.PreSchoolSubjects WHERE LTRIM(RTRIM(Subject_Names)) <> '' ORDER BY Subject_Names");
        }

        public void AddSubject(string name)
        {
            name = (name ?? "").Trim();
            if (name == "") throw new UserMessageException("Please type the name of the subject.");
            if (name.Length > 50) throw new UserMessageException("Please use at most 50 characters for the subject.");
            Change(command =>
            {
                if ((int)Run(command, "SELECT COUNT(*) FROM dbo.PreSchoolSubjects WITH (TABLOCKX, HOLDLOCK) WHERE Subject_Names = @p0", name).ExecuteScalar() > 0) throw new UserMessageException("The subject " + name + " already exists.");
                Run(command, "INSERT INTO dbo.PreSchoolSubjects (Subject_Names) VALUES (@p0)", name).ExecuteNonQuery();
            });
        }

        /// <summary>Deletes subjects from the list. Saved timetables keep them.</summary>
        public void DeleteSubjects(IEnumerable<string> names)
        {
            Change(command =>
            {
                foreach (string name in names) Run(command, "DELETE FROM dbo.PreSchoolSubjects WHERE LTRIM(RTRIM(Subject_Names)) = @p0", name).ExecuteNonQuery();
            });
        }

        /// <summary>Returns null when the class has no timetable.</summary>
        public Timetable GetTimetable(string className)
        {
            IsA(className);
            DataTable table = Read(c => Table(c, "SELECT TOP (1) classteacher, " + string.Join(", ", LessonColumns) + " FROM dbo.PreTimeTable WHERE classroom = @p0", className));
            if (table.Rows.Count == 0) return null;
            var result = new Timetable { Teacher = Text(table.Rows[0][0]) };
            for (int i = 0; i < LessonColumns.Length; i++) result.Subjects[i / Timetable.Lessons, i % Timetable.Lessons] = Text(table.Rows[0][i + 1]);
            return result;
        }

        /// <summary>Saves the timetable of a class in place of the earlier one.</summary>
        public void SaveTimetable(string className, Timetable timetable)
        {
            IsA(className);
            string teacher = (timetable.Teacher ?? "").Trim();
            if (teacher == "") throw new UserMessageException("Please choose the class teacher.");
            if (teacher.Length > 80) throw new UserMessageException("Please use at most 80 characters for the class teacher.");
            string[] subjects = timetable.Subjects.Cast<string>().Select(s => (s ?? "").Trim()).ToArray();
            if (subjects.All(s => s == "")) throw new UserMessageException("Please choose at least one subject.");
            object[] values = subjects.Concat(new[] { teacher, className }).ToArray<object>();
            Change(command =>
            {
                Run(command, "SELECT COUNT(*) FROM dbo.PreTimeTable WITH (TABLOCKX, HOLDLOCK)").ExecuteScalar();
                if (Run(command, "UPDATE dbo.PreTimeTable SET " + string.Join(", ", LessonColumns.Select((c, i) => c + " = @p" + i)) + ", classteacher = @p20 WHERE classroom = @p21", values).ExecuteNonQuery() > 0) return;
                Run(command, "INSERT INTO dbo.PreTimeTable (" + string.Join(", ", LessonColumns) + ", classteacher, classroom) VALUES (" + string.Join(", ", values.Select((v, i) => "@p" + i)) + ")", values).ExecuteNonQuery();
            });
        }

        public void DeleteTimetable(string className)
        {
            Change(command => Run(command, "DELETE FROM dbo.PreTimeTable WHERE classroom = @p0", className).ExecuteNonQuery());
        }

        /// <summary>The Monday of the week that a date belongs to.</summary>
        public static DateTime MondayOf(DateTime date)
        {
            return date.Date.AddDays(-(((int)date.DayOfWeek + 6) % 7));
        }

        /// <summary>Everyone on the class list, and others with a record in this week.</summary>
        public RegisterLine[] Week(string className, DateTime monday)
        {
            string[] listed = Names("SELECT DISTINCT Name FROM " + ListOf(className) + " ORDER BY Name");
            List<Saved> saved = Read(c => Records(c, null, className));
            DateTime week = MondayOf(monday);
            var lines = new List<RegisterLine>();
            foreach (string name in listed.Concat(saved.Where(s => s.Week == week).Select(s => s.Name)).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(n => n, StringComparer.CurrentCultureIgnoreCase))
            {
                var line = new RegisterLine { Name = name };
                foreach (IGrouping<string, Saved> one in saved.Where(s => Same(s.Name, name)).GroupBy(s => s.Week?.ToString("s") ?? s.Start))
                {
                    // The same week could be saved twice by the earlier screen. It counts once.
                    Saved record = one.Last();
                    if (record.Week == week) record.Days.CopyTo(line.Days, 0);
                    else
                    {
                        line.OtherPresent += record.Present;
                        line.OtherAbsent += record.Absent;
                    }
                }

                lines.Add(line);
            }

            return lines.ToArray();
        }

        /// <summary>Saves one week of a class. Lines without a change are left alone. Returns how many learners were saved.</summary>
        public int SaveWeek(string className, DateTime monday, IEnumerable<RegisterLine> lines)
        {
            IsA(className);
            DateTime week = MondayOf(monday);
            RegisterLine[] all = lines.ToArray();
            for (int day = 0; day < 5; day++)
            {
                if (all.Any(l => l.Days[day] != "" && l.Days[day] != "P" && l.Days[day] != "A")) throw new UserMessageException("Please use only P for present and A for absent.");
                if (week.AddDays(day) > DateTime.Today && all.Any(l => l.Days[day] != "")) throw new UserMessageException("Days in the future cannot be marked.");
            }

            int count = 0;
            Change(command =>
            {
                Run(command, "SELECT COUNT(*) FROM dbo.Register WITH (TABLOCKX, HOLDLOCK)").ExecuteScalar();
                List<Saved> saved = Records(command.Connection, command.Transaction, className).Where(s => s.Week == week).ToList();
                foreach (RegisterLine line in all)
                {
                    Saved[] old = saved.Where(s => Same(s.Name, line.Name)).ToArray();
                    if (old.Length == 0 ? line.Present + line.Absent == 0 : old.All(s => s.Days.SequenceEqual(line.Days))) continue;
                    count++;
                    object[] days = line.Days.Cast<object>().Concat(new object[] { line.Present, line.Absent, className, line.Name }).ToArray();
                    foreach (string start in old.Select(s => s.Start).Distinct())
                        Run(command, "UPDATE dbo.Register SET monday = @p0, tuesday = @p1, wednesday = @p2, thursday = @p3, friday = @p4, present = @p5, absent1 = @p6 WHERE class = @p7 AND LTRIM(RTRIM(name)) = @p8 AND weekstart = @p9",
                            days.Concat(new object[] { start }).ToArray()).ExecuteNonQuery();
                    if (old.Length == 0)
                        Run(command, "INSERT INTO dbo.Register (monday, tuesday, wednesday, thursday, friday, present, absent1, class, name, weekstart, weekend) VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9, @p10)",
                            days.Concat(new object[] { Date(week), Date(week.AddDays(4)) }).ToArray()).ExecuteNonQuery();
                }
            });
            return count;
        }

        /// <summary>Deletes one week of a class and returns the number of records.</summary>
        public int DeleteWeek(string className, DateTime monday)
        {
            int count = 0;
            Change(command =>
            {
                Run(command, "SELECT COUNT(*) FROM dbo.Register WITH (TABLOCKX, HOLDLOCK)").ExecuteScalar();
                foreach (string start in Records(command.Connection, command.Transaction, className).Where(s => s.Week == MondayOf(monday)).Select(s => s.Start).Distinct())
                    count += Run(command, "DELETE FROM dbo.Register WHERE class = @p0 AND weekstart = @p1", className, start).ExecuteNonQuery();
            });
            return count;
        }

        /// <summary>Deletes the whole register of a class and returns the number of records.</summary>
        public int DeleteRegister(string className)
        {
            IsA(className);
            int count = 0;
            Change(command => count = Run(command, "DELETE FROM dbo.Register WHERE class = @p0", className).ExecuteNonQuery());
            return count;
        }

        private sealed class Saved
        {
            public string Name, Start;
            public DateTime? Week;
            public string[] Days;
            public int Present, Absent;
        }

        private static List<Saved> Records(SqlConnection connection, SqlTransaction transaction, string className)
        {
            DataTable table = Table(connection, transaction, "SELECT name, weekstart, monday, tuesday, wednesday, thursday, friday, present, absent1 FROM dbo.Register WHERE class = @p0 AND LTRIM(RTRIM(name)) <> ''", className);
            return table.Rows.Cast<DataRow>().Select(row =>
            {
                string[] days = Enumerable.Range(2, 5).Select(i => Text(row[i]).ToUpperInvariant()).Select(d => d == "P" || d == "A" ? d : "").ToArray();
                bool marked = days.Any(d => d != "");
                DateTime? start = LearnerStore.SavedDate(Text(row[1]));

                // Earlier, the start could be any day. A weekend belongs to the week that follows.
                if (start?.DayOfWeek == DayOfWeek.Saturday || start?.DayOfWeek == DayOfWeek.Sunday) start = start.Value.AddDays(2);
                return new Saved
                {
                    Name = Text(row[0]), Start = (string)row[1], Week = start.HasValue ? MondayOf(start.Value) : (DateTime?)null, Days = days,
                    Present = marked ? days.Count(d => d == "P") : (int)row[7],
                    Absent = marked ? days.Count(d => d == "A") : (int)row[8]
                };
            }).ToList();
        }

        private static bool Same(string one, string other) => string.Equals(one, other, StringComparison.OrdinalIgnoreCase);
        private static string Text(object value) => Convert.ToString(value, CultureInfo.InvariantCulture).Trim();
        private static string Date(DateTime date) => date.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);

        private string[] Names(string sql)
        {
            return Read(c => Table(c, sql)).Rows.Cast<DataRow>().Select(r => Text(r[0])).Where(n => n != "").Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        }

        /// <summary>Refuses people whose role may not see the classes. The database refuses changes by itself.</summary>
        private T Read<T>(Func<SqlConnection, T> work)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (SqlCommand allowed = Db.Command(connection, "SELECT CASE WHEN dbo.IsChurchProgram() = 1 AND dbo.UserLevel('PreschoolClasses') < 1 THEN 0 ELSE 1 END"))
                    if ((int)allowed.ExecuteScalar() == 0) throw new UserMessageException("Your role does not allow you to see the preschool classes.");
                return work(connection);
            }
        }

        private void Change(Action<SqlCommand> work)
        {
            Read(connection =>
            {
                using (SqlTransaction transaction = connection.BeginTransaction())
                using (var command = new SqlCommand { Connection = connection, Transaction = transaction })
                {
                    work(command);
                    transaction.Commit();
                    return 0;
                }
            });
        }

        private static SqlCommand Run(SqlCommand command, string sql, params object[] values)
        {
            Db.SetText(command, sql, values);
            return command;
        }

        private static DataTable Table(SqlConnection connection, string sql, params object[] values) => Table(connection, null, sql, values);

        private static DataTable Table(SqlConnection connection, SqlTransaction transaction, string sql, params object[] values)
        {
            using (SqlDataAdapter adapter = Db.Adapter(connection, sql, values))
            {
                adapter.SelectCommand.Transaction = transaction;
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }
    }
}
