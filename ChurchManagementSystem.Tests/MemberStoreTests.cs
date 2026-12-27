using System;
using System.Data;
using System.Linq;
using ChurchManagementSystem.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChurchManagementSystem.Tests
{
    [TestClass]
    public class MemberStoreTests
    {
        private readonly MemberStore store = new MemberStore(TestDatabase.As("Church Administrator"));

        [TestInitialize]
        public void Empty()
        {
            TestDatabase.Scalar("DELETE FROM NewMembers");
        }

        private static Member New(string name, string group = "Youth", string gender = "Female")
        {
            return new Member { Name = name, Gender = gender, BirthDate = new DateTime(2000, 2, 29), Joined = new DateTime(2020, 12, 5), Mobile = "+268 7612 3456",
                Email = "a@example.test", Group = group, Marital = "Single", Address = "Test town", Photo = new byte[] { 1, 2, 3 } };
        }

        private static void Refused(string part, Action action)
        {
            StringAssert.Contains(Assert.ThrowsException<UserMessageException>(action).Message, part);
        }

        [TestMethod]
        public void A_new_member_is_saved_completely()
        {
            Member saved = store.Get(store.Add(New(" Test O'Neil ")));
            Assert.AreEqual("Test O'Neil|Female|+26876123456|a@example.test|Youth|Single|Test town",
                string.Join("|", saved.Name, saved.Gender, saved.Mobile, saved.Email, saved.Group, saved.Marital, saved.Address));
            Assert.AreEqual(new DateTime(2000, 2, 29), saved.BirthDate);
            Assert.AreEqual(new DateTime(2020, 12, 5), saved.Joined);
            Assert.AreEqual("2020/12/05", TestDatabase.Scalar("SELECT Date_of_Joining FROM NewMembers"));
            CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, saved.Photo);
            Assert.IsTrue(saved.Age >= 26);
        }

        [TestMethod]
        public void Missing_details_doubles_and_future_dates_are_refused()
        {
            store.Add(New("Same"));
            Refused("already exists", () => store.Add(New("SAME ")));
            Refused("full name", () => store.Add(New(" ")));
            Refused("at most 50", () => store.Add(New(new string('x', 51))));
            Refused("future", () => { Member m = New("A"); m.Joined = DateTime.Today.AddDays(1); store.Add(m); });
            Refused("birth", () => { Member m = New("A"); m.BirthDate = null; store.Add(m); });
            Refused("group", () => store.Add(New("A", "")));
            Refused("valid phone", () => { Member m = New("A"); m.Mobile = "12"; store.Add(m); });
            Assert.AreEqual(1, TestDatabase.Scalar("SELECT COUNT(*) FROM NewMembers"));
        }

        [TestMethod]
        public void A_change_keeps_the_name_and_the_photo()
        {
            int id = store.Add(New("Keep"));
            Member member = store.Get(id);
            member.Name = "Other";
            member.Mobile = "076111222";
            member.Group = "Mother";
            member.Email = "";
            member.Photo = null;
            store.Update(member);
            Member saved = store.Get(id);
            Assert.AreEqual("Keep|076111222|Mother||3", string.Join("|", saved.Name, saved.Mobile, saved.Group, saved.Email, saved.Photo.Length));
            member.Address = "";
            Refused("address", () => store.Update(member));
        }

        [TestMethod]
        public void An_old_record_with_gaps_can_be_corrected_step_by_step()
        {
            TestDatabase.Scalar("INSERT NewMembers(Fullname, Mobile, Stage, Date_of_Joining) VALUES('Old', '123', 'MotherHood', 'about 1990')");
            int id = (int)TestDatabase.Scalar("SELECT MemberID FROM NewMembers");
            Member member = store.Get(id);
            Assert.IsNull(member.Joined);
            member.Email = "b@example.test";
            store.Update(member);
            Assert.AreEqual("123|MotherHood|about 1990|b@example.test", TestDatabase.Scalar("SELECT CONCAT(Mobile, '|', Stage, '|', Date_of_Joining, '|', Email) FROM NewMembers"));
        }

        [TestMethod]
        public void Joining_dates_written_by_the_old_screen_are_understood()
        {
            Assert.AreEqual(new DateTime(2026, 12, 7), MemberStore.SavedDate("Dec  7 2026 12:00AM"));
            Assert.AreEqual(new DateTime(2022, 5, 1), MemberStore.SavedDate("2022-05-01"));
            Assert.IsNull(MemberStore.SavedDate(""));
            TestDatabase.Scalar("INSERT NewMembers(Fullname, Date_of_Joining) VALUES('Old style', CAST('20040307' AS datetime))");
            Assert.AreEqual(1, new DashboardStore(TestDatabase.ConnectionString, area => area == Area.Members).Read(new DateTime(2004, 6, 1)).Members.JoinedThisYear);
        }

        [TestMethod]
        public void Lists_and_statistics_agree()
        {
            store.Add(New("Jane", "Junior"));
            store.Add(New("John", "Junior", "Male"));
            store.Add(New("Mary", "Mother"));
            store.Add(New("Paul", "GrandFather", ""));
            TestDatabase.Scalar("INSERT NewMembers(Fullname, Stage, Gender) VALUES('Lost', 'MotherHood', 'Female'), ('Space', 'Junior ', 'male')");
            string Names(string search, string filter, string gender) =>
                string.Join(",", store.List(search, MemberFilter.All().Single(f => f.ToString() == filter), gender).Rows.Cast<DataRow>().Select(r => r["Name"]));
            Assert.AreEqual("Jane,John,Lost,Mary,Paul,Space", Names("", "All groups", ""));
            Assert.AreEqual("John,Space", Names("", "Junior", "Male"));
            Assert.AreEqual("Mary,Paul", Names("", "Bible study (adults)", ""));
            Assert.AreEqual("Lost", Names("", "Other or not recorded", ""));
            Assert.AreEqual("Jane", Names("jan", "All groups", ""));
            Assert.AreEqual("", Names("'; DROP TABLE NewMembers--", "All groups", ""));

            string[] rows = store.Statistics().Rows.Cast<DataRow>().Select(r => string.Join(" ", r.ItemArray)).ToArray();
            CollectionAssert.Contains(rows, "Junior 2 1 0 3");
            CollectionAssert.Contains(rows, "Other or not recorded 0 1 0 1");
            CollectionAssert.Contains(rows, "Total 2 3 1 6");
        }

        [TestMethod]
        public void Only_the_chosen_member_is_deleted_and_the_secretary_cannot_delete()
        {
            int first = store.Add(New("First"));
            store.Add(New("Second"));
            var secretary = new MemberStore(TestDatabase.As("Church Secretary"));
            Assert.ThrowsException<System.Data.SqlClient.SqlException>(() => secretary.Delete(first));
            store.Delete(first);
            Refused("no longer exists", () => store.Delete(first));
            Assert.AreEqual("Second", TestDatabase.Scalar("SELECT Fullname FROM NewMembers"));
            Assert.AreEqual(1, store.DeleteAll());
        }
    }
}
