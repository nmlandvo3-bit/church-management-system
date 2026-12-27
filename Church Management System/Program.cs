using System;
using ChurchManagementSystem.Core;
using System.Configuration;
using System.Windows.Forms;

namespace Church_Management_System
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            if (Environment.OSVersion.Version.Major >= 6)
                SetProcessDPIAware();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (sender, e) => ReportUnexpected(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (sender, e) => Logger.Log(e.ExceptionObject as Exception, "Fatal");
            if (!DatabaseIsReady()) return;
            Application.Run(new Form1());
        }

        private static bool DatabaseIsReady()
        {
            string message;
            try
            {
                switch (new DatabaseSetup(ChurchManagementSystem.Core.Session.ConnectionString).State())
                {
                    case DatabaseState.Ready:
                        return true;
                    case DatabaseState.Missing:
                        using (var setup = new Security.SetupForm()) return setup.ShowDialog() == DialogResult.OK;
                    case DatabaseState.NoEngine:
                        message = "The database engine (Microsoft SQL Server LocalDB) is missing on this computer. Please run the church program's installer again.";
                        break;
                    default:
                        message = "The church database must be updated before this version can be used. Please contact your administrator.";
                        break;
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex, "Database check at startup");
                message = "The church database could not be opened. Please contact your administrator.";
            }

            MessageBox.Show(message, "Church Management System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        private static void ReportUnexpected(Exception ex)
        {
            if (ex is System.Data.SqlClient.SqlException sql && sql.Errors[0].Number == 50100)
            {
                // The database refused a change that this role does not allow. The screen is closed because its connection may still be open.
                MessageBox.Show(sql.Errors[0].Message, "Access", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (Form.ActiveForm is ChurchForm form) form.Close();
                return;
            }

            Logger.Log(ex, "Unexpected");
            MessageBox.Show("An unexpected error occurred. Please contact support.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();
    }
}
