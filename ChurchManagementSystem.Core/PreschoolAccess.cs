using System.Data.SqlClient;

namespace ChurchManagementSystem.Core
{
    /// <summary>The database refuses changes by itself. Reading the private preschool records is refused here.</summary>
    internal static class PreschoolAccess
    {
        public static SqlConnection Open(string connectionString, string refusal)
        {
            var connection = new SqlConnection(connectionString);
            try
            {
                connection.Open();
                using (SqlCommand command = Db.Command(connection, "SELECT CASE WHEN dbo.IsChurchProgram() = 1 AND dbo.UserLevel('PreschoolRecords') < 1 THEN 0 ELSE 1 END"))
                    if ((int)command.ExecuteScalar() == 0) throw new UserMessageException(refusal);
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }
    }
}
