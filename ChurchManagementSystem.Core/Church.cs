using System;
using System.Data.SqlClient;

namespace ChurchManagementSystem.Core
{
    /// <summary>The name of the church, for windows and printed pages. It is changed under Finance, with the text on receipts.</summary>
    public static class Church
    {
        private static string name;

        public static string Name
        {
            get
            {
                if (name != null) return name;
                try
                {
                    name = new FinanceStore(Session.ConnectionString).Settings().ChurchName;
                }
                catch (SqlException ex)
                {
                    Logger.Log(ex, "Reading the church name");
                    return "Church";
                }

                return name;
            }
        }

        /// <summary>Reads the name again the next time it is needed.</summary>
        public static void Forget()
        {
            name = null;
        }
    }
}
