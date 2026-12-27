using System.Data.SqlClient;

namespace ChurchManagementSystem.Core
{
    /// <summary>
    /// Stops this version of the program from running against a database that has not been updated.
    /// An older database would lose cents, or lack the users, permissions and audit log.
    /// </summary>
    public static class SchemaCheck
    {
        public const int RequiredVersion = 11;

        public static bool IsUpToDate(string connectionString)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (var command = Db.Command(connection, "SELECT OBJECT_ID('dbo.SchemaVersions')"))
                {
                    if (!(command.ExecuteScalar() is int)) return false;
                }

                using (var command = Db.Command(connection, "SELECT COUNT(*) FROM dbo.SchemaVersions WHERE Version <= @p0", RequiredVersion))
                {
                    return (int)command.ExecuteScalar() == RequiredVersion;
                }
            }
        }
    }
}
