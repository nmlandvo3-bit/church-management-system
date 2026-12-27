using System;
using System.Data;
using System.Data.SqlClient;

namespace ChurchManagementSystem.Core
{
    /// <summary>
    /// Builds SQL Server commands whose values are always sent as typed parameters.
    /// Values are named by position: @p0, @p1, and so on.
    /// </summary>
    public static class Db
    {
        public static SqlCommand Command(SqlConnection connection, string sql, params object[] values)
        {
            var command = new SqlCommand { Connection = connection };
            SetText(command, sql, values);
            return command;
        }

        public static SqlDataAdapter Adapter(SqlConnection connection, string sql, params object[] values)
        {
            return new SqlDataAdapter(Command(connection, sql, values));
        }

        /// <summary>Sets the text and replaces all parameters of an existing command.</summary>
        public static void SetText(SqlCommand command, string sql, params object[] values)
        {
            command.CommandText = sql;
            command.Parameters.Clear();
            for (int i = 0; i < values.Length; i++)
            {
                command.Parameters.Add(Parameter("@p" + i, values[i]));
            }
        }

        public static SqlParameter Parameter(string name, object value)
        {
            if (value == null || value == DBNull.Value)
            {
                return new SqlParameter(name, SqlDbType.NVarChar, 4000) { Value = DBNull.Value };
            }

            if (value is string text)
            {
                // A fixed size lets SQL Server reuse one query plan. -1 means nvarchar(max).
                return new SqlParameter(name, SqlDbType.NVarChar, text.Length > 4000 ? -1 : 4000) { Value = text };
            }

            if (value is int) return new SqlParameter(name, SqlDbType.Int) { Value = value };
            if (value is long) return new SqlParameter(name, SqlDbType.BigInt) { Value = value };
            if (value is decimal) return new SqlParameter(name, SqlDbType.Decimal) { Value = value };
            if (value is double) return new SqlParameter(name, SqlDbType.Float) { Value = value };
            if (value is DateTime) return new SqlParameter(name, SqlDbType.DateTime2) { Value = value };
            if (value is byte[]) return new SqlParameter(name, SqlDbType.VarBinary, -1) { Value = value };

            throw new ArgumentException("Unsupported parameter type: " + value.GetType().Name, nameof(value));
        }
    }
}
