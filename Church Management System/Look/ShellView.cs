using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.Look
{
    /// <summary>What a signed-in person sees: the side menu, the bar at the top and the dashboard.</summary>
    internal sealed class ShellView : Panel
    {
        private readonly SideMenu menu;
        private readonly DashboardView dashboard;
        private readonly Label user;

        public ShellView(Image logo, Action signOut)
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.Page;
            menu = new SideMenu(logo, OpenScreen, Reload);
            dashboard = new DashboardView(OpenScreen);

            var bar = new Panel { Dock = DockStyle.Top, Height = Theme.Px(64), BackColor = Theme.Surface };
            FlatButton toggle = BarButton("", "\uE700", 48);
            toggle.AccessibleName = "Show or hide the menu";
            toggle.Location = new Point(Theme.Px(8), Theme.Px(13));
            toggle.Click += (sender, e) => menu.Visible = !menu.Visible;
            var title = new Label { Text = "Dashboard", Font = Theme.Title, ForeColor = Theme.Text, AutoSize = true, Location = new Point(Theme.Px(60), Theme.Px(8)) };
            var date = new Label { Text = DateTime.Today.ToString("dddd, d MMMM yyyy", CultureInfo.InvariantCulture), Font = Theme.Small, ForeColor = Theme.TextMuted, AutoSize = true, Location = new Point(Theme.Px(62), Theme.Px(37)) };

            var account = new FlowLayoutPanel { Dock = DockStyle.Right, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, AutoSize = true, Padding = new Padding(0, Theme.Px(13), Theme.Px(16), 0) };
            user = new Label { Font = Theme.Small, ForeColor = Theme.Text, TextAlign = ContentAlignment.MiddleRight, AutoSize = false, AutoEllipsis = true, Size = new Size(Theme.Px(210), Theme.Px(38)), Margin = new Padding(0, 0, Theme.Px(8), 0) };
            FlatButton password = BarButton("My account", "\uE77B", 140);
            var tips = new ToolTip();
            Disposed += (sender, e) => tips.Dispose();
            tips.SetToolTip(password, "My account");
            password.Click += (sender, e) => OpenScreen(typeof(AccountForm), null);
            FlatButton leave = BarButton("Sign out", "\uF3B1", 118);
            tips.SetToolTip(leave, "Sign out");
            leave.Click += (sender, e) => signOut();
            account.Controls.AddRange(new Control[] { user, password, leave });
            var line = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Theme.Border };
            bar.Controls.AddRange(new Control[] { toggle, title, date, account, line });
            bar.Resize += (sender, e) =>
            {
                // In a narrow window the two buttons keep only their icons, so the title still fits.
                bool narrow = bar.Width < Theme.Px(800);
                foreach (FlatButton button in new[] { password, leave })
                {
                    button.Text = narrow ? "" : button.AccessibleName;
                    button.Width = Theme.Px(narrow ? 46 : button == password ? 140 : 118);
                }
            };

            var right = new Panel { Dock = DockStyle.Fill };
            right.Controls.Add(dashboard);
            right.Controls.Add(bar);
            Controls.Add(right);
            Controls.Add(menu);
            ShowUser();
        }

        public void Reload()
        {
            dashboard.Reload();
        }

        private static FlatButton BarButton(string text, string icon, int width)
        {
            return new FlatButton { Text = text, AccessibleName = text, Icon = icon, Size = new Size(Theme.Px(width), Theme.Px(38)), BackColor = Theme.Surface, ForeColor = Theme.Text, Hover = Theme.Page, Margin = new Padding(0) };
        }

        private void ShowUser()
        {
            user.Text = Session.Username + "\n" + Session.Role;
        }

        /// <summary>Opens a screen in its own window. The figures are read again afterwards, because they may have changed.</summary>
        private void OpenScreen(Type screen, object start)
        {
            using (var form = (Form)(start == null ? Activator.CreateInstance(screen) : Activator.CreateInstance(screen, start))) form.ShowDialog(FindForm());
            if (IsDisposed || !Session.IsSignedIn) return;
            ShowUser();
            Reload();
        }
    }
}
