using System;
using System.Data;
using System.Linq;
using ChurchManagementSystem.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChurchManagementSystem.Tests
{
    [TestClass]
    public class ClassStoreTests
    {
        private static readonly DateTime Week = new DateTime(2025, 9, 1);
        private readonly ClassStore store = new ClassStore(TestDatabase.As("Preschool Administrator"));
        private readonly PreschoolTeacherStore teachers = new PreschoolTeacherStore(TestDatabase.As("Preschool Administrator"));

        [TestInitialize]
        public void Empty()
        {
            TestDatabase.Scalar("DELETE FROM Schooldays; DELETE FROM SchooldaysA; DELETE FROM ClassATeacher; DELETE FROM ClassBTeacher; DELETE FROM Register; DELETE FROM PreTimeTable; DELETE FROM PreSchoolSubjects; DELETE FROM PreSchoolTeacher; DELETE FROM NewAdmissions");
        }

        private static void Admit(params string[] names)
        {
            foreach (string name in names)
                TestDatabase.Scalar("INSERT NewAdmissions(Fullname, Picture, Gender, Date_of_Birth, Medical, Nationality, Date_of_Admission, Physical_Address) VALUES('" + name.Replace("'", "''") + "', 0x, 'Male', '2021-01-01', '', 'x', '', 'x')");
        }

        private static void Refused(string part, Action action)
        {
            StringAssert.Contains(Assert.ThrowsException<UserMessageException>(action).Message, part);
        }

        private string List(string className) => string.Join(",", store.Learners(className).Rows.Cast<DataRow>().Select(r => r[0] + " " + r[1]));

        private RegisterLine Line(string name, string days, string className = "A", DateTime? week = null)
        {
            RegisterLine line = store.Week(className, week ?? Week).Single(l => l.Name == name);
            for (int i = 0; i < 5; i++) line.Days[i] = days[i] == '-' ? "" : days[i].ToString();
            return line;
        }

        [TestMethod]
        public void A_learner_is_in_one_class_only_and_gets_the_next_number()
        {
            Admit("Ann O'Neil", "Ben", "Cid");
            store.AddLearner("A", "Ann O'Neil");
            store.AddLearner("A", " ben ");
            store.AddLearner("B", "Cid");
            Assert.AreEqual("1 Ann O'Neil,2 ben|1 Cid", List("A") + "|" + List("B"));
            Assert.AreEqual("A 2", TestDatabase.Scalar("SELECT MAX(Class) + ' ' + CAST(COUNT(*) AS varchar(5)) FROM Schooldays"));
            Refused("already in a class", () => store.AddLearner("B", "BEN"));
            Refused("no admission record", () => store.AddLearner("B", "Unknown"));
            Refused("choose a learner", () => store.AddLearner("B", " "));
            Assert.AreEqual(0, store.WithoutClass().Length);
            store.RemoveLearner("A", 1);
            Refused("no longer", () => store.RemoveLearner("A", 1));
            Assert.AreEqual("Ann O'Neil", store.WithoutClass().Single());
            Assert.AreEqual(2, store.EmptyLists());
        }

        [TestMethod]
        public void A_class_has_at_most_twenty_learners_of_its_own()
        {
            TestDatabase.Scalar("INSERT Schooldays(Class_ID, Name, Class) SELECT TOP (20) ROW_NUMBER() OVER (ORDER BY object_id), CONCAT('L', object_id), 'A' FROM sys.all_objects");
            Admit("Late");
            Refused("full", () => store.AddLearner("A", "Late"));
            store.AddLearner("B", "Late");
            Assert.AreEqual("No admission record", store.Learners("A").Rows[0]["Admission"]);
            Assert.AreEqual("Admitted", store.Learners("B").Rows[0]["Admission"]);
        }

        [TestMethod]
        public void Class_teachers_and_subjects_are_kept_once()
        {
            store.AddClassTeacher("A", "Ms O'Dlamini");
            store.AddClassTeacher("B", "Ms O'Dlamini");
            Refused("already a teacher", () => store.AddClassTeacher("A", "ms o'dlamini "));
            store.RemoveClassTeacher("A", "Ms O'Dlamini");
            Assert.AreEqual("0 1", store.ClassTeachers("A").Length + " " + store.ClassTeachers("B").Length);
            store.AddSubject("Maths");
            store.AddSubject("Shapes");
            Refused("already exists", () => store.AddSubject(" maths"));
            Refused("type the name", () => store.AddSubject(""));
            store.DeleteSubjects(new[] { "Maths" });
            Assert.AreEqual("Shapes", string.Join(",", store.Subjects()));
        }

        [TestMethod]
        public void Every_lesson_of_the_timetable_comes_back_in_its_place()
        {
            Assert.IsNull(store.GetTimetable("A"));
            var timetable = new Timetable { Teacher = "Ms D" };
            Refused("at least one subject", () => store.SaveTimetable("A", timetable));
            for (int d = 0; d < 5; d++)
                for (int l = 0; l < 4; l++) timetable.Subjects[d, l] = "S" + d + l;
            store.SaveTimetable("A", timetable);
            timetable.Teacher = "Mr E";
            timetable.Subjects[4, 3] = "";
            store.SaveTimetable("A", timetable);
            Timetable saved = store.GetTimetable("A");
            Assert.AreEqual("Mr E|" + string.Join(",", timetable.Subjects.Cast<string>()), saved.Teacher + "|" + string.Join(",", saved.Subjects.Cast<string>()));
            Assert.AreEqual("1 S02 S12 S42", TestDatabase.Scalar("SELECT CONCAT(COUNT(*), ' ', MAX(time3), ' ', MAX(time13), ' ', MAX(time43)) FROM PreTimeTable"));
            Assert.IsNull(store.GetTimetable("B"));
            timetable.Teacher = " ";
            Refused("class teacher", () => store.SaveTimetable("A", timetable));
            store.DeleteTimetable("A");
            Assert.IsNull(store.GetTimetable("A"));
        }

        [TestMethod]
        public void The_register_counts_days_and_saves_only_changes()
        {
            Admit("Ann", "Ben");
            store.AddLearner("A", "Ann");
            store.AddLearner("A", "Ben");
            Assert.AreEqual(1, store.SaveWeek("A", Week.AddDays(2), new[] { Line("Ann", "PPAP-"), Line("Ben", "-----") }));
            Assert.AreEqual("2025/09/01 2025/09/05 3 1", TestDatabase.Scalar("SELECT CONCAT(weekstart, ' ', weekend, ' ', present, ' ', absent1) FROM Register"));
            Assert.AreEqual(0, store.SaveWeek("A", Week, new[] { Line("Ann", "PPAP-") }));
            Assert.AreEqual(2, store.SaveWeek("A", Week, new[] { Line("Ann", "AAAAA"), Line("Ben", "P----") }));
            store.SaveWeek("A", Week.AddDays(7), new[] { Line("Ann", "PPPPP", week: Week.AddDays(7)) });
            RegisterLine next = store.Week("A", Week.AddDays(7)).Single(l => l.Name == "Ann");
            Assert.AreEqual("5 0 0 5", string.Join(" ", next.Present, next.Absent, next.OtherPresent, next.OtherAbsent));
            Assert.AreEqual(0, store.Week("B", Week).Length);
            Assert.AreEqual(2, store.DeleteWeek("A", Week));
            Assert.AreEqual(0, store.DeleteRegister("B"));
            Assert.AreEqual(1, store.DeleteRegister("A"));
        }

        [TestMethod]
        public void Wrong_marks_and_future_days_are_refused()
        {
            Admit("Ann");
            store.AddLearner("A", "Ann");
            Refused("only P", () => store.SaveWeek("A", Week, new[] { Line("Ann", "X----") }));
            Refused("future", () => store.SaveWeek("A", DateTime.Today.AddDays(7), new[] { Line("Ann", "P----") }));
            Assert.AreEqual(0, TestDatabase.Scalar("SELECT COUNT(*) FROM Register"));
        }

        [TestMethod]
        public void Old_register_records_are_read_changed_and_counted_once()
        {
            // Saved by the earlier screen: long dates, any start day, the text of an empty choice, and one week twice.
            TestDatabase.Scalar(@"INSERT Register(class, name, weekstart, monday, tuesday, wednesday, thursday, friday, weekend, present, absent1) VALUES
('A', 'Old', '02 September 2025', 'P', 'A', '      ---', 'P', 'P', '05 September 2025', 9, 9),
('A', 'Old', '02 September 2025', 'P', 'A', '      ---', 'P', 'P', '05 September 2025', 9, 9),
('A', 'Old', 'long ago', '', '', '', '', '', '', 4, 1)");
            RegisterLine line = store.Week("A", Week).Single();
            Assert.AreEqual("P,A,,P,P 4 1", string.Join(",", line.Days) + " " + line.OtherPresent + " " + line.OtherAbsent);
            line.Days[2] = "P";
            Assert.AreEqual(1, store.SaveWeek("A", Week, new[] { line }));
            Assert.AreEqual("2 4 1 02 September 2025", TestDatabase.Scalar("SELECT CONCAT(COUNT(*), ' ', MAX(present), ' ', MAX(absent1), ' ', MAX(weekstart)) FROM Register WHERE weekstart <> 'long ago'"));
        }

        [TestMethod]
        public void A_teacher_with_a_complete_national_id_is_saved_and_changed()
        {
            var teacher = new PreschoolTeacher { Name = "Ms O'Dlamini", Gender = "Female", Mobile = "+268 7612 3456", Subjects = "Maths, Shapes", Address = "Hill 1", NationalId = "9005121100123" };
            int id = teachers.Add(teacher);
            Refused("already exists", () => teachers.Add(new PreschoolTeacher { Name = "MS O'DLAMINI", Gender = "Female", Mobile = "76123456", Subjects = "x", Address = "x", NationalId = "1" }));
            PreschoolTeacher saved = teachers.Get(id);
            Assert.AreEqual("Ms O'Dlamini|Female||+26876123456||Maths, Shapes|Hill 1|9005121100123", string.Join("|", saved.Name, saved.Gender, saved.BirthDate, saved.Mobile, saved.Email, saved.Subjects, saved.Address, saved.NationalId));
            saved.Name = "Other";
            saved.Subjects = "Art";
            teachers.Update(saved);
            Assert.AreEqual("Ms O'Dlamini Art", TestDatabase.Scalar("SELECT Fullname + ' ' + Subjects FROM PreSchoolTeacher"));
            saved.NationalId = "12-3";
            Refused("only digits", () => teachers.Update(saved));
            saved.NationalId = "";
            Refused("national ID", () => teachers.Update(saved));
            Assert.AreEqual(1, teachers.List("art", "Female").Rows.Count);
            teachers.Delete(id);
            Refused("no longer exists", () => teachers.Delete(id));
        }

        [DataTestMethod]
        [DataRow("Teacher", true, true)]
        [DataRow("Church Administrator", true, false)]
        [DataRow("Church Secretary", false, false)]
        [DataRow("Read-only User", false, false)]
        public void Roles_decide_who_sees_and_changes_the_classes(string role, bool sees, bool changes)
        {
            Admit("Ann", "Ben");
            store.AddLearner("A", "Ann");
            var other = new ClassStore(TestDatabase.As(role));
            if (sees) Assert.AreEqual(1, other.Learners("A").Rows.Count);
            else Refused("role does not allow", () => other.Learners("A"));
            if (changes) other.AddLearner("A", "Ben");
            else Assert.IsTrue(Fails(() => other.AddLearner("A", "Ben")));
            Assert.IsTrue(Fails(() => other.RemoveLearner("A", 1)), "Only the administrators may delete.");
            Assert.IsTrue(Fails(() => new PreschoolTeacherStore(TestDatabase.As(role)).List("", "")), "Teachers' own records are private.");
        }

        private static bool Fails(Action action)
        {
            try
            {
                action();
                return false;
            }
            catch (Exception ex) when (ex is UserMessageException || ex is System.Data.SqlClient.SqlException)
            {
                return true;
            }
        }
    }
}
