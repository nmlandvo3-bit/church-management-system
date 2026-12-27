using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.ChurchFinances
{
    /// <summary>One line of a list to choose from.</summary>
    internal sealed class Choice
    {
        public int? ID { get; set; }
        public string Name { get; set; }

        public override string ToString() => Name;

        public static void Fill(ComboBox box, DataTable table, int? chosen = null, string first = null)
        {
            box.BeginUpdate();
            box.Items.Clear();
            if (first != null) box.Items.Add(new Choice { Name = first });
            foreach (DataRow r in table.Rows) box.Items.Add(new Choice { ID = (int)r["ID"], Name = (string)r["Name"] });
            box.EndUpdate();
            Choice match = chosen.HasValue ? box.Items.Cast<Choice>().FirstOrDefault(c => c.ID == chosen) : null;
            if (match != null) box.SelectedItem = match;
            else if (first != null || box.Items.Count == 1) box.SelectedIndex = 0;
        }

        public static int? Of(ComboBox box) => (box.SelectedItem as Choice)?.ID;
    }

    /// <summary>What the pages of the Finance window share: rows of buttons and filters, and one kind of list.</summary>
    internal abstract class FinancePage : Panel
    {
        protected readonly FinanceForm Host;
        protected readonly FinanceStore Store = new FinanceStore(Session.ConnectionString);
        protected readonly FinanceReports Reports = new FinanceReports(Session.ConnectionString);

        protected FinancePage(FinanceForm host)
        {
            Host = host;
            Dock = DockStyle.Fill;
            BackColor = Theme.Page;
            Font = Theme.Body;
            Padding = new Padding(Theme.Px(20), Theme.Px(14), Theme.Px(20), Theme.Px(12));
        }

        public abstract void Reload();

        protected static bool CanChange => Session.Can(Area.Finance, AccessLevel.Change);

        /// <summary>May approve, reject, void, close months and change the settings.</summary>
        protected static bool CanManage => Session.Can(Area.Finance, AccessLevel.Delete);

        /// <summary>Puts rows above and below the part that fills the rest of the page.</summary>
        protected void Arrange(Control fill, Control[] above, params Control[] below)
        {
            fill.Dock = DockStyle.Fill;
            Controls.Add(fill);
            foreach (Control c in below)
            {
                c.Dock = DockStyle.Bottom;
                Controls.Add(c);
            }

            foreach (Control c in above.Reverse())
            {
                c.Dock = DockStyle.Top;
                Controls.Add(c);
            }

            int tab = 0;
            foreach (Control c in above.Concat(new[] { fill }).Concat(below.Reverse())) c.TabIndex = tab++;
        }

        protected static FlowLayoutPanel Row()
        {
            return new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true, Padding = new Padding(0, 0, 0, Theme.Px(6)), Margin = new Padding(0) };
        }

        protected static Label Note()
        {
            return new Label { AutoSize = false, Height = Theme.Px(30), TextAlign = ContentAlignment.MiddleLeft, ForeColor = Theme.TextMuted, AutoEllipsis = true };
        }

        protected static Button AddButton(Control row, string text, Action click, bool main = false)
        {
            var button = new Button { Text = text, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Padding = new Padding(Theme.Px(8), Theme.Px(3), Theme.Px(8), Theme.Px(3)), Margin = new Padding(0, 0, Theme.Px(8), Theme.Px(6)) };
            ScreenStyle.Style(button, main);
            button.Click += (sender, e) => click();
            row.Controls.Add(button);
            return button;
        }

        /// <summary>A control with its name above it.</summary>
        protected static T AddField<T>(Control row, string label, T control, int width) where T : Control
        {
            var box = new Panel { Size = new Size(Theme.Px(width), Theme.Px(52)), Margin = new Padding(0, 0, Theme.Px(10), Theme.Px(4)) };
            box.Controls.Add(new Label { Text = label, Font = Theme.Small, ForeColor = Theme.TextMuted, AutoSize = true, Location = new Point(-2, 0), TabIndex = 0 });
            control.SetBounds(0, Theme.Px(20), Theme.Px(width), control.Height);
            control.Font = Theme.Body;
            control.AccessibleName = label;
            control.TabIndex = 1;
            box.Controls.Add(control);
            row.Controls.Add(box);
            return control;
        }

        protected static ComboBox List() => new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };

        protected static DataGridView NewGrid()
        {
            var grid = new DataGridView
            {
                ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false, MultiSelect = false, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, Font = Theme.Body
            };
            ScreenStyle.Style(grid);
            grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            return grid;
        }

        /// <summary>
        /// Shows a table. Columns are "Name", "Name=Heading" and optionally ":weight". The rest stays hidden.
        /// The chosen line stays chosen.
        /// </summary>
        protected static void Show(DataGridView grid, DataTable table, params string[] columns)
        {
            int? chosen = Chosen(grid);
            grid.DataSource = table;
            foreach (DataGridViewColumn c in grid.Columns) c.Visible = false;
            for (int i = 0; i < columns.Length; i++)
            {
                string[] weight = columns[i].Split(':'), names = weight[0].Split('=');
                DataGridViewColumn c = grid.Columns[names[0]];
                c.Visible = true;
                c.DisplayIndex = i;
                c.HeaderText = names[names.Length - 1];
                c.FillWeight = weight.Length > 1 ? int.Parse(weight[1], CultureInfo.InvariantCulture) : 100;
                c.DefaultCellStyle.FormatProvider = CultureInfo.InvariantCulture;
                Type type = table.Columns[names[0]].DataType;
                if (type == typeof(DateTime)) c.DefaultCellStyle.Format = "yyyy-MM-dd";
                c.MinimumWidth = type == typeof(DateTime) || type == typeof(decimal) ? Theme.Px(94) : 5;
                if (type == typeof(decimal) || type == typeof(int))
                {
                    c.DefaultCellStyle.Alignment = c.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    c.DefaultCellStyle.Format = type == typeof(decimal) ? "#,##0.00" : "0";
                    c.DefaultCellStyle.Padding = c.HeaderCell.Style.Padding = new Padding(0, 0, Theme.Px(10), 0);
                }
            }

            if (!chosen.HasValue || !table.Columns.Contains("ID")) return;
            DataGridViewRow row = grid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => (int)((DataRowView)r.DataBoundItem)["ID"] == chosen);
            if (row != null) grid.CurrentCell = row.Cells.Cast<DataGridViewCell>().First(c => c.Visible);
        }

        protected static DataRow Line(DataGridView grid) => grid.SelectedRows.Count == 0 ? null : (grid.SelectedRows[0].DataBoundItem as DataRowView)?.Row;

        protected static int? Chosen(DataGridView grid)
        {
            DataRow line = Line(grid);
            return line != null && line.Table.Columns.Contains("ID") ? line["ID"] as int? : null;
        }

        /// <summary>The chosen line, or a message when there is none.</summary>
        protected DataRow Need(DataGridView grid, string what)
        {
            DataRow line = Line(grid);
            if (line == null) MessageBox.Show("Choose " + what + " in the list first.", Host.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return line;
        }

        protected bool Sure(string question)
        {
            return MessageBox.Show(question, Host.Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.OK;
        }

        /// <summary>Does something in the database and shows the new state.</summary>
        protected void Do(Action action)
        {
            Account.Try(action);
            Reload();
        }

        /// <summary>Shows a window and reads the page again when something was saved.</summary>
        protected bool Ask(Form form)
        {
            using (form)
            {
                if (form.ShowDialog(Host) != DialogResult.OK) return false;
            }

            Reload();
            return true;
        }
    }

    /// <summary>A period: a month, a financial year, all dates, or two dates to choose.</summary>
    internal sealed class PeriodPicker : FlowLayoutPanel
    {
        private readonly ComboBox list = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = "Period" };
        private readonly DateTimePicker from = Date("From"), to = Date("To");
        private bool loading = true;

        public PeriodPicker(DataTable years)
        {
            AutoSize = true;
            WrapContents = false;
            Margin = new Padding(0);
            Add("Period", list, 150);
            Add("From", from, 116);
            Add("To", to, 116);
            DateTime month = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            list.Items.Add(new Span("This month", month, month.AddMonths(1).AddDays(-1)));
            list.Items.Add(new Span("Last month", month.AddMonths(-1), month.AddDays(-1)));
            foreach (DataRow y in years.Rows) list.Items.Add(new Span("Year " + y["Name"], (DateTime)y["StartDate"], (DateTime)y["EndDate"]));
            list.Items.Add(new Span("All dates", null, null));
            list.Items.Add(new Span("Choose dates", null, null));
            list.SelectedIndexChanged += (sender, e) => Choose();
            from.ValueChanged += (sender, e) => Raise();
            to.ValueChanged += (sender, e) => Raise();
            Span now = list.Items.Cast<Span>().Skip(2).FirstOrDefault(s => s.From <= DateTime.Today && s.To >= DateTime.Today);
            list.SelectedItem = now ?? list.Items[list.Items.Count - 2];
            loading = false;
        }

        public event Action Changed;

        private bool All => list.SelectedIndex == list.Items.Count - 2;
        public DateTime? From => All ? (DateTime?)null : from.Value.Date;
        public DateTime? To => All ? (DateTime?)null : to.Value.Date;
        public string Words => All ? "All dates" : FinanceReport.Show(From) + " to " + FinanceReport.Show(To);

        public void Set(DateTime? first, DateTime? last)
        {
            loading = true;
            if (first.HasValue && last.HasValue)
            {
                list.SelectedIndex = list.Items.Count - 1;
                from.Value = first.Value;
                to.Value = last.Value;
            }
            else
            {
                list.SelectedIndex = list.Items.Count - 2;
            }

            loading = false;
        }

        private static DateTimePicker Date(string name) => new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd", AccessibleName = name };

        private void Add(string label, Control control, int width)
        {
            var box = new Panel { Size = new Size(Theme.Px(width), Theme.Px(52)), Margin = new Padding(0, 0, Theme.Px(10), Theme.Px(4)) };
            box.Controls.Add(new Label { Text = label, Font = Theme.Small, ForeColor = Theme.TextMuted, AutoSize = true, Location = new Point(-2, 0) });
            control.Font = Theme.Body;
            control.SetBounds(0, Theme.Px(20), Theme.Px(width), control.Height);
            box.Controls.Add(control);
            Controls.Add(box);
        }

        private void Choose()
        {
            var span = (Span)list.SelectedItem;
            bool before = loading;
            loading = true;
            if (span.From.HasValue)
            {
                from.Value = span.From.Value;
                to.Value = span.To.Value;
            }

            from.Parent.Visible = to.Parent.Visible = !All;
            from.Enabled = to.Enabled = list.SelectedIndex == list.Items.Count - 1;
            loading = before;
            Raise();
        }

        private void Raise()
        {
            if (!loading) Changed?.Invoke();
        }

        private sealed class Span
        {
            private readonly string name;

            public Span(string name, DateTime? from, DateTime? to)
            {
                this.name = name;
                From = from;
                To = to;
            }

            public DateTime? From { get; }
            public DateTime? To { get; }

            public override string ToString() => name;
        }
    }
}
