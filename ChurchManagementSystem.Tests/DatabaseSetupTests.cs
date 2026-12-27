using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using ChurchManagementSystem.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChurchManagementSystem.Tests
{
    [TestClass]
    public class DatabaseSetupTests
    {
        private const string Password = "Quiet river stone 7";
        private static readonly string Name = "ChurchNew_" + Guid.NewGuid().ToString("N");
        private static readonly string Folder = Path.Combine(Path.GetTempPath(), Name);
        private static readonly string NormalFolder = DatabaseSetup.DataFolder;
        private static readonly string ConnectionString = On(Name);

        [ClassInitialize]
        public static void Prepare(TestContext context)
        {
            DatabaseSetup.DataFolder = Folder;
            var setup = new DatabaseSetup(ConnectionString);
            Assert.AreEqual(DatabaseState.Missing, setup.State());
            Refused("name of the church", () => setup.Create(" ", "First person", Password));
            Refused("user name", () => setup.Create("New church", "x", Password));
            Refused("10 characters", () => setup.Create("New church", "First person", "short"));
            Assert.IsFalse(Directory.Exists(Folder));
            // As if the computer was switched off halfway the first time.
            Run(On("master"), "CREATE DATABASE [" + Name + "_unfinished]");
            setup.Create("  New church ", "First person", Password);
        }

        [ClassCleanup]
        public static void Remove()
        {
            DatabaseSetup.DataFolder = NormalFolder;
            SqlConnection.ClearAllPools();
            Run(On("master"), "ALTER DATABASE [" + Name + "] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [" + Name + "]");
            Directory.Delete(Folder, true);
        }

        [TestMethod]
        public void The_new_database_is_ready_and_empty()
        {
            Assert.AreEqual(DatabaseState.Ready, new DatabaseSetup(ConnectionString).State());
            Assert.AreEqual("New church", Read(ConnectionString, "SELECT ChurchName FROM FinanceSettings").Single());
            Assert.AreEqual("0", Read(ConnectionString, "SELECT COUNT(*) FROM sys.databases WHERE name = '" + Name + "_unfinished'").Single());
            string[] settings = { "AssetCategories", "AuditLog", "FinanceAccounts", "FinancePeriods", "FinanceSettings", "FinanceYears", "PaymentMethods", "RolePermissions", "Roles", "SchemaVersions", "TableAreas", "Users" };
            List<string> filled = Read(ConnectionString, "SELECT t.name FROM sys.tables t JOIN sys.partitions p ON p.object_id = t.object_id AND p.index_id < 2 GROUP BY t.name HAVING SUM(p.rows) > 0 ORDER BY t.name");
            Assert.AreEqual(string.Join(", ", settings), string.Join(", ", filled));
            Assert.AreEqual("12", Read(ConnectionString, "SELECT COUNT(*) FROM FinancePeriods WHERE YEAR(StartDate) = YEAR(GETDATE())").Single());
        }

        [TestMethod]
        public void The_first_person_is_the_only_administrator()
        {
            SignedInUser user = new UserStore(Session.For(ConnectionString, null)).SignIn("First person", Password);
            Assert.AreEqual("System Administrator", user.Role);
            Assert.IsFalse(user.MustChangePassword);
            Assert.IsFalse(user.HasRecoveryCode);
            Assert.AreEqual("1", Read(ConnectionString, "SELECT COUNT(*) FROM Users").Single());
            Assert.AreEqual("0", Read(ConnectionString, "SELECT COUNT(*) FROM AuditLog WHERE CHARINDEX('" + Password + "', CONCAT(Details, OldValues, NewValues)) > 0").Single());
        }

        [TestMethod]
        public void An_existing_database_is_never_replaced()
        {
            Refused("already a church database", () => new DatabaseSetup(ConnectionString).Create("Other", "Other person", Password));
            Assert.AreEqual("New church", Read(ConnectionString, "SELECT ChurchName FROM FinanceSettings").Single());
        }

        [TestMethod]
        public void An_unreachable_server_is_not_a_missing_database()
        {
            Assert.ThrowsException<SqlException>(() => new DatabaseSetup(@"Data Source=(localdb)\NoSuchInstance;Initial Catalog=x;Integrated Security=True;Connect Timeout=3").State());
        }

        [TestMethod]
        public void It_has_the_same_structure_and_settings_as_an_updated_database()
        {
            string[] parts =
            {
                "SELECT CONCAT(t.name, '.', c.name, ' ', y.name, ' ', c.max_length, ' ', c.precision, ' ', c.scale, ' ', c.is_nullable, ' ', c.is_identity, ' ', c.collation_name, ' ', x.definition, ' ', c.generated_always_type, ' ', d.definition) FROM sys.tables t JOIN sys.columns c ON c.object_id = t.object_id JOIN sys.types y ON y.user_type_id = c.user_type_id LEFT JOIN sys.computed_columns x ON x.object_id = c.object_id AND x.column_id = c.column_id LEFT JOIN sys.default_constraints d ON d.object_id = c.default_object_id",
                "SELECT CONCAT(OBJECT_NAME(o.object_id), ' ', OBJECT_NAME(o.parent_object_id), ' ', o.type, ' ', OBJECT_DEFINITION(o.object_id)) FROM sys.objects o WHERE o.type IN ('P', 'FN', 'IF', 'TF', 'V', 'TR', 'C') AND o.is_ms_shipped = 0",
                "SELECT CONCAT(OBJECT_NAME(i.object_id), ' ', CASE WHEN k.is_system_named = 1 THEN 'unnamed' ELSE i.name END, ' ', i.type, ' ', i.is_unique, i.is_primary_key, i.is_unique_constraint, ' ', i.filter_definition, ' ', (SELECT STRING_AGG(CONCAT(COL_NAME(c.object_id, c.column_id), c.is_included_column, c.is_descending_key), ',') WITHIN GROUP (ORDER BY c.index_column_id) FROM sys.index_columns c WHERE c.object_id = i.object_id AND c.index_id = i.index_id)) FROM sys.indexes i JOIN sys.tables t ON t.object_id = i.object_id LEFT JOIN sys.key_constraints k ON k.parent_object_id = i.object_id AND k.unique_index_id = i.index_id",
                "SELECT CONCAT(f.name, ' ', OBJECT_NAME(f.parent_object_id), ' ', OBJECT_NAME(f.referenced_object_id), ' ', f.delete_referential_action, ' ', COL_NAME(c.parent_object_id, c.parent_column_id), ' ', COL_NAME(c.referenced_object_id, c.referenced_column_id)) FROM sys.foreign_keys f JOIN sys.foreign_key_columns c ON c.constraint_object_id = f.object_id",
                "SELECT CONCAT(Role, ' ', Area, ' ', Level) FROM RolePermissions",
                "SELECT CONCAT(TableName, ' ', Area, ' ', PrivateColumns) FROM TableAreas",
                "SELECT CONCAT(Version, ' ', Name) FROM SchemaVersions",
                "SELECT CONCAT(CategoryID, ' ', Name) FROM AssetCategories"
            };
            foreach (string sql in parts)
            {
                List<string> wanted = Read(TestDatabase.ConnectionString, sql), got = Read(ConnectionString, sql);
                wanted.Sort(StringComparer.Ordinal);
                got.Sort(StringComparer.Ordinal);
                Assert.IsTrue(wanted.Count > 0, sql);
                string different = string.Join("\n", wanted.Except(got).Take(3).Select(x => "missing: " + x).Concat(got.Except(wanted).Take(3).Select(x => "extra: " + x)));
                Assert.IsTrue(wanted.SequenceEqual(got), "Run database\\New-DatabaseScript.ps1. " + different);
            }
        }

        private static void Refused(string words, Action action)
        {
            StringAssert.Contains(Assert.ThrowsException<UserMessageException>(action).Message, words);
        }

        private static string On(string database)
        {
            return new SqlConnectionStringBuilder(TestDatabase.ConnectionString) { InitialCatalog = database, Pooling = false }.ConnectionString;
        }

        private static List<string> Read(string connectionString, string sql)
        {
            var list = new List<string>();
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                    while (reader.Read()) list.Add(Regex.Replace(Convert.ToString(reader[0]), @"\s+", " ").Trim());
            }

            return list;
        }

        private static void Run(string connectionString, string sql)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}
