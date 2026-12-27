using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace ChurchManagementSystem.Core
{
    /// <summary>Parts of the program that a role can be given access to. The names match dbo.RolePermissions.Area.</summary>
    public enum Area { Members, Ministries, Finance, Assets, Staff, PreschoolRecords, PreschoolClasses, Users, Audit, Backup }

    public enum AccessLevel { None = 0, View = 1, Change = 2, Delete = 3 }

    /// <summary>
    /// The person signed in to this copy of the program. Every connection carries their user name,
    /// so the database can check their role and record who made each change.
    /// </summary>
    public static class Session
    {
        public const string ProgramName = "ChurchManagementSystem";
        public const string NotSignedIn = "(not signed in)";
        private const string ConnectionName = "Church_Management_System.Properties.Settings.ChurchdbsConnectionString";

        private static Dictionary<Area, AccessLevel> levels = new Dictionary<Area, AccessLevel>();

        public static string Username { get; private set; }
        public static string Role { get; private set; }
        public static bool IsSignedIn => Username != null;

        public static string ConnectionString =>
            For(ConfigurationManager.ConnectionStrings[ConnectionName].ConnectionString, Username);

        /// <summary>Adds the program and user name to a connection string.</summary>
        public static string For(string connectionString, string username)
        {
            return new SqlConnectionStringBuilder(connectionString)
            {
                ApplicationName = ProgramName,
                WorkstationID = username ?? NotSignedIn
            }.ConnectionString;
        }

        public static bool Can(Area area, AccessLevel level)
        {
            return levels.TryGetValue(area, out AccessLevel allowed) && allowed >= level;
        }

        public static void Start(SignedInUser user)
        {
            levels = new Dictionary<Area, AccessLevel>(user.Levels);
            Username = user.Username;
            Role = user.Role;
        }

        public static void Renamed(string username)
        {
            Username = username;
        }

        public static void End()
        {
            Username = null;
            Role = null;
            levels = new Dictionary<Area, AccessLevel>();
        }
    }

    public sealed class SignedInUser
    {
        public string Username { get; set; }
        public string Role { get; set; }
        public bool MustChangePassword { get; set; }
        public bool HasRecoveryCode { get; set; }
        public Dictionary<Area, AccessLevel> Levels { get; } = new Dictionary<Area, AccessLevel>();
    }

    /// <summary>A problem the person can fix. Its message is safe to show.</summary>
    public sealed class UserMessageException : Exception
    {
        public UserMessageException(string message) : base(message) { }
    }
}
