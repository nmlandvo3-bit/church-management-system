using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.Look
{
    /// <summary>A screen in the side menu.</summary>
    internal sealed class MenuEntry
    {
        public MenuEntry(string text, Type screen, string shortcut = null, string words = "", object start = null)
        {
            Text = text;
            Screen = screen;
            Shortcut = shortcut;
            Words = words;
            Start = start;
        }

        public string Text { get; }
        public Type Screen { get; }

        /// <summary>The text of its button on the dashboard, or null for no button.</summary>
        public string Shortcut { get; }

        /// <summary>Other words that find this screen in the search.</summary>
        public string Words { get; }

        /// <summary>What the screen shows first, or null. It is passed to the constructor.</summary>
        public object Start { get; }
    }

    internal sealed class MenuGroup
    {
        public MenuGroup(string text, string icon, params MenuEntry[] entries)
        {
            Text = text;
            Icon = icon;
            Entries = entries;
        }

        public string Text { get; }
        public string Icon { get; }
        public MenuEntry[] Entries { get; }

        /// <summary>Every screen that can be opened from the main window.</summary>
        public static readonly MenuGroup[] All =
        {
            new MenuGroup("Members", "\uE716",
                new MenuEntry("All members", typeof(ChurchMemberFiles.MembersForm), "Find a member", "find edit change delete photo print junior youth Bible study"),
                new MenuEntry("Add member", typeof(ChurchMemberFiles.MemberForm), "Add member", "new"),
                new MenuEntry("Church statistics", typeof(ChurchMemberFiles.MemberStatisticsForm))),
            new MenuGroup("Ministries", "\uE787",
                new MenuEntry("Church services", typeof(Ministries.MinistriesForm), "Church services", "sermon preacher", ChurchManagementSystem.Core.MinistryView.Services),
                new MenuEntry("Absence register", typeof(Ministries.MinistriesForm), null, "absent", ChurchManagementSystem.Core.MinistryView.Absences),
                new MenuEntry("Baptisms", typeof(Ministries.MinistriesForm), null, "baptised", ChurchManagementSystem.Core.MinistryView.Baptisms),
                new MenuEntry("Converts", typeof(Ministries.MinistriesForm), null, "conversion", ChurchManagementSystem.Core.MinistryView.Converts),
                new MenuEntry("Deaths", typeof(Ministries.MinistriesForm), null, "died", ChurchManagementSystem.Core.MinistryView.Deaths),
                new MenuEntry("Teachers", typeof(Ministries.MinistriesForm), null, "add delete junior youth Bible study", ChurchManagementSystem.Core.MinistryView.Teachers),
                new MenuEntry("Ministry summary", typeof(Ministries.MinistriesForm), null, "totals", ChurchManagementSystem.Core.MinistryView.Summary)),
            new MenuGroup("Finance", "\uE8C7",
                new MenuEntry("Finance dashboard", typeof(ChurchFinances.FinanceForm), null, "money balance budget chart", ChurchManagementSystem.Core.FinanceView.Dashboard),
                new MenuEntry("Income and expenses", typeof(ChurchFinances.FinanceForm), "Income and expenses", "money tithe offering donation payment bill add find receipt voucher approve transfer", ChurchManagementSystem.Core.FinanceView.Transactions),
                new MenuEntry("Budgets", typeof(ChurchFinances.FinanceForm), null, "plan target", ChurchManagementSystem.Core.FinanceView.Budgets),
                new MenuEntry("Recurring items", typeof(ChurchFinances.FinanceForm), null, "rent salary monthly repeat", ChurchManagementSystem.Core.FinanceView.Recurring),
                new MenuEntry("Accounts and reconciliation", typeof(ChurchFinances.FinanceForm), null, "bank cash statement balance transfer", ChurchManagementSystem.Core.FinanceView.Accounts),
                new MenuEntry("Finance reports", typeof(ChurchFinances.FinanceForm), null, "income statement giving print pdf excel total surplus", ChurchManagementSystem.Core.FinanceView.Reports),
                new MenuEntry("Finance setup", typeof(ChurchFinances.FinanceForm), null, "category payment method year month close approval", ChurchManagementSystem.Core.FinanceView.Setup)),
            new MenuGroup("Assets", "\uE7B8",
                new MenuEntry("Assets", typeof(ChurchMemberFiles.ManageAssets.AssetsForm), "Lend or return items")),
            new MenuGroup("Staff", "\uE779",
                new MenuEntry("All staff", typeof(ChurchStuff.StaffForm), null, "find edit change delete photo print role pastor usher"),
                new MenuEntry("Add staff member", typeof(ChurchStuff.StaffMemberForm), null, "new")),
            new MenuGroup("Preschool", "\uE7BE",
                new MenuEntry("Learners", typeof(Pre_School.LearnersForm), null, "find edit delete child parent mother father guardian medical photo print school report marks"),
                new MenuEntry("New admission", typeof(Pre_School.LearnerForm), "New admission", "add child learner"),
                new MenuEntry("Class lists", typeof(Pre_School.ClassesForm), null, "class A B learners class teacher add remove print empty"),
                new MenuEntry("Attendance register", typeof(Pre_School.RegisterForm), "Attendance register", "present absent week view delete"),
                new MenuEntry("Timetable", typeof(Pre_School.TimetableForm), null, "lessons subjects time"),
                new MenuEntry("Preschool teachers", typeof(Pre_School.PreschoolTeachersForm), null, "find add edit delete national id")),
            new MenuGroup("Tools", "\uE90F",
                new MenuEntry("Send an email", typeof(SendMailFiles.MailForm), null, "mail message write"),
                new MenuEntry("View a PDF", typeof(AdditionalRecords.PDFViewer)),
                new MenuEntry("Camera", typeof(AdditionalRecords.Camera))),
            new MenuGroup("Administration", "\uE713",
                new MenuEntry("Users and roles", typeof(UsersForm)),
                new MenuEntry("Email settings", typeof(EmailSettingsForm), null, "mail gmail smtp password set up"),
                new MenuEntry("Audit log", typeof(AuditLogForm)),
                new MenuEntry("Backup and restore", typeof(BackupForm)))
        };
    }

    /// <summary>The menu at the left. It lists only the screens the signed-in person may open.</summary>
    internal sealed class SideMenu : Panel
    {
        private const string Closed = "\uE70D", Opened = "\uE70E";
        private readonly TextBox search = new TextBox { Font = Theme.Body, BorderStyle = BorderStyle.FixedSingle, AccessibleName = "Find a screen" };
        private readonly Panel list = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Theme.Navy };
        private readonly Action<Type, object> open;
        private readonly Action refresh;
        private readonly MenuGroup[] groups;
        private string openGroup;

        public SideMenu(Image logo, Action<Type, object> open, Action refresh)
        {
            this.open = open;
            this.refresh = refresh;
            groups = MenuGroup.All.Select(g => new MenuGroup(g.Text, g.Icon, g.Entries.Where(e => Screens.Allowed(e.Screen)).ToArray())).Where(g => g.Entries.Length > 0).ToArray();
            Dock = DockStyle.Left;
            Width = Theme.Px(264);
            BackColor = Theme.Navy;

            var head = new Panel { Dock = DockStyle.Top, Height = Theme.Px(134), BackColor = Theme.Navy };
            var picture = new PictureBox { Image = logo, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.White, Bounds = Box(16, 16, 40, 48) };
            var name = new Label { Text = Church.Name, Font = Theme.Heading, ForeColor = Color.White, AutoEllipsis = true, Bounds = Box(66, 17, 194, 24) };
            var system = new Label { Text = "Church Management", Font = Theme.Small, ForeColor = Theme.NavyMuted, Bounds = Box(67, 41, 194, 20) };
            var hint = new Label { Text = "Find a screen", Font = Theme.Small, ForeColor = Theme.NavyMuted, Bounds = Box(15, 76, 200, 19) };
            search.Bounds = Box(18, 97, 228, 26);
            search.TextChanged += (sender, e) => Fill();
            search.KeyDown += Search_KeyDown;
            head.Controls.AddRange(new Control[] { picture, name, system, hint, search });
            Controls.Add(list);
            Controls.Add(head);
            Fill();
        }

        private static Rectangle Box(int x, int y, int width, int height)
        {
            return new Rectangle(Theme.Px(x), Theme.Px(y), Theme.Px(width), Theme.Px(height));
        }

        private void Search_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter || search.Text.Trim() == "") return;
            e.SuppressKeyPress = true;
            MenuEntry first = Found().FirstOrDefault();
            if (first != null) open(first.Screen, first.Start);
        }

        private IEnumerable<MenuEntry> Found()
        {
            string text = search.Text.Trim();
            return groups.SelectMany(g => g.Entries.Where(e => Has(e.Text, text) || Has(e.Words, text) || Has(g.Text, text)));
        }

        private static bool Has(string text, string part)
        {
            return text.IndexOf(part, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        private void Fill()
        {
            list.SuspendLayout();
            foreach (Control old in list.Controls.Cast<Control>().ToArray()) old.Dispose();
            var buttons = new List<Control>();
            if (search.Text.Trim() != "")
            {
                foreach (MenuEntry entry in Found()) buttons.Add(Entry(entry, null, 0));
                if (buttons.Count == 0) buttons.Add(new Label { Text = "No screen has that name.", Font = Theme.Body, ForeColor = Theme.NavyMuted, Height = Theme.Px(40), Padding = new Padding(Theme.Px(15), Theme.Px(8), 0, 0) });
            }
            else
            {
                var home = new FlatButton { Text = "Dashboard", Icon = "\uE80F", Active = true };
                home.Click += (sender, e) => refresh();
                buttons.Add(home);
                foreach (MenuGroup group in groups)
                {
                    if (group.Entries.Length == 1 && group.Entries[0].Text == group.Text)
                    {
                        buttons.Add(Entry(group.Entries[0], group.Icon, 0));
                        continue;
                    }

                    bool isOpen = openGroup == group.Text;
                    var button = new FlatButton { Text = group.Text, Icon = group.Icon, EndIcon = isOpen ? Opened : Closed, AccessibleDescription = isOpen ? "Open group" : "Closed group" };
                    button.Click += (sender, e) => Toggle(group.Text);
                    buttons.Add(button);
                    if (isOpen) buttons.AddRange(group.Entries.Select(e => Entry(e, null, 30)));
                }
            }

            int y = 0;
            for (int i = 0; i < buttons.Count; i++)
            {
                Control control = buttons[i];
                control.TabIndex = i;
                if (control is FlatButton)
                {
                    control.BackColor = Theme.Navy;
                    control.ForeColor = Theme.NavyText;
                    control.Height = Theme.Px(((FlatButton)control).Indent > 0 ? 34 : 42);
                }

                control.SetBounds(0, y, Width - SystemInformation.VerticalScrollBarWidth, control.Height);
                y += control.Height;
            }

            list.Controls.AddRange(buttons.ToArray());
            list.ResumeLayout();
        }

        private FlatButton Entry(MenuEntry entry, string icon, int indent)
        {
            var button = new FlatButton { Text = entry.Text, Icon = icon, Indent = indent };
            button.Click += (sender, e) => open(entry.Screen, entry.Start);
            return button;
        }

        private void Toggle(string group)
        {
            openGroup = openGroup == group ? null : group;

            // The click is still being handled by the button that is about to be replaced.
            BeginInvoke(new Action(() =>
            {
                Fill();
                list.Controls.OfType<FlatButton>().First(b => b.Text == group && b.EndIcon != null).Focus();
            }));
        }
    }
}
