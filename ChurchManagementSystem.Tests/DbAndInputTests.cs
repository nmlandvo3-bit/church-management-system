using System;
using System.IO;
using ChurchManagementSystem.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChurchManagementSystem.Tests
{
    [TestClass]
    public class DbAndInputTests
    {
        [TestMethod]
        public void Injection_text_is_treated_as_a_name()
        {
            TestDatabase.Scalar("DELETE FROM NewMembers; INSERT INTO NewMembers (Fullname) VALUES ('Test One'), ('Test Two')");
            TestDatabase.Scalar("delete from NewMembers where Fullname =@p0", "x' OR '1'='1");
            Assert.AreEqual(2, TestDatabase.Scalar("SELECT COUNT(*) FROM NewMembers"));
        }

        [TestMethod]
        public void Names_with_an_apostrophe_work()
        {
            TestDatabase.Scalar("DELETE FROM NewMembers");
            TestDatabase.Scalar("INSERT INTO NewMembers (Fullname) VALUES (@p0)", "Test O'Neil");
            TestDatabase.Scalar("UPDATE NewMembers set Mobile =@p0 where Fullname =@p1", "+26876123456", "Test O'Neil");
            Assert.AreEqual("+26876123456", TestDatabase.Scalar("SELECT Mobile FROM NewMembers WHERE Fullname = @p0", "Test O'Neil"));
        }

        [TestMethod]
        public void Null_dates_and_fractional_balances_can_be_sent()
        {
            Assert.AreEqual(DBNull.Value, TestDatabase.Scalar("SELECT CAST(@p0 AS date)", new object[] { null }));
            Assert.AreEqual(5, TestDatabase.Scalar("SELECT CAST(@p0 AS int)", 5.0));
        }

        [TestMethod]
        public void Unsupported_values_fail_loudly()
        {
            Assert.ThrowsException<ArgumentException>(() => Db.Parameter("@p0", new object()));
        }

        [DataTestMethod]
        [DataRow("76123456", "76123456")]
        [DataRow("+268 7612 3456", "+26876123456")]
        [DataRow("0123456789", "0123456789")]
        public void Phone_numbers_keep_their_first_digits(string text, string expected)
        {
            Assert.AreEqual(expected, UserInput.Phone(text));
        }

        [DataTestMethod]
        [DataRow("")]
        [DataRow("123")]
        [DataRow("7612+3456")]
        [DataRow("abc")]
        public void Invalid_phone_numbers_are_refused(string text)
        {
            Assert.ThrowsException<FormatException>(() => UserInput.Phone(text));
        }

        [TestMethod]
        public void Service_day_must_exist_in_the_month()
        {
            Assert.AreEqual(new DateTime(2028, 2, 29), UserInput.DayOfMonth(new DateTime(2028, 2, 5), "29"));
            Assert.ThrowsException<FormatException>(() => UserInput.DayOfMonth(new DateTime(2027, 2, 5), "29"));
            Assert.ThrowsException<FormatException>(() => UserInput.DayOfMonth(new DateTime(2027, 2, 5), "     ---"));
        }

        [TestMethod]
        public void Program_refuses_a_database_that_was_not_updated()
        {
            Assert.IsFalse(TestDatabase.IsUpToDateBeforeMigration);
            Assert.IsTrue(SchemaCheck.IsUpToDate(TestDatabase.ConnectionString));
        }

        [TestMethod]
        public void Namesakes_get_different_member_numbers()
        {
            TestDatabase.Scalar("DELETE FROM NewMembers; INSERT INTO NewMembers (Fullname) VALUES ('Same Name'), ('Same Name')");
            Assert.AreEqual(2, TestDatabase.Scalar("SELECT COUNT(DISTINCT MemberID) FROM NewMembers"));
        }

        [TestMethod]
        public void Dates_are_read_in_the_users_format()
        {
            var date = new DateTime(2026, 12, 5);
            Assert.AreEqual(date, UserInput.OptionalDate(date.ToString(), "date"));
            Assert.IsNull(UserInput.OptionalDate(" ", "date"));
            Assert.ThrowsException<FormatException>(() => UserInput.OptionalDate("nonsense", "date"));
        }

        [TestMethod]
        public void Email_is_not_ready_without_a_password()
        {
            Assert.IsFalse(SmtpSettings.Create("smtp.example.test", "587", "a@example.test", null).IsComplete);
            Assert.IsFalse(SmtpSettings.Create("smtp.example.test", "587", "", "x").IsComplete);
            Assert.IsTrue(SmtpSettings.Create("smtp.example.test", "587", "a@example.test", "x").IsComplete);
        }

        [TestMethod]
        public void Logger_writes_details_and_never_throws()
        {
            string original = Logger.LogFile;
            string folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            try
            {
                Logger.LogFile = Path.Combine(folder, "app.log");
                Logger.Log(new InvalidOperationException("detail"), "context");
                StringAssert.Contains(File.ReadAllText(Logger.LogFile), "context: System.InvalidOperationException: detail");

                Logger.LogFile = folder + @"\bad|name\app.log";
                Logger.Info("ignored");
            }
            finally
            {
                Logger.LogFile = original;
                Directory.Delete(folder, true);
            }
        }
    }
}
