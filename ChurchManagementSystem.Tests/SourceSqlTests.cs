using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChurchManagementSystem.Tests
{
    /// <summary>Checks the SQL written inside the desktop forms.</summary>
    [TestClass]
    public class SourceSqlTests
    {
        private const string Sql = @"\$?@?""\s*(select|insert|update|delete)\b(?:[^""\\]|\\.)*""";
        private const string Joined = Sql + @"\s*\+\s*(?!\s*"")|\$""[^""]*\b(select|insert|update|delete|where)\b[^""]*\{";

        [TestMethod]
        public void No_screen_joins_values_into_sql()
        {
            var unsafeSql = new List<string>();
            foreach (string file in Sources())
            {
                string code = WithoutComments(File.ReadAllText(file));
                foreach (Match m in Regex.Matches(code, Joined, RegexOptions.IgnoreCase))
                {
                    unsafeSql.Add(Path.GetFileName(file) + ": " + m.Value);
                }
            }

            Assert.AreEqual(0, unsafeSql.Count, string.Join(Environment.NewLine, unsafeSql));
        }

        [TestMethod]
        public void Every_converted_statement_is_valid_for_the_database()
        {
            var problems = new List<string>();
            using (var connection = new SqlConnection(TestDatabase.ConnectionString))
            {
                connection.Open();
                foreach (string file in Sources())
                {
                    string code = Regex.Replace(WithoutComments(File.ReadAllText(file)), @"""\s*\+\s*""", "");
                    foreach (Match m in Regex.Matches(code, Sql, RegexOptions.IgnoreCase))
                    {
                        string text = m.Value.Trim('$', '@', '"');
                        if (Regex.IsMatch(text, @"@p\d+[A-Za-z]")) problems.Add(Path.GetFileName(file) + ": missing space <= " + text);
                        if (!text.Contains("@p0") || !Regex.IsMatch(text, @"\b(from|into|set)\b", RegexOptions.IgnoreCase)) continue;
                        string error = Compile(connection, Regex.Replace(text, @"@\w+", "NULL"));
                        if (error != null) problems.Add(Path.GetFileName(file) + ": " + error + " <= " + text);
                    }
                }
            }

            Assert.AreEqual(0, problems.Count, string.Join(Environment.NewLine, problems));
        }

        [TestMethod]
        public void The_search_finds_statements_and_joined_values()
        {
            // The screens now leave their queries to the stores, so finding nothing there is right. This shows that the search still works.
            Assert.IsTrue(Sources().Any());
            Assert.IsTrue(Regex.IsMatch("Db.Command(con, \"delete from Users where Username = @p0\", name)", Sql, RegexOptions.IgnoreCase));
            Assert.IsTrue(Regex.IsMatch("\"select * from Users where Username = '\" + name", Joined, RegexOptions.IgnoreCase));
            Assert.IsFalse(Regex.IsMatch("\"select * from Users \" + \"where Username = @p0\"", Joined, RegexOptions.IgnoreCase));
        }

        [TestMethod]
        public void Compile_check_detects_a_wrong_column_or_table()
        {
            using (var connection = new SqlConnection(TestDatabase.ConnectionString))
            {
                connection.Open();
                StringAssert.Contains(Compile(connection, "select NoSuchColumn from Users"), "Invalid column name");
                StringAssert.Contains(Compile(connection, "delete from NoSuchTable"), "Invalid object name");
                Assert.IsNull(Compile(connection, "select Username from Users"));
            }
        }

        [TestMethod]
        public void No_password_is_written_in_the_source()
        {
            foreach (string file in Sources())
            {
                Assert.IsFalse(Regex.IsMatch(File.ReadAllText(file), @"\b(pass|password|pwd)\s*=\s*""[^""]+"""), file);
            }
        }

        private static string Compile(SqlConnection connection, string sql)
        {
            try
            {
                // Asking for the plan checks tables and columns without running the statement.
                Execute(connection, "SET SHOWPLAN_XML ON");
                Execute(connection, sql);
                return null;
            }
            catch (SqlException ex)
            {
                return ex.Message;
            }
            finally
            {
                Execute(connection, "SET SHOWPLAN_XML OFF");
            }
        }

        private static void Execute(SqlConnection connection, string sql)
        {
            using (var command = new SqlCommand(sql, connection))
            {
                command.ExecuteNonQuery();
            }
        }

        private static IEnumerable<string> Sources([CallerFilePath] string here = "")
        {
            string root = Path.Combine(Path.GetDirectoryName(here), "..", "Church Management System");
            return Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories)
                .Where(f => !f.EndsWith(".Designer.cs") && !Regex.IsMatch(f, @"[\\/](bin|obj)[\\/]"));
        }

        private static string WithoutComments(string code)
        {
            return Regex.Replace(code, @"^\s*//.*$", "", RegexOptions.Multiline);
        }
    }
}
