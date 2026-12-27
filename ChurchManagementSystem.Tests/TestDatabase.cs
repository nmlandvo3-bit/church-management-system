using System;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using ChurchManagementSystem.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChurchManagementSystem.Tests
{
    /// <summary>
    /// Creates an empty database with the church structure for one test run and removes it afterwards.
    /// It uses its own LocalDB instance, never the one that holds church records.
    /// </summary>
    [TestClass]
    public static class TestDatabase
    {
        private const string Instance = "ChurchTests";
        private static readonly string Name = "ChurchTests_" + Guid.NewGuid().ToString("N");
        private static readonly string Folder = Path.Combine(Path.GetTempPath(), Name);

        public static string ConnectionString { get; } = Connect(Name);

        public static bool IsUpToDateBeforeMigration { get; private set; }

        [AssemblyInitialize]
        public static void Create(TestContext context)
        {
            using (var process = Process.Start(new ProcessStartInfo("sqllocaldb", "create " + Instance)
            {
                UseShellExecute = false,
                CreateNoWindow = true
            }))
            {
                process.WaitForExit();
            }

            Directory.CreateDirectory(Folder);
            string file = Path.Combine(Folder, "tests");
            Run(Connect("master"), "CREATE DATABASE [" + Name + "] ON (NAME = d, FILENAME = '" + file +
                ".mdf') LOG ON (NAME = l, FILENAME = '" + file + ".ldf') COLLATE Latin1_General_CI_AS");

            // The same tool that updates the real database, so the tests also cover every update script.
            string scripts = Path.Combine(Path.GetDirectoryName(Here()), "..", "database");
            RunScript(Path.Combine(scripts, "000_baseline_schema.sql"));
            IsUpToDateBeforeMigration = SchemaCheck.IsUpToDate(ConnectionString);
            Update(Path.Combine(scripts, "Update-ChurchDatabase.ps1"));
            Users = new UserStore(ConnectionString);
            foreach (string role in Users.Roles()) Users.Add(role, role);
        }

        /// <summary>One user per role, named after the role. Uses a maintenance connection.</summary>
        public static UserStore Users { get; private set; }

        /// <summary>The connection the program uses for a person.</summary>
        public static string As(string username) => Session.For(ConnectionString, username);

        [AssemblyCleanup]
        public static void Drop()
        {
            SqlConnection.ClearAllPools();
            Run(Connect("master"), "ALTER DATABASE [" + Name + "] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [" + Name + "]");
            Directory.Delete(Folder, true);
        }

        private static string Here([CallerFilePath] string path = "") => path;

        private static void Update(string tool)
        {
            using (var process = Process.Start(new ProcessStartInfo("powershell", "-NoProfile -ExecutionPolicy Bypass -File \"" + tool +
                "\" -Server \"(localdb)\\" + Instance + "\" -Database " + Name + " -BackupFolder \"" + Folder + "\"")
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            }))
            {
                var errors = process.StandardError.ReadToEndAsync();
                string output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();
                if (!output.Contains("no differences")) throw new InvalidOperationException("The database update failed. " + output + errors.Result);
            }
        }

        private static void RunScript(string file)
        {
            foreach (string batch in Regex.Split(File.ReadAllText(file), @"^\s*GO\s*$", RegexOptions.Multiline))
            {
                if (batch.Trim() != "") Run(ConnectionString, batch);
            }
        }

        public static object Scalar(string sql, params object[] values)
        {
            using (var connection = new SqlConnection(ConnectionString))
            using (var command = Db.Command(connection, sql, values))
            {
                connection.Open();
                return command.ExecuteScalar();
            }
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

        private static string Connect(string database)
        {
            return @"Data Source=(localdb)\" + Instance + ";Initial Catalog=" + database +
                   ";Integrated Security=True;Connect Timeout=60";
        }
    }
}
