using System;
using System.Data;
using System.Linq;
using ChurchManagementSystem.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChurchManagementSystem.Tests
{
    [TestClass]
    public class StaffStoreTests
    {
        private readonly StaffStore store = new StaffStore(TestDatabase.As("Church Administrator"));

        [TestInitialize]
        public void Empty()
        {
            TestDatabase.Scalar("DELETE FROM ChurchStuff; DELETE FROM NewMembers");
        }

        private static StaffMember New(string name, string role = "Pastor", string gender = "Female")
        {
            return new StaffMember { Name = name, Gender = gender, BirthDate = new DateTime(1980, 2, 29), Mobile = "+268 7612 3456", Email = "a@example.test", Role = role, Address = "Test town" };
        }

        private static void Refused(string part, Action action)
        {
            StringAssert.Contains(Assert.ThrowsException<UserMessageException>(action).Message, part);
        }

        private string Names(string search = "", string role = "", string gender = "")
        {
            return string.Join(",", store.List(search, role, gender).Rows.Cast<DataRow>().Select(r => (string)r["Name"]));
        }

        [TestMethod]
        public void A_new_staff_member_is_saved_completely()
        {
            StaffMember person = New(" Test O'Neil ");
            person.Photo = new byte[] { 1, 2, 3 };
            StaffMember saved = store.Get(store.Add(person));
            Assert.AreEqual("Test O'Neil|Female|+26876123456|a@example.test|Pastor|Test town|3",
                string.Join("|", saved.Name, saved.Gender, saved.Mobile, saved.Email, saved.Role, saved.Address, saved.Photo.Length));
            Assert.AreEqual(new DateTime(1980, 2, 29), saved.BirthDate);
            Assert.IsTrue(saved.Age >= 45);
        }

        [TestMethod]
        public void Missing_details_and_doubles_are_refused()
        {
            store.Add(New("Same"));
            Refused("already exists", () => store.Add(New("SAME ")));
            Refused("full name", () => store.Add(New(" ")));
            Refused("role", () => store.Add(New("A", "")));
            Refused("gender", () => store.Add(New("A", "Usher", "")));
            Refused("valid phone", () => { StaffMember p = New("A"); p.Mobile = "12"; store.Add(p); });
            Refused("future", () => { StaffMember p = New("A"); p.BirthDate = DateTime.Today.AddDays(1); store.Add(p); });
            Assert.AreEqual("Same", Names());
        }

        [TestMethod]
        public void Details_and_photo_come_from_the_church_member()
        {
            TestDatabase.Scalar("INSERT NewMembers(Fullname, Gender, Date_of_Birth, Mobile, Email, Stage, Physical_Address, Image) VALUES('Known Member', 'Male', '1990-12-05', '076000001', 'k@example.test', 'Youth', 'Hill 1', 0x010203)");
            StaffMember copy = store.FromMember("known member ");
            Assert.AreEqual("Known Member|Male|1990|076000001|k@example.test||Hill 1|3",
                string.Join("|", copy.Name, copy.Gender, copy.BirthDate?.Year, copy.Mobile, copy.Email, copy.Role, copy.Address, copy.Photo.Length));
            Assert.IsNull(store.FromMember("Nobody"));
            CollectionAssert.AreEqual(new[] { "Known Member" }, store.MemberNames());

            Assert.AreEqual(3, store.Get(store.Add(New("Known Member"))).Photo.Length);
            Assert.IsNull(store.Get(store.Add(New("Stranger"))).Photo);
        }

        [TestMethod]
        public void A_change_keeps_the_name_and_the_photo()
        {
            StaffMember person = New("Keep");
            person.Photo = new byte[] { 1, 2, 3 };
            int id = store.Add(person);
            person = store.Get(id);
            person.Name = "Other";
            person.Role = "Usher";
            person.Mobile = "076111222";
            person.Email = "";
            person.BirthDate = null;
            person.Photo = null;
            store.Update(person);
            StaffMember saved = store.Get(id);
            Assert.AreEqual("Keep|Usher|076111222|||3", string.Join("|", saved.Name, saved.Role, saved.Mobile, saved.Email, saved.BirthDate, saved.Photo.Length));
            person.Address = "";
            Refused("address", () => store.Update(person));
        }

        [TestMethod]
        public void Old_role_texts_are_understood_and_corrected_on_the_next_change()
        {
            const string add = "INSERT ChurchStuff(Fullname, Gender, Mobile, Email, ChurchRole, [Physical Address], Picture) VALUES";
            TestDatabase.Scalar(add + "('Old Pastor', 'Male', '076000001', '', 'Postor', 'x', 0x), ('No Role', 'Male', '076000002', '', '     ---SelectRole---', 'x', 0x), ('Keys', 'Female', '076000003', '', 'KeyBoard Player', 'x', 0x), ('Elder', 'Male', '076000004', '', 'Elder', 'x', 0x)");
            store.Add(New("New Pastor"));
            Assert.AreEqual("New Pastor,Old Pastor", Names(role: "Pastor"));
            Assert.AreEqual("Keys", Names(role: "Keyboard Player"));
            Assert.AreEqual("Elder,No Role", Names(role: StaffStore.OtherRole));

            int id = (int)TestDatabase.Scalar("SELECT StaffID FROM ChurchStuff WHERE Fullname = 'Old Pastor'");
            store.Update(store.Get(id));
            Assert.AreEqual("Pastor", TestDatabase.Scalar("SELECT ChurchRole FROM ChurchStuff WHERE Fullname = 'Old Pastor'"));
        }

        [TestMethod]
        public void Search_and_gender_narrow_the_list_and_only_the_chosen_record_is_deleted()
        {
            int id = store.Add(New("Alice", "Singer"));
            store.Add(New("Ben", "Cleaner", "Male"));
            Assert.AreEqual("Alice", Names("sing"));
            Assert.AreEqual("Ben", Names(gender: "Male"));
            Assert.AreEqual("", Names("'; DROP TABLE ChurchStuff --"));
            store.Delete(id);
            Assert.AreEqual("Ben", Names());
            Refused("no longer exists", () => store.Delete(id));
            Refused("no longer exists", () => { StaffMember p = New("Alice"); p.Id = id; store.Update(p); });
        }

        [TestMethod]
        public void The_database_refuses_changes_by_someone_who_may_only_look()
        {
            store.Add(New("Safe"));
            var secretary = new StaffStore(TestDatabase.As("Church Secretary"));
            Assert.AreEqual(1, secretary.List("", "", "").Rows.Count);
            Assert.ThrowsException<System.Data.SqlClient.SqlException>(() => secretary.Add(New("Not allowed")));
            Assert.AreEqual("Safe", Names());
        }
    }
}
