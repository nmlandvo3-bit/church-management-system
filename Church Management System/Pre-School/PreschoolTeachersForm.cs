using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.Pre_School
{
    /// <summary>Every preschool teacher, with search, details, printing and deleting.</summary>
    public partial class PreschoolTeachersForm : ChurchForm
    {
        private readonly PreschoolTeacherStore store = new PreschoolTeacherStore(Session.ConnectionString);
        private bool loading = true;
        private PreschoolTeacher shown;

        public PreschoolTeachersForm()
        {
            InitializeComponent();
            ScreenStyle.Apply(this);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!Screens.Allowed(GetType())) return;
            cmbGender.SelectedIndex = 0;
            btnAdd.Visible = btnEdit.Visible = Session.Can(Area.PreschoolRecords, AccessLevel.Change);
            btnDelete.Visible = Session.Can(Area.PreschoolRecords, AccessLevel.Delete);
            loading = false;
            Reload();
            ActiveControl = txtSearch;
        }

        private string Gender => cmbGender.SelectedIndex > 0 ? cmbGender.Text : "";

        private void Filter_Changed(object sender, EventArgs e)
        {
            if (!loading) Reload();
        }

        private void Reload()
        {
            int? selected = SelectedId();
            loading = true;
            bool read = Account.Try(() => grid.DataSource = store.List(txtSearch.Text, Gender));
            if (read)
            {
                grid.Columns["ID"].Visible = false;
                grid.Columns["Name"].FillWeight = 170;
                grid.Columns["Address"].FillWeight = 170;
                grid.Columns["Subjects"].FillWeight = 150;
                grid.Columns["Mobile"].MinimumWidth = Theme.Px(108);
                grid.Columns["Gender"].FillWeight = 65;
                grid.Columns["Gender"].MinimumWidth = Theme.Px(74);
                DataGridViewRow row = grid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => (int)r.Cells["ID"].Value == selected);
                if (row != null) grid.CurrentCell = row.Cells["Name"];
            }

            loading = false;
            lblCount.Text = grid.Rows.Count == 0 ? "No teachers found." : grid.Rows.Count == 1 ? "1 teacher" : grid.Rows.Count + " teachers";
            ShowDetails();
        }

        private int? SelectedId()
        {
            // The highlighted row, not CurrentRow: that one can still be the previous person while the selection changes.
            return grid.SelectedRows.Count == 0 ? (int?)null : (int)grid.SelectedRows[0].Cells["ID"].Value;
        }

        private void grid_SelectionChanged(object sender, EventArgs e)
        {
            if (!loading) ShowDetails();
        }

        private void ShowDetails()
        {
            int? id = SelectedId();
            shown = null;
            if (id.HasValue) Account.Try(() => shown = store.Get(id.Value));
            btnEdit.Enabled = btnPrintOne.Enabled = btnDelete.Enabled = shown != null;
            if (shown == null) details.Display("", null, new KeyValuePair<string, string>[0]);
            else details.Display(shown.Name, null, Details(shown));
        }

        private static IEnumerable<KeyValuePair<string, string>> Details(PreschoolTeacher person)
        {
            KeyValuePair<string, string> Line(string name, string value) => new KeyValuePair<string, string>(name, string.IsNullOrEmpty(value) ? "Not recorded" : value);
            yield return Line("Subjects", person.Subjects);
            yield return Line("Gender", person.Gender);
            yield return Line("Born", person.BirthDate?.ToString("yyyy-MM-dd"));
            yield return Line("Age", person.Age?.ToString());
            yield return Line("Mobile", person.Mobile);
            yield return Line("Email", person.Email);
            yield return Line("Address", person.Address);
            yield return Line("National ID", person.NationalId);
        }

        private void Open(Form form)
        {
            using (form) form.ShowDialog(this);
            Reload();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Open(new PreschoolTeacherForm());
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (shown != null) Open(new PreschoolTeacherForm(shown));
        }

        private void grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && btnEdit.Visible) btnEdit.PerformClick();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (shown == null || MessageBox.Show("The record of " + shown.Name + " will be deleted for good. The classes and timetables keep the name until you change them.", Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) != DialogResult.OK) return;
            if (Account.Try(() => store.Delete(shown.Id))) Reload();
        }

        private void btnPrintList_Click(object sender, EventArgs e)
        {
            if (grid.Rows.Count == 0) return;
            RecordPrinter.List(grid, Church.Name + " Preschool Teachers");
        }

        private void btnPrintOne_Click(object sender, EventArgs e)
        {
            if (shown != null) RecordPrinter.Preview(this, Church.Name + " Preschool Teacher", shown.Name, null, Details(shown));
        }
    }
}
