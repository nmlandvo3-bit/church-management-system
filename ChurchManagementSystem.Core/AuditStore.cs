using System;
using System.Data;
using System.Data.SqlClient;

namespace ChurchManagementSystem.Core
{
    /// <summary>Reads the audit log. People only see entries about areas that their own role may view.</summary>
    public static class AuditStore
    {
        public const int MostRows = 1000;

        public static DataTable Find(string connectionString, DateTime from, DateTime to, string text)
        {
            const string sql = "SELECT TOP (1000) l.At AS [When], l.Username AS [Who], l.Action AS [What], l.TableName AS [Table], " +
                "l.RecordCount AS [Records], l.Details, l.OldValues AS [Before], l.NewValues AS [After] " +
                "FROM dbo.AuditLog l LEFT JOIN dbo.TableAreas a ON a.TableName = l.TableName " +
                "WHERE dbo.UserLevel('Audit') >= 1 AND (a.Area IS NULL OR a.Area = 'System' OR dbo.UserLevel(a.Area) >= 1) AND l.At >= @p0 AND l.At < @p1 " +
                "AND (@p2 = '' OR CHARINDEX(@p2, CONCAT(l.Username, ' ', l.Action, ' ', l.TableName, ' ', l.Details, ' ', l.OldValues, ' ', l.NewValues)) > 0) " +
                "ORDER BY l.AuditID DESC";
            using (var connection = new SqlConnection(connectionString))
            using (var adapter = Db.Adapter(connection, sql, from.Date, to.Date.AddDays(1), (text ?? "").Trim()))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }
    }
}
