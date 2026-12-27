using System;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace ChurchManagementSystem.Core
{
    public enum DatabaseState { Ready, Missing, NeedsUpdate, NoEngine }

    /// <summary>
    /// Creates the empty church database when the program is used for the first time.
    /// The database is built under another name and gets its real name only when it is complete, so a failure leaves nothing half-made.
    /// An existing database is never changed.
    /// </summary>
    public sealed class DatabaseSetup
    {
        public const string FirstRole = "System Administrator";
        private const string ScriptName = "ChurchManagementSystem.Core.new_database.sql";
        private readonly string connectionString;
        private readonly string database;
        private readonly string unfinished;

        public DatabaseSetup(string connectionString)
        {
            this.connectionString = connectionString;
            database = new SqlConnectionStringBuilder(connectionString).InitialCatalog;
            unfinished = database + "_unfinished";
        }

        /// <summary>The folder for the database files. Backups and other programs should leave it alone.</summary>
        public static string DataFolder { get; set; } = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ChurchManagementStandalone", "Data");

        /// <summary>Throws when the server cannot be reached, so that this is never mistaken for a missing database.</summary>
        public DatabaseState State()
        {
            try
            {
                if (!Exists(database)) return DatabaseState.Missing;
            }
            catch (SqlException) when (IsLocal() && !EngineInstalled())
            {
                return DatabaseState.NoEngine;
            }

            return SchemaCheck.IsUpToDate(connectionString) ? DatabaseState.Ready : DatabaseState.NeedsUpdate;
        }

        /// <param name="examples">Adds made-up records to every part of the program, for trying it.</param>
        public void Create(string churchName, string username, string password, bool examples = false)
        {
            churchName = (churchName ?? "").Trim();
            if (churchName.Length == 0 || churchName.Length > 100) throw new UserMessageException("Please type the name of the church, at most 100 characters.");
            username = UserStore.RequireUsername(username);
            UserStore.RequireStrong(username, password);
            if (Exists(database)) throw new UserMessageException("There is already a church database on this computer. Nothing was changed.");

            // Fails while another copy of the program is still creating it.
            Execute(On("master"), "IF DB_ID(@p0) IS NOT NULL DROP DATABASE " + Quote(unfinished), unfinished);
            Directory.CreateDirectory(DataFolder);
            string file = Path.Combine(DataFolder, database + "_" + DateTime.Now.ToString("yyyyMMddHHmmss"));
            Execute(On("master"), "CREATE DATABASE " + Quote(unfinished) + " ON (NAME = church, FILENAME = " + Text(file + ".mdf") +
                ") LOG ON (NAME = church_log, FILENAME = " + Text(file + "_log.ldf") + ") COLLATE Latin1_General_CI_AS");
            try
            {
                Fill(churchName, examples);
                var users = new UserStore(On(unfinished));
                users.ChangePassword(username, users.Add(username, FirstRole), password);
                if (!SchemaCheck.IsUpToDate(On(unfinished))) throw new InvalidOperationException("The script for new databases is older than the program.");
                Execute(On("master"), "ALTER DATABASE " + Quote(unfinished) + " MODIFY NAME = " + Quote(database));
            }
            catch
            {
                try
                {
                    Execute(On("master"), "IF DB_ID(@p0) IS NOT NULL DROP DATABASE " + Quote(unfinished), unfinished);
                }
                catch (SqlException ex)
                {
                    Logger.Log(ex, "Removing an unfinished database");
                }

                throw;
            }
        }

        private void Fill(string churchName, bool examples)
        {
            RunScript(On(unfinished), ScriptName);
            if (examples) new ExampleData(On(unfinished)).Add();
            Execute(On(unfinished), "UPDATE dbo.FinanceSettings SET ChurchName = @p0", churchName);
            // The log starts with the first person, not with the steps above.
            Execute(On(unfinished), "TRUNCATE TABLE dbo.AuditLog");
        }

        internal static void RunScript(string connectionString, string name)
        {
            string script;
            using (Stream stream = typeof(DatabaseSetup).Assembly.GetManifestResourceStream(name))
            using (var reader = new StreamReader(stream)) script = reader.ReadToEnd();

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                foreach (string batch in Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase).Where(b => b.Trim() != ""))
                {
                    using (SqlCommand command = Db.Command(connection, batch))
                    {
                        command.CommandTimeout = 120;
                        command.ExecuteNonQuery();
                    }
                }
            }
        }

        private bool Exists(string name)
        {
            using (var connection = new SqlConnection(On("master")))
            using (SqlCommand command = Db.Command(connection, "SELECT COUNT(*) FROM sys.databases WHERE name = @p0", name))
            {
                connection.Open();
                return (int)command.ExecuteScalar() > 0;
            }
        }

        private bool IsLocal()
        {
            return new SqlConnectionStringBuilder(connectionString).DataSource.StartsWith("(localdb)", StringComparison.OrdinalIgnoreCase);
        }

        private static bool EngineInstalled()
        {
            using (RegistryKey machine = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
            using (RegistryKey versions = machine.OpenSubKey(@"SOFTWARE\Microsoft\Microsoft SQL Server Local DB\Installed Versions"))
                return versions != null && versions.SubKeyCount > 0;
        }

        /// <summary>A maintenance connection: the permission checks look at the role of a person, and there are no people yet.</summary>
        private string On(string name)
        {
            var given = new SqlConnectionStringBuilder(connectionString);
            return new SqlConnectionStringBuilder(connectionString)
            {
                InitialCatalog = name,
                ApplicationName = "Church database setup",
                WorkstationID = Environment.MachineName,
                Pooling = false,
                // The first start of the database engine on a computer can take a while.
                ConnectTimeout = given.ShouldSerialize("Connect Timeout") ? given.ConnectTimeout : 60
            }.ConnectionString;
        }

        private static void Execute(string connectionString, string sql, params object[] values)
        {
            using (var connection = new SqlConnection(connectionString))
            using (SqlCommand command = Db.Command(connection, sql, values))
            {
                command.CommandTimeout = 120;
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        // CREATE DATABASE accepts names and file locations only as text, so they are escaped here.
        private static string Quote(string name) => "[" + name.Replace("]", "]]") + "]";

        private static string Text(string value) => "N'" + value.Replace("'", "''") + "'";
    }
}
