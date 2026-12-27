using System;
using System.Data.SqlClient;
using System.IO;
using ChurchManagementSystem.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChurchManagementSystem.Tests
{
    /// <summary>Restores replace the whole test database, so these never run beside other tests.</summary>
    [TestClass]
    [DoNotParallelize]
    public class BackupTests
    {
        private static readonly string Folder = Path.Combine(Path.GetTempPath(), "ChurchBackups_" + Guid.NewGuid().ToString("N"));

        [TestMethod]
        public void Restore_brings_back_the_saved_data_and_keeps_what_it_replaced()
        {
            var store = new BackupStore(TestDatabase.As("System Administrator"));
            Add("before backup");
            string backup = store.Create(Folder);
            Add("after backup");

            string safety = store.Restore(backup, Folder);
            Assert.AreEqual(1, Count("before backup"));
            Assert.AreEqual(0, Count("after backup"));
            Assert.AreEqual(1, TestDatabase.Scalar("SELECT COUNT(*) FROM dbo.AuditLog WHERE Action = 'Restored' AND Username = 'System Administrator'"));

            store.Restore(safety, Folder);
            Assert.AreEqual(1, Count("after backup"));
            Assert.AreEqual("MULTI_USER", TestDatabase.Scalar("SELECT user_access_desc FROM sys.databases WHERE database_id = DB_ID()"));
            Assert.AreEqual(0, TestDatabase.Scalar("SELECT COUNT(*) FROM sys.databases WHERE name LIKE '%[_]check[_]%'"));
        }

        [TestMethod]
        public void Damaged_or_foreign_backup_changes_nothing()
        {
            var store = new BackupStore(TestDatabase.As("System Administrator"));
            Add("still here");
            string damaged = store.Create(Folder);
            byte[] bytes = File.ReadAllBytes(damaged);
            for (int i = bytes.Length / 2; i < bytes.Length / 2 + 5000; i++) bytes[i] ^= 0xFF;
            File.WriteAllBytes(damaged, bytes);
            Assert.ThrowsException<SqlException>(() => store.Restore(damaged, Folder));

            string foreign = Path.Combine(Folder, "model.bak");
            TestDatabase.Scalar("BACKUP DATABASE model TO DISK = @p0 WITH CHECKSUM, FORMAT", foreign);
            Assert.ThrowsException<UserMessageException>(() => store.Restore(foreign, Folder));
            Assert.AreEqual(1, Count("still here"));
        }

        [TestMethod]
        public void Only_the_system_administrator_may_back_up()
        {
            var ex = Assert.ThrowsException<SqlException>(() => new BackupStore(TestDatabase.As("Church Administrator")).Create(Folder));
            Assert.AreEqual(50100, ex.Errors[0].Number);
        }

        [ClassCleanup]
        public static void Clean()
        {
            if (Directory.Exists(Folder)) Directory.Delete(Folder, true);
        }

        private static void Add(string category)
        {
            TestDatabase.Scalar("INSERT INTO dbo.PreSchoolSubjects SELECT @p0", category);
        }

        private static int Count(string category)
        {
            return (int)TestDatabase.Scalar("SELECT COUNT(*) FROM dbo.PreSchoolSubjects WHERE Subject_Names = @p0", category);
        }
    }
}
