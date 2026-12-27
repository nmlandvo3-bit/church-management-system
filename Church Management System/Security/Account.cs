using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using ChurchManagementSystem.Core;

namespace Church_Management_System.Security
{
    /// <summary>Small steps shared by the sign-in, password and administration screens.</summary>
    internal static class Account
    {
        /// <summary>Runs an action. Problems the person can fix are shown; others are logged and described in general terms.</summary>
        public static bool Try(Action action)
        {
            try
            {
                action();
                return true;
            }
            catch (UserMessageException ex)
            {
                Warn(ex.Message);
            }
            catch (SqlException ex) when (ex.Errors[0].Number >= 50100 && ex.Errors[0].Number < 50200)
            {
                Warn(ex.Errors[0].Message);
            }
            catch (Exception ex)
            {
                Logger.Log(ex, "Security");
                MessageBox.Show("This could not be done. The details are in the program's log file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return false;
        }

        public static bool Confirm(string password)
        {
            return Try(() => new UserStore(Session.ConnectionString).ConfirmPassword(Session.Username, password));
        }

        public static void ShowNewRecoveryCode()
        {
            string code = null;
            if (!Try(() => code = new UserStore(Session.ConnectionString).NewRecoveryCode(Session.Username))) return;
            MessageBox.Show("Your recovery code is:\n\n" + code + "\n\nWrite it down and lock it away. It lets you choose a new password if you forget yours, " +
                "and works once. It cannot be shown again.", "Recovery code", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static void Warn(string message)
        {
            MessageBox.Show(message, "Church Management System", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
