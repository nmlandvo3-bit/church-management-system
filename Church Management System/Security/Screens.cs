using System;
using System.Collections.Generic;
using System.Linq;
using ChurchManagementSystem.Core;

namespace Church_Management_System.Security
{
    /// <summary>
    /// The access each screen needs. A screen missing from this list never opens.
    /// This decides what people can see; the database checks every change again.
    /// </summary>
    public static class Screens
    {
        private const string Root = "Church_Management_System.";
        private static readonly Dictionary<string, List<KeyValuePair<Area, AccessLevel>>> Needs = new Dictionary<string, List<KeyValuePair<Area, AccessLevel>>>();
        private static readonly HashSet<string> BeforeSignIn = new HashSet<string> { "Security.RecoveryForm", "Security.NewPasswordForm", "Security.LockForm", "Security.SetupForm" };
        private static readonly HashSet<string> Everyone = new HashSet<string>
        {
            "Security.AccountForm", "AdditionalRecords.PDFViewer"
        };

        static Screens()
        {
            Add(Area.Assets, AccessLevel.View,
                "ChurchMemberFiles.ManageAssets.AssetsForm");
            Add(Area.Assets, AccessLevel.Change,
                "ChurchMemberFiles.ManageAssets.AssetItemForm",
                "ChurchMemberFiles.ManageAssets.AssetLoanForm",
                "ChurchMemberFiles.ManageAssets.AssetQuantityForm");
            Add(Area.Audit, AccessLevel.View,
                "Security.AuditLogForm");
            Add(Area.Backup, AccessLevel.Change,
                "Security.BackupForm");
            Add(Area.Finance, AccessLevel.Change,
                "ChurchFinances.ReconcileForm");
            Add(Area.Finance, AccessLevel.View,
                "ChurchFinances.FinanceDialog", // Also shows details. The database decides who may save.
                "ChurchFinances.FinanceForm");
            Add(Area.Members, AccessLevel.Change,
                "AdditionalRecords.Camera",
                "ChurchMemberFiles.MemberForm",
                "SendMailFiles.MailForm");
            Add(Area.Members, AccessLevel.Delete,
                "ChurchMemberFiles.DeleteAllMembersForm");
            Add(Area.Members, AccessLevel.View,
                "ChurchMemberFiles.MembersForm",
                "ChurchMemberFiles.MemberStatisticsForm");
            Add(Area.Ministries, AccessLevel.Change,
                "Ministries.MinistryRecordForm");
            Add(Area.Ministries, AccessLevel.View,
                "Ministries.MinistriesForm");
            Add(Area.PreschoolClasses, AccessLevel.Delete,
                "Pre_School.DeleteClassRecordsForm");
            Add(Area.PreschoolClasses, AccessLevel.View,
                "Pre_School.ClassesForm",
                "Pre_School.RegisterForm",
                "Pre_School.SubjectsForm",
                "Pre_School.TimetableForm");
            Add(Area.PreschoolRecords, AccessLevel.Change,
                "Pre_School.LearnerForm",
                "Pre_School.PreschoolTeacherForm");
            Add(Area.PreschoolRecords, AccessLevel.Delete,
                "Pre_School.DeleteAllLearnersForm");
            Add(Area.PreschoolRecords, AccessLevel.View,
                "Pre_School.LearnersForm",
                "Pre_School.MarkSheetForm",
                "Pre_School.PreschoolTeachersForm");
            Add(Area.Staff, AccessLevel.Change, "ChurchStuff.StaffMemberForm");
            Add(Area.Staff, AccessLevel.View, "ChurchStuff.StaffForm");
            Add(Area.Users, AccessLevel.Change,
                "Security.EmailSettingsForm",
                "Security.UsersForm");
        }

        public static bool Allowed(Type form)
        {
            string name = form.FullName.Substring(Root.Length);
            if (BeforeSignIn.Contains(name)) return true;
            if (!Session.IsSignedIn) return false;
            return Everyone.Contains(name) || (Needs.TryGetValue(name, out var needs) && needs.All(n => Session.Can(n.Key, n.Value)));
        }

        private static void Add(Area area, AccessLevel level, params string[] forms)
        {
            foreach (string form in forms)
            {
                if (!Needs.TryGetValue(form, out var needs)) Needs[form] = needs = new List<KeyValuePair<Area, AccessLevel>>();
                needs.Add(new KeyValuePair<Area, AccessLevel>(area, level));
            }
        }
    }
}
