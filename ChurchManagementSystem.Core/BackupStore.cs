using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace ChurchManagementSystem.Core
{
    /// <summary>
    /// Backs up and restores the church database. A backup is only kept if SQL Server can read it back,
    /// and a restore is first tried on a temporary copy.
    /// </summary>
    public sealed class BackupStore
    {
        private readonly string connectionString;
        private readonly string database;

        public BackupStore(string connectionString)
        {
            this.connectionString = connectionString;
            database = new SqlConnectionStringBuilder(connectionString).InitialCatalog;
        }

        /// <summary>When a backup was last made with this program, or null.</summary>
        public DateTime? LastBackup()
        {
            object last = Table(connectionString, "SELECT MAX(At) FROM dbo.AuditLog WHERE Action = 'Backup made'").Rows[0][0];
            return last == DBNull.Value ? (DateTime?)null : (DateTime)last;
        }

        public string Create(string folder, string purpose = "backup")
        {
            RequireAccess();
            Directory.CreateDirectory(folder);
            string file = Path.Combine(folder, database + "_" + purpose + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".bak");
            Execute(connectionString, "BACKUP DATABASE " + Quote(database) + " TO DISK = @p0 WITH CHECKSUM, FORMAT", file);
            Verify(file);
            new UserStore(connectionString).Audit("Backup made", Path.GetFileName(file));
            return file;
        }

        /// <summary>
        /// Checks the file on a temporary copy, saves the current data, and only then replaces it.
        /// Returns the backup of the data that was replaced.
        /// </summary>
        public string Restore(string file, string safetyFolder)
        {
            RequireAccess();
            Verify(file);
            CheckOnCopy(file);
            string safety = Create(safetyFolder, "before_restore");

            string master = On("master");
            SqlConnection.ClearAllPools();
            try
            {
                Execute(master, "ALTER DATABASE " + Quote(database) + " SET SINGLE_USER WITH ROLLBACK IMMEDIATE; " +
                    "RESTORE DATABASE " + Quote(database) + " FROM DISK = @p0 WITH REPLACE, CHECKSUM" + Moves(file, CurrentFiles()), file);
            }
            catch (SqlException)
            {
                Execute(master, "IF DATABASEPROPERTYEX(@p0, 'Status') = 'RESTORING' RESTORE DATABASE " + Quote(database) +
                    " FROM DISK = @p1 WITH REPLACE, CHECKSUM" + Moves(safety, CurrentFiles()), database, safety);
                throw;
            }
            finally
            {
                Execute(master, "ALTER DATABASE " + Quote(database) + " SET MULTI_USER");
            }

            new UserStore(connectionString).Audit("Restored", Path.GetFileName(file));
            return safety;
        }

        private void RequireAccess()
        {
            Execute(connectionString, "EXEC dbo.CheckAccess 'Backup', 2");
        }

        private void Verify(string file)
        {
            Execute(On("master"), "RESTORE VERIFYONLY FROM DISK = @p0 WITH CHECKSUM", file);
        }

        private void CheckOnCopy(string file)
        {
            string copy = database + "_check_" + Guid.NewGuid().ToString("N").Substring(0, 8);
            string folder = Path.GetDirectoryName((string)CurrentFiles().Rows[0]["physical_name"]);
            var target = new DataTable();
            target.Columns.Add("type_desc");
            target.Columns.Add("physical_name");
            target.Rows.Add("ROWS", Path.Combine(folder, copy + ".mdf"));
            target.Rows.Add("LOG", Path.Combine(folder, copy + ".ldf"));
            try
            {
                Execute(On("master"), "RESTORE DATABASE " + Quote(copy) + " FROM DISK = @p0 WITH CHECKSUM" + Moves(file, target), file);
                if (!SchemaCheck.IsUpToDate(On(copy)))
                    throw new UserMessageException("This is not a backup of the church database, or it is from an older version of the program. Nothing was changed.");
                Execute(On(copy), "DBCC CHECKDB WITH NO_INFOMSGS");
                Execute(On(copy), "IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Role = 'System Administrator' AND IsActive = 1) " +
                    "THROW 50103, 'This backup has no active System Administrator.', 1;");
            }
            finally
            {
                SqlConnection.ClearAllPools();
                Execute(On("master"), "IF DB_ID(@p0) IS NOT NULL DROP DATABASE " + Quote(copy), copy);
            }
        }

        /// <summary>Puts the files of the backup where the database keeps its files on this computer.</summary>
        private string Moves(string file, DataTable target)
        {
            DataTable source = Table(On("master"), "RESTORE FILELISTONLY FROM DISK = @p0", file);
            if (source.Rows.Count != 2 || target.Rows.Count != 2)
                throw new UserMessageException("This is not a backup of the church database. Nothing was changed.");
            string moves = "";
            foreach (DataRow row in source.Rows)
            {
                string type = (string)row["Type"] == "L" ? "LOG" : "ROWS";
                string path = (string)target.Select("type_desc = '" + type + "'")[0]["physical_name"];
                moves += ", MOVE " + Text((string)row["LogicalName"]) + " TO " + Text(path);
            }

            return moves;
        }

        private DataTable CurrentFiles()
        {
            return Table(On("master"), "SELECT type_desc, physical_name FROM sys.master_files WHERE database_id = DB_ID(@p0)", database);
        }

        private string On(string name)
        {
            return new SqlConnectionStringBuilder(connectionString) { InitialCatalog = name, Pooling = false }.ConnectionString;
        }

        // RESTORE accepts names and file locations only as text, so they are escaped here.
        private static string Quote(string name) => "[" + name.Replace("]", "]]") + "]";

        private static string Text(string value) => "N'" + value.Replace("'", "''") + "'";

        private static DataTable Table(string connectionString, string sql, params object[] values)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var adapter = Db.Adapter(connection, sql, values))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        private static void Execute(string connectionString, string sql, params object[] values)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = Db.Command(connection, sql, values))
            {
                command.CommandTimeout = 600;
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}
