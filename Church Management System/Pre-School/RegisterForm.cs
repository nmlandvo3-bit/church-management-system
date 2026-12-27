using System;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.Pre_School
{
    /// <summary>The attendance register of one class, one week at a time.</summary>
    public partial class RegisterForm : ChurchForm
    {
        private static readonly string[] DayNames = { "Mon", "Tue", "Wed", "Thu", "Fri" };
        private readonly ClassStore store = new ClassStore(Session.ConnectionString);
        private readonly string first;
        private RegisterLine[] lines = new RegisterLine[0];
        private string shownClass;
        private DateTime week;
        private bool loading = true, changed, canChange;

        public RegisterForm() : this("A")
        {
        }

        public RegisterForm(string className)
        {
            InitializeComponent();
            ScreenStyle.Apply(this);
            first = className;
            lblHint.ForeColor = Theme.TextMuted;
            lblRange.Font = Theme.Strong;
            btnBack.AccessibleName = "Week before";
            btnNext.AccessibleName = "Next week";
            grid.SelectionMode = DataGridViewSelectionMode.CellSelect;
            grid.ColumnHeadersHeight = Theme.Px(54);
            grid.Columns.Add("Name", "Name");
            foreach (string day in DayNames) grid.Columns.Add(day, day);
            grid.Columns.Add("Present", "Present this week");
            grid.Columns.Add("Absent", "Absent this week");
            grid.Columns.Add("AllPresent", "Present, all weeks");
            grid.Columns.Add("AllAbsent", "Absent, all weeks");
            foreach (DataGridViewColumn column in grid.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
                if (column.Index > 0) column.DefaultCellStyle.Alignment = column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                column.FillWeight = column.Index == 0 ? 170 : column.Index <= 5 ? 48 : 65;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!Screens.Allowed(GetType())) return;
            canChange = Session.Can(Area.PreschoolClasses, AccessLevel.Change);
            btnSave.Visible = btnPresent.Visible = lblHint.Visible = canChange;
            btnDeleteWeek.Visible = btnDeleteAll.Visible = Session.Can(Area.PreschoolClasses, AccessLevel.Delete);
            dtpWeek.MaxDate = DateTime.Today.AddDays(1).AddSeconds(-1);
            dtpWeek.Value = DateTime.Today;
            cmbClass.Text = first;
            loading = false;
            Reload();
        }

        private static DateTime ThisWeek => ClassStore.MondayOf(DateTime.Today);

        private void cmbClass_Changed(object sender, EventArgs e)
        {
            Switch();
        }

        private void dtpWeek_Changed(object sender, EventArgs e)
        {
            Switch();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            dtpWeek.Value = week.AddDays(-7);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (week < ThisWeek) dtpWeek.Value = week.AddDays(7);
        }

        private void Switch()
        {
            if (loading || (cmbClass.Text == shownClass && ClassStore.MondayOf(dtpWeek.Value) == week)) return;
            if (MayLeave())
            {
                Reload();
                return;
            }

            loading = true;
            cmbClass.Text = shownClass;
            dtpWeek.Value = week;
            loading = false;
        }

        /// <summary>Offers to save changes. False when the person wants to stay, or saving failed.</summary>
        private bool MayLeave()
        {
            if (!changed) return true;
            DialogResult answer = MessageBox.Show("Save the changes to class " + shownClass + ", week of " + week.ToString("yyyy-MM-dd") + "?", Text, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            return answer == DialogResult.No || (answer == DialogResult.Yes && Save());
        }

        private void Reload()
        {
            shownClass = cmbClass.Text;
            week = ClassStore.MondayOf(dtpWeek.Value);
            // Whichever day was chosen, the box shows the Monday, so that it matches the days below.
            loading = true;
            dtpWeek.Value = week;
            loading = false;
            lines = new RegisterLine[0];
            Account.Try(() => lines = store.Week(shownClass, week));
            grid.Rows.Clear();
            for (int day = 0; day < 5; day++)
            {
                grid.Columns[day + 1].HeaderText = DayNames[day] + " " + week.AddDays(day).Day;
                grid.Columns[day + 1].DefaultCellStyle.BackColor = week.AddDays(day) > DateTime.Today ? Theme.Page : Theme.Surface;
            }

            foreach (RegisterLine line in lines) grid.Rows.Add(line.Name);
            for (int row = 0; row < lines.Length; row++) Show(row);
            changed = false;
            btnNext.Enabled = week < ThisWeek;
            btnSave.Enabled = btnPresent.Enabled = btnPrint.Enabled = lines.Length > 0;
            lblRange.Text = lines.Length == 0 ? "No learners in class " + shownClass + "." : week.ToString("d MMM") + " to " + week.AddDays(4).ToString("d MMM yyyy");
        }

        private void Show(int row)
        {
            RegisterLine line = lines[row];
            DataGridViewCellCollection cells = grid.Rows[row].Cells;
            for (int day = 0; day < 5; day++)
            {
                DataGridViewCell cell = cells[day + 1];
                cell.Value = line.Days[day];
                cell.Style.Font = Theme.Strong;
                cell.Style.ForeColor = cell.Style.SelectionForeColor = line.Days[day] == "A" ? Theme.Danger : Theme.Accent;
            }

            cells["Present"].Value = line.Present;
            cells["Absent"].Value = line.Absent;
            cells["AllPresent"].Value = line.Present + line.OtherPresent;
            cells["AllAbsent"].Value = line.Absent + line.OtherAbsent;
        }

        private void Mark(int row, int column, Func<string, string> next)
        {
            if (!canChange || row < 0 || column < 1 || column > 5 || week.AddDays(column - 1) > DateTime.Today) return;
            string mark = next(lines[row].Days[column - 1]);
            if (mark == lines[row].Days[column - 1]) return;
            lines[row].Days[column - 1] = mark;
            changed = true;
            Show(row);
        }

        private void grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Mark(e.RowIndex, e.ColumnIndex, now => now == "" ? "P" : now == "P" ? "A" : "");
        }

        private void grid_KeyDown(object sender, KeyEventArgs e)
        {
            string mark = e.KeyCode == Keys.P ? "P" : e.KeyCode == Keys.A ? "A" : e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back ? "" : null;
            if (mark == null || e.Control || grid.CurrentCell == null) return;
            Mark(grid.CurrentCell.RowIndex, grid.CurrentCell.ColumnIndex, now => mark);
            e.Handled = true;
        }

        private void btnPresent_Click(object sender, EventArgs e)
        {
            for (int row = 0; row < lines.Length; row++)
                for (int column = 1; column <= 5; column++) Mark(row, column, now => now == "" ? "P" : now);
        }

        private bool Save()
        {
            if (!Account.Try(() => store.SaveWeek(shownClass, week, lines))) return false;
            changed = false;
            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!Save()) return;
            Reload();
            MessageBox.Show("The register of class " + shownClass + " is saved.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (lines.Length > 0) RecordPrinter.List(grid, Church.Name + " Preschool, class " + shownClass + ", register " + lblRange.Text);
        }

        private void btnDeleteWeek_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("The register of class " + shownClass + " for " + lblRange.Text + " will be deleted for good.", Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) != DialogResult.OK) return;
            if (Account.Try(() => store.DeleteWeek(shownClass, week))) Reload();
        }

        private void btnDeleteAll_Click(object sender, EventArgs e)
        {
            using (var form = new DeleteClassRecordsForm("The WHOLE register of class " + shownClass + " will be deleted.", () => store.DeleteRegister(shownClass) + " register records of class " + shownClass + " were deleted."))
                if (form.ShowDialog(this) == DialogResult.OK) Reload();
        }

        private void RegisterForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!MayLeave()) e.Cancel = true;
        }
    }
}
