using System;
using System.Data;
using System.Linq;
using ChurchManagementSystem.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChurchManagementSystem.Tests
{
    [TestClass]
    public class MinistryStoreTests
    {
        private static readonly DateTime Sunday = new DateTime(2026, 1, 11);
        private readonly MinistryStore store = new MinistryStore(TestDatabase.As("Church Administrator"));

        [TestInitialize]
        public void Empty()
        {
            TestDatabase.Scalar("DELETE FROM AECChurchServices; DELETE FROM ChurchAbsence; DELETE FROM Baptised; DELETE FROM Converts; DELETE FROM Deaths; DELETE FROM ChurchTeacher; DELETE FROM NewMembers; DELETE FROM ChurchStuff");
        }

        private static MinistryRecord New(string name, DateTime date)
        {
            return new MinistryRecord { Name = name, Date = date, Gender = "Male", Age = "34", BirthDate = new DateTime(1990, 12, 5), Joined = new DateTime(2020, 3, 7), Mobile = "+268 7612 3456",
                Email = "a@example.test", Address = "Test town", Class = "Youth Teacher", Pastor = "Test Pastor", Scripture = "John 3", Venue = "Test river", Reason = "Ill", CertificateId = "", StartTime = "22:00", EndTime = "04:00" };
        }

        private static void Refused(string part, Action action)
        {
            StringAssert.Contains(Assert.ThrowsException<UserMessageException>(action).Message, part);
        }

        private string[] Show(MinistryView view, string search = "", DateTime? month = null, string teacherClass = "")
        {
            return store.List(view, search, month, teacherClass).Rows.Cast<DataRow>().Select(r => string.Join("|", r.ItemArray.Skip(1))).ToArray();
        }

        [TestMethod]
        public void Every_kind_is_saved_listed_and_deleted_one_at_a_time()
        {
            DateTime today = DateTime.Today;
            foreach (MinistryView view in new[] { MinistryView.Services, MinistryView.Absences, MinistryView.Baptisms, MinistryView.Converts, MinistryView.Deaths, MinistryView.Teachers })
            {
                DateTime date = view == MinistryView.Services ? today : Sunday;
                store.Add(view, New("Test O'Neil", date));
                store.Add(view, New("Keep", date));
                Assert.AreEqual(1, Show(view, "o'neil").Length, view.ToString());
                store.Delete(view, store.List(view, "O'Neil", null).Rows[0][MinistryStore.Key]);
                Assert.AreEqual(1, Show(view).Length, view.ToString());
                object key = store.List(view, "Keep", null).Rows[0][MinistryStore.Key];
                store.Delete(view, key);
                Refused("no longer exists", () => store.Delete(view, key));
                store.Add(view, New("Again", date));
                Assert.AreEqual(1, store.DeleteAll(view));
            }
        }

        [TestMethod]
        public void Records_are_shown_completely()
        {
            foreach (MinistryView view in new[] { MinistryView.Absences, MinistryView.Baptisms, MinistryView.Converts, MinistryView.Deaths, MinistryView.Teachers }) store.Add(view, New("A", Sunday));
            Assert.AreEqual("A|+26876123456|2026-01-11|Sunday 2|Ill|Test town", Show(MinistryView.Absences).Single());
            Assert.AreEqual("A|34|Test Pastor|Test river|2026-01-11", Show(MinistryView.Baptisms).Single());
            Assert.AreEqual("A|34|Test Pastor|John 3|Test town|2026-01-11", Show(MinistryView.Converts).Single());
            Assert.AreEqual("A|34|1990-12-05|2020-03-07|Test town||2026-01-11", Show(MinistryView.Deaths).Single());
            Assert.AreEqual("A|Youth Teacher|Male|1990-12-05|+26876123456|a@example.test|Test town", Show(MinistryView.Teachers).Single());
            Assert.AreEqual("11 January 2026", TestDatabase.Scalar("SELECT [Day of Baptism] + ' ' + Month FROM Baptised"));
        }

        [TestMethod]
        public void Records_of_the_old_screens_stay_readable()
        {
            TestDatabase.Scalar(@"INSERT Baptised VALUES('Old', '20', 'P', 'V', 'March 2022', '05'), ('Odd', 'x', 'P', 'V', 'March 2022', '     ---');
INSERT Deaths VALUES('Old', '80', '12/5/1940 12:00:00 AM', 'T', 'February 2022', '2001/03/07', 77, '10')");
            CollectionAssert.AreEqual(new[] { "Old|20|P|V|2022-03-05", "Odd|x|P|V|--- March 2022" }, Show(MinistryView.Baptisms));
            Assert.AreEqual("Old|80|12/5/1940|2001/03/07|T|77|2022-02-10", Show(MinistryView.Deaths).Single());
            store.Delete(MinistryView.Baptisms, store.List(MinistryView.Baptisms, "Odd", null).Rows[0][MinistryStore.Key]);
            Assert.AreEqual("Old", TestDatabase.Scalar("SELECT STRING_AGG(Name, ',') FROM Baptised"));
        }

        [TestMethod]
        public void Month_class_and_summary_agree()
        {
            store.Add(MinistryView.Baptisms, New("A", Sunday));
            store.Add(MinistryView.Baptisms, New("B", new DateTime(2026, 2, 1)));
            store.Add(MinistryView.Absences, New("A", Sunday));
            store.Add(MinistryView.Absences, New("A", Sunday.AddDays(7)));
            store.Add(MinistryView.Teachers, New("T", Sunday));
            Assert.AreEqual("B|34|Test Pastor|Test river|2026-02-01", Show(MinistryView.Baptisms)[0]);
            Assert.AreEqual(1, Show(MinistryView.Baptisms, "", new DateTime(2026, 1, 31)).Length);
            Assert.AreEqual(0, Show(MinistryView.Teachers, "", null, "Junior Teacher").Length);
            Assert.AreEqual(1, Show(MinistryView.Teachers, "", Sunday, "Youth Teacher").Length);
            string[] rows = store.Summary(Sunday).Rows.Cast<DataRow>().Select(r => string.Join(" ", r.ItemArray)).ToArray();
            CollectionAssert.AreEqual(new[] { "Baptisms 1 2", "Converts 0 0", "Deaths 0 0", "Church services 0 0", "Absences 2 2" }, rows);
        }

        [TestMethod]
        public void Mistakes_are_explained_and_nothing_is_saved()
        {
            store.Add(MinistryView.Baptisms, New("A", Sunday));
            Refused("already in this list", () => store.Add(MinistryView.Baptisms, New("a ", Sunday)));
            store.Add(MinistryView.Absences, New("A", Sunday));
            Refused("already recorded", () => store.Add(MinistryView.Absences, New("a", Sunday)));
            store.Add(MinistryView.Absences, New("A", new DateTime(2026, 2, 8)));
            Refused("choose a Sunday", () => store.Add(MinistryView.Absences, New("B", Sunday.AddDays(1))));
            Refused("future", () => store.Add(MinistryView.Converts, New("B", DateTime.Today.AddDays(1))));
            Refused("earlier month", () => store.Add(MinistryView.Services, New("S", DateTime.Today.AddMonths(-1))));
            Refused("whole number", () => { MinistryRecord r = New("B", Sunday); r.Age = "ten"; store.Add(MinistryView.Converts, r); });
            Refused("gender", () => { MinistryRecord r = New("B", Sunday); r.Gender = ""; store.Add(MinistryView.Teachers, r); });
            Refused("valid phone", () => { MinistryRecord r = New("B", Sunday); r.Mobile = "12"; store.Add(MinistryView.Teachers, r); });
            Refused("digits only", () => { MinistryRecord r = New("B", Sunday); r.CertificateId = "99999999999"; store.Add(MinistryView.Deaths, r); });
            Assert.AreEqual("1 2 0 0 0", TestDatabase.Scalar("SELECT CONCAT((SELECT COUNT(*) FROM Baptised), ' ', (SELECT COUNT(*) FROM ChurchAbsence), ' ', (SELECT COUNT(*) FROM Converts), ' ', (SELECT COUNT(*) FROM Deaths), ' ', (SELECT COUNT(*) FROM ChurchTeacher))"));
        }

        private static string Left() => (string)TestDatabase.Scalar("SELECT CONCAT((SELECT COUNT(*) FROM NewMembers), ' ', (SELECT COUNT(*) FROM ChurchStuff), ' ', (SELECT COUNT(*) FROM Deaths))");

        [TestMethod]
        public void A_death_removes_the_member_and_staff_record_together_or_not_at_all()
        {
            const string staff = "INSERT ChurchStuff(Fullname, Gender, [Date of Birth], Mobile, Email, ChurchRole, [Physical Address], Picture) VALUES('Gone', 'Male', '1980-01-01', '761', 'a', 'Usher', 'x', 0x)";
            TestDatabase.Scalar("INSERT NewMembers(Fullname) VALUES('Gone'), ('Twin'), ('Twin'); " + staff);
            Assert.IsNull(store.FindMember("Twin"));
            Assert.AreEqual("Gone", store.FindMember(" gone").Name);
            Refused("More than one", () => store.Add(MinistryView.Deaths, New("Twin", Sunday)));
            Assert.AreEqual("3 1 0", Left());

            // The secretary may record ministries but may not delete members.
            var secretary = new MinistryStore(TestDatabase.As("Church Secretary"));
            Assert.ThrowsException<System.Data.SqlClient.SqlException>(() => secretary.Add(MinistryView.Deaths, New("Gone", Sunday)));
            Assert.AreEqual("3 1 0", Left());
            store.Add(MinistryView.Deaths, New("Gone", Sunday));
            Assert.AreEqual("2 0 1", Left());
        }
    }
}
