using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.Look
{
    /// <summary>Shortcuts, figures and charts, all read from the church database.</summary>
    internal sealed class DashboardView : CardsView
    {
        private readonly Action<Type, object> open;
        private int? year;

        public DashboardView(Action<Type, object> open)
        {
            this.open = open;
        }

        public void Reload()
        {
            DashboardData data = null;
            if (!Account.Try(() => data = new DashboardStore(Session.ConnectionString).Read(DateTime.Today, year))) return;
            Clear();

            foreach (MenuEntry entry in MenuGroup.All.SelectMany(g => g.Entries).Where(e => e.Shortcut != null && Screens.Allowed(e.Screen)).Take(5))
            {
                var button = new FlatButton { Text = entry.Shortcut, Icon = "\uE8A7", Outlined = true, BackColor = Theme.Surface, ForeColor = Theme.Accent, Hover = Color.FromArgb(0xE4, 0xF1, 0xEF), Font = Theme.Strong };
                button.Width = Theme.Px(62) + TextRenderer.MeasureText(entry.Shortcut, Theme.Strong).Width;
                button.Click += (sender, e) => open(entry.Screen, entry.Start);
                Shortcuts.Add(button);
            }

            AddTiles(data);
            if (data.Finance != null)
            {
                var chart = new FinanceChart(data.Finance) { Height = Theme.Px(340) };
                chart.YearChosen += chosen =>
                {
                    year = chosen;
                    BeginInvoke(new Action(Reload));
                };
                Items.Add(chart);
            }

            if (data.Members != null)
            {
                var groups = new BarCard(data.Members.Groups.Select(g => new KeyValuePair<string, decimal>(g.Key, g.Value)).ToList(), n => n.ToString("0")) { Heading = "Members by group", Empty = "No members are recorded yet." };
                groups.Height = groups.WantedHeight;
                Items.Add(groups);
            }

            if (data.Services != null)
            {
                var services = new ServicesCard(data.Services);
                services.Height = services.WantedHeight;
                Items.Add(services);
            }

            Apply();
        }

        private void AddTiles(DashboardData data)
        {
            if (data.Members != null) Tile("Members", data.Members.Total.ToString(), data.Members.JoinedThisYear + " joined in " + DateTime.Today.Year, typeof(ChurchMemberFiles.MembersForm));
            if (data.Finance != null)
            {
                FinanceFigures f = data.Finance;
                Tile("Income", FinanceChart.Money(f.TotalIncome), "In " + f.Year, typeof(ChurchFinances.FinanceForm), FinanceView.Transactions);
                Tile("Expenses", FinanceChart.Money(f.TotalExpenses), "In " + f.Year, typeof(ChurchFinances.FinanceForm), FinanceView.Transactions);
                Tile("Balance", FinanceChart.Money(f.Balance), "Income minus expenses in " + f.Year, typeof(ChurchFinances.FinanceForm), FinanceView.Dashboard);
            }

            if (data.Services != null) Tile("Church services", data.Services.ThisYear.ToString(), "Recorded in " + DateTime.Today.Year, typeof(Ministries.MinistriesForm));
            if (data.Staff.HasValue) Tile("Staff", data.Staff.ToString(), "Staff members", typeof(ChurchStuff.StaffForm));
            if (data.Assets != null) Tile("Assets available", data.Assets.Available.ToString(), data.Assets.OnLoan + " on loan", typeof(ChurchMemberFiles.ManageAssets.AssetsForm));
            if (data.Admissions.HasValue) Tile("Preschool admissions", data.Admissions.ToString(), "Learners with full details", typeof(Pre_School.LearnersForm));
            if (data.ClassLearners.HasValue) Tile("Preschool classes", data.ClassLearners.ToString(), "Learners on the class lists", typeof(Pre_School.ClassesForm));
        }

        private void Tile(string label, string figure, string note, Type screen, object start = null)
        {
            var tile = new FigureTile(label, figure, note);
            tile.Click += (sender, e) => open(screen, start);
            Tiles.Add(tile);
        }
    }
}
