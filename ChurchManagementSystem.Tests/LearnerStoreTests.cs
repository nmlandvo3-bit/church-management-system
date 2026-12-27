using System;
using System.Data;
using System.Linq;
using ChurchManagementSystem.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChurchManagementSystem.Tests
{
    [TestClass]
    public class LearnerStoreTests
    {
        private readonly LearnerStore store = new LearnerStore(TestDatabase.As("Preschool Administrator"));

        [TestInitialize]
        public void Empty()
        {
            TestDatabase.Scalar("DELETE FROM NewAdmissions; DELETE FROM AdditionalDetails");
        }

        private static Learner New(string name)
        {
            return new Learner
            {
                Name = name, Gender = "Female", BirthDate = new DateTime(2022, 2, 28), Admitted = new DateTime(2025, 12, 5), Nationality = "Swazi", Town = "Test town", Medical = "Nuts",
                BirthCertificate = "0012", Mother = new LearnerContact { Name = "Mother O'Neil", Mobile = "+268 7612 3456", Address = "Hill 1" }
            };
        }

        private static void Refused(string part, Action action)
        {
            StringAssert.Contains(Assert.ThrowsException<UserMessageException>(action).Message, part);
        }

        private void RefusedWith(string part, Action<Learner> change)
        {
            Learner learner = New("Refused");
            change(learner);
            Refused(part, () => store.Add(learner));
        }

        private static string Counts() => (string)TestDatabase.Scalar("SELECT CONCAT((SELECT COUNT(*) FROM NewAdmissions), ' ', (SELECT COUNT(*) FROM AdditionalDetails))");

        private string Names(string search = "", string gender = "") => string.Join(",", store.List(search, gender).Rows.Cast<DataRow>().Select(r => (string)r["Name"]));

        [TestMethod]
        public void A_learner_with_one_parent_and_no_photo_is_saved_completely()
        {
            Learner saved = store.Get(store.Add(New(" Child O'Neil ")));
            Assert.AreEqual("Child O'Neil|Female|Nuts|Swazi|Test town|0012", string.Join("|", saved.Name, saved.Gender, saved.Medical, saved.Nationality, saved.Town, saved.BirthCertificate));
            Assert.AreEqual(new DateTime(2022, 2, 28), saved.BirthDate);
            Assert.AreEqual(new DateTime(2025, 12, 5), saved.Admitted);
            Assert.AreEqual("Mother O'Neil|+26876123456||Hill 1", string.Join("|", saved.Mother.Name, saved.Mother.Mobile, saved.Mother.Work, saved.Mother.Address));
            Assert.IsTrue(saved.Father.IsEmpty && saved.Guardian.IsEmpty && saved.Collector.IsEmpty);
            Assert.IsNull(saved.Photo);
            Assert.AreEqual("1 1", Counts());
        }

        [TestMethod]
        public void Every_contact_is_saved_in_its_own_place()
        {
            Learner learner = New("Child");
            learner.Father = new LearnerContact { Name = "F", Mobile = "76000001", Work = "76000002", Address = "FA" };
            learner.Guardian = new LearnerContact { Name = "G", Mobile = "76000003", Work = "76000004", Address = "GA" };
            learner.Collector = new LearnerContact { Name = "C", Mobile = "76000005" };
            store.Add(learner);
            Assert.AreEqual("Mother O'Neil +26876123456  Hill 1|F 76000001 76000002 FA|G 76000003 76000004 GA|C 76000005", TestDatabase.Scalar(
                "SELECT CONCAT(mom,' ',mmobile,' ',mworkmobile,' ',momaddres,'|',dad,' ',dmobile,' ',dworkmobile,' ',dadaddres,'|',guardname,' ',guardnumber,' ',guardworkno,' ',guardaddres,'|',OtherpeopleName,' ',OtherpeopleNumber) FROM AdditionalDetails"));
        }

        [TestMethod]
        public void Missing_details_and_doubles_are_refused_and_nothing_is_saved()
        {
            RefusedWith("full name", l => l.Name = " ");
            RefusedWith("gender", l => l.Gender = "");
            RefusedWith("birth", l => l.BirthDate = null);
            RefusedWith("nationality", l => l.Nationality = "");
            RefusedWith("town", l => l.Town = "");
            RefusedWith("future", l => l.Admitted = DateTime.Today.AddDays(1));
            RefusedWith("before the date of birth", l => l.Admitted = new DateTime(2020, 1, 1));
            RefusedWith("at most 150", l => l.Medical = new string('x', 151));
            RefusedWith("at least one parent", l => l.Mother = new LearnerContact());
            RefusedWith("at least one parent", l => l.Mother.Mobile = "");
            RefusedWith("name of the father", l => l.Father.Mobile = "76000001");
            RefusedWith("Phone number of the mother", l => l.Mother.Mobile = "12");
            Assert.AreEqual("0 0", Counts());
            store.Add(New("Same"));
            Refused("already exists", () => store.Add(New("SAME ")));
            Assert.AreEqual("1 1", Counts());
        }

        [TestMethod]
        public void A_change_keeps_the_name_the_photo_and_an_unchanged_old_date_text()
        {
            Learner learner = New("Keep");
            learner.Photo = new byte[] { 1, 2, 3 };
            int id = store.Add(learner);
            TestDatabase.Scalar("UPDATE NewAdmissions SET Date_of_Admission = '05 September 2025'");
            learner = store.Get(id);
            Assert.AreEqual(new DateTime(2025, 9, 5), learner.Admitted);
            learner.Name = "Other";
            learner.Photo = null;
            learner.Medical = "";
            learner.Mother.Mobile = "76000009";
            store.Update(learner);
            Assert.AreEqual("Keep||05 September 2025|3|76000009", TestDatabase.Scalar("SELECT CONCAT(Fullname,'|',Medical,'|',Date_of_Admission,'|',DATALENGTH(Picture),'|',mmobile) FROM NewAdmissions JOIN AdditionalDetails ON childname = Fullname"));
            learner.Admitted = new DateTime(2025, 9, 6);
            store.Update(learner);
            Assert.AreEqual("2025/09/06", TestDatabase.Scalar("SELECT Date_of_Admission FROM NewAdmissions"));
            learner.Mother = new LearnerContact();
            Refused("at least one parent", () => store.Update(learner));
        }

        [TestMethod]
        public void An_old_learner_without_parents_can_be_changed_and_completed()
        {
            TestDatabase.Scalar("INSERT NewAdmissions(Fullname, Picture, Gender, Date_of_Birth, Medical, Nationality, Date_of_Admission, Physical_Address) VALUES('Old', 0x, 'Male', '2021-01-01', '', 'Swazi', 'unknown', 'Town')");
            Learner learner = store.Get((int)TestDatabase.Scalar("SELECT AdmissionID FROM NewAdmissions"));
            Assert.IsNull(learner.Admitted);
            learner.Medical = "Asthma";
            store.Update(learner);
            Assert.AreEqual("1 0", Counts());
            learner.Guardian = new LearnerContact { Name = "Granny", Work = "25051234" };
            store.Update(learner);
            Assert.AreEqual("Granny 25051234 unknown Asthma", TestDatabase.Scalar("SELECT CONCAT(guardname,' ',guardworkno,' ',Date_of_Admission,' ',Medical) FROM NewAdmissions JOIN AdditionalDetails ON childname = Fullname"));
        }

        [TestMethod]
        public void Deleting_a_learner_also_deletes_the_details_of_the_parents()
        {
            int id = store.Add(New("Gone"));
            store.Add(New("Stays"));
            store.Delete(id);
            Assert.AreEqual("1 1", Counts());
            Assert.AreEqual("Stays", TestDatabase.Scalar("SELECT childname FROM AdditionalDetails"));
            Refused("no longer exists", () => store.Delete(id));
            Assert.AreEqual(1, store.DeleteAll());
            Assert.AreEqual("0 0", Counts());
        }

        [TestMethod]
        public void The_search_finds_children_through_their_parents()
        {
            store.Add(New("Alice"));
            Learner boy = New("Ben");
            boy.Gender = "Male";
            boy.Mother = new LearnerContact();
            boy.Guardian = new LearnerContact { Name = "Uncle Sam", Mobile = "76000007" };
            store.Add(boy);
            Assert.AreEqual("Ben", Names("uncle"));
            Assert.AreEqual("Alice", Names("76123456"));
            Assert.AreEqual("Ben", Names(gender: "Male"));
            Assert.AreEqual("", Names("'; DROP TABLE NewAdmissions --"));
            Assert.AreEqual("76000007", store.List("Ben", "").Rows[0]["Parent's phone"]);
        }

        [DataTestMethod]
        [DataRow("System Administrator", true)]
        [DataRow("Preschool Administrator", true)]
        [DataRow("Church Administrator", false)]
        [DataRow("Church Secretary", false)]
        [DataRow("Finance Officer", false)]
        [DataRow("Asset Manager", false)]
        [DataRow("Teacher", false)]
        [DataRow("Read-only User", false)]
        public void Only_two_roles_can_read_the_records_of_children(string role, bool allowed)
        {
            int id = store.Add(New("Private"));
            var other = new LearnerStore(TestDatabase.As(role));
            if (allowed)
            {
                Assert.AreEqual(1, other.List("", "").Rows.Count);
                Assert.AreEqual("Nuts", other.Get(id).Medical);
                return;
            }

            Refused("role does not allow", () => other.List("", ""));
            Refused("role does not allow", () => other.Get(id));
            Refused("role does not allow", () => other.Delete(id));
            Assert.AreEqual("1 1", Counts());
        }

        [TestMethod]
        public void Grades_follow_the_limits_of_the_old_report()
        {
            string Grades(string subject) => string.Concat(new[] { 50, 45, 44, 40, 39, 35, 34, 30, 29, 25, 24, 0 }.Select(m => MarkSheet.Grade(subject, m)));
            Assert.AreEqual("AAAABBCCDDFF", Grades("Maths"));
            Assert.AreEqual("AAAABBCCDDFF", Grades("Shapes"));
            Assert.AreEqual("AABBCCCCDDFF", Grades("Religious Study"));
            Assert.AreEqual("A,B,B,C,C,D,D,Fail", string.Join(",", new[] { 220, 219, 190, 189, 160, 159, 130, 129 }.Select(MarkSheet.TotalGrade)));
            Assert.AreEqual("Total: 172 of 250     68.8%     Grade C", MarkSheet.Lines(new[] { 50, 24, 33, 40, 25 }).Select(l => l.Key + ": " + l.Value).Last());
            Assert.AreEqual(50, MarkSheet.Mark(" 50 "));
            foreach (string wrong in new[] { "51", "-1", "4.5", "", null, "x" }) Assert.IsNull(MarkSheet.Mark(wrong));
        }
    }
}
