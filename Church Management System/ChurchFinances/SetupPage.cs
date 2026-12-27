using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.ChurchFinances
{
    /// <summary>Categories, payment methods, financial years and the rules for approval.</summary>
    internal sealed class SetupPage : FinancePage
    {
        // In the order of the buttons.
        private enum Part { Categories, Methods, Years, General }

        private static readonly string[] Names = { "Categories", "Payment methods", "Financial years", "Approval and receipts" };

        private readonly DataGridView grid = NewGrid();
        private readonly FlatButton[] parts = new FlatButton[4];
        private readonly Button add, change, addYear, close, reopen, settings;
        private readonly ComboBox year = List();
        private readonly Label note = Note();
        private Part part;
        private bool loading;

        public SetupPage(FinanceForm host) : base(host)
        {
            FlowLayoutPanel tabs = Row(), actions = Row();
            for (int i = 0; i < parts.Length; i++)
            {
                var chosen = (Part)i;
                parts[i] = new FlatButton { Text = Names[i], BackColor = Theme.Surface, ForeColor = Theme.Text, Hover = System.Drawing.Color.FromArgb(0xD5, 0xEC, 0xE8), Outlined = true, Height = Theme.Px(38), Margin = new Padding(0, 0, Theme.Px(6), Theme.Px(6)) };
                parts[i].Width = Theme.Px(34) + TextRenderer.MeasureText(Names[i], Theme.Body).Width;
                parts[i].Click += (sender, e) =>
                {
                    part = chosen;
                    Reload();
                };
                tabs.Controls.Add(parts[i]);
            }

            add = AddButton(actions, "Add", Add, true);
            change = AddButton(actions, "Change", Change);
            AddField(actions, "Financial year", year, 150);
            addYear = AddButton(actions, "Add financial year", AddYear, true);
            close = AddButton(actions, "Close month", () => SetClosed(true));
            reopen = AddButton(actions, "Reopen month", () => SetClosed(false));
            foreach (Button b in new[] { addYear, close, reopen }) b.Margin = new Padding(0, Theme.Px(17), Theme.Px(8), Theme.Px(6));
            settings = AddButton(actions, "Change", () =>
            {
                Form form = null;
                if (Account.Try(() => form = FinanceDialogs.Settings(Store))) Ask(form);
            }, true);
            year.SelectedIndexChanged += (sender, e) =>
            {
                if (!loading) Reload();
            };
            grid.CellDoubleClick += (sender, e) =>
            {
                if (e.RowIndex >= 0 && change.Visible) Change();
            };
            Arrange(grid, new Control[] { tabs, actions }, note);
        }

        public override void Reload()
        {
            for (int i = 0; i < parts.Length; i++)
            {
                parts[i].Active = i == (int)part;
                parts[i].Invalidate();
            }

            add.Visible = change.Visible = CanChange && part <= Part.Methods;
            year.Parent.Visible = part == Part.Years;
            addYear.Visible = part == Part.Years && CanChange;
            close.Visible = reopen.Visible = part == Part.Years && CanManage;
            settings.Visible = part == Part.General && CanManage;
            Account.Try(() =>
            {
                switch (part)
                {
                    case Part.Categories:
                        Show(grid, Listed(Store.Categories(null, true)), "Name:180", "Kind:80", "Type=Counts as:80", "Offered=In use:60");
                        note.Text = "A category that is not in use keeps its records, but is no longer offered.";
                        break;
                    case Part.Methods:
                        Show(grid, Listed(Store.Methods(true)), "Name:200", "Offered=In use:60");
                        note.Text = "";
                        break;
                    case Part.Years:
                        ShowYear();
                        break;
                    default:
                        ShowSettings();
                        break;
                }
            });
        }

        /// <summary>Shows Yes and No in place of a tick box that cannot be changed.</summary>
        private static DataTable Listed(DataTable table)
        {
            table.Columns.Add("Offered", typeof(string));
            foreach (DataRow r in table.Rows) r["Offered"] = (bool)r["In use"] ? "Yes" : "No";
            return table;
        }

        private void ShowYear()
        {
            loading = true;
            DataTable years = Store.Years();
            int? chosen = Choice.Of(year) ?? years.Rows.Cast<DataRow>().Where(r => (DateTime)r["StartDate"] <= DateTime.Today).Select(r => (int?)r["ID"]).FirstOrDefault();
            Choice.Fill(year, years, chosen);
            if (year.SelectedIndex < 0) year.SelectedIndex = 0;
            loading = false;
            DataTable months = Store.Periods(Choice.Of(year).Value);
            months.Columns.Add("Month", typeof(string));
            months.Columns.Add("State", typeof(string));
            foreach (DataRow r in months.Rows)
            {
                r["Month"] = ((DateTime)r["StartDate"]).ToString("MMMM yyyy", System.Globalization.CultureInfo.InvariantCulture);
                r["State"] = (bool)r["IsClosed"] ? "Closed" : "Open";
            }

            Show(grid, months, "Month:140", "Records:70", "State:70", "ClosedBy=Closed by:120", "ClosedAt=Closed on:90");
            note.Text = "Records of a closed month cannot be added, approved or voided.";
        }

        private void ShowSettings()
        {
            FinanceSettings s = Store.Settings();
            var table = new DataTable();
            table.Columns.Add("Setting", typeof(string));
            table.Columns.Add("Value", typeof(string));
            table.Rows.Add("Approval by a second person", s.ApprovalLimit.HasValue ? "Expenses from " + FinanceChart.Money(s.ApprovalLimit.Value) : "Not used");
            table.Rows.Add("Church name", s.ChurchName);
            table.Rows.Add("Address and phone", (s.ChurchDetails ?? "").Replace("\r\n", ", "));
            Show(grid, table, "Setting:80", "Value:200");
            note.Text = "";
        }

        private void Add()
        {
            Ask(part == Part.Categories ? FinanceDialogs.Category(Store, null) : FinanceDialogs.Method(Store, null));
        }

        private void Change()
        {
            DataRow r = Need(grid, part == Part.Categories ? "a category" : "a payment method");
            if (r != null) Ask(part == Part.Categories ? FinanceDialogs.Category(Store, r) : FinanceDialogs.Method(Store, r));
        }

        private void AddYear()
        {
            DateTime next = DateTime.Today;
            if (Account.Try(() => next = ((DateTime)Store.Years().Rows[0]["EndDate"]).AddDays(1))) Ask(FinanceDialogs.Year(Store, next));
        }

        private void SetClosed(bool closed)
        {
            DataRow r = Need(grid, "a month");
            if (r == null || (bool)r["IsClosed"] == closed) return;
            if (Sure(closed ? r["Month"] + " will be closed. Its records can then no longer change." : r["Month"] + " will be open again. Reports that were already handed out may no longer match.")) Do(() => Store.SetClosed((int)r["ID"], closed));
        }
    }
}
