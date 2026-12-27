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
    /// <summary>Every preschool learner, with search, parents and guardians, details, printing and deleting.</summary>
    public partial class LearnersForm : ChurchForm
    {
        private readonly LearnerStore store = new LearnerStore(Session.ConnectionString);
        private bool loading = true;
        private Learner shown;

        public LearnersForm()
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
            btnDelete.Visible = btnDeleteAll.Visible = Session.Can(Area.PreschoolRecords, AccessLevel.Delete);
            foreach (RadioButton view in new[] { rbChild, rbFamily })
            {
                view.FlatAppearance.BorderColor = Theme.Border;
                view.FlatAppearance.CheckedBackColor = Theme.Page;
                view.Font = Theme.Strong;
            }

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
                grid.Columns["Age"].FillWeight = 45;
                grid.Columns["Age"].MinimumWidth = Theme.Px(54);
                grid.Columns["Parent's phone"].MinimumWidth = Theme.Px(116);
                grid.Columns["Gender"].FillWeight = 65;
                grid.Columns["Gender"].MinimumWidth = Theme.Px(74);
                DataGridViewRow row = grid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => (int)r.Cells["ID"].Value == selected);
                if (row != null) grid.CurrentCell = row.Cells["Name"];
            }

            loading = false;
            lblCount.Text = grid.Rows.Count == 0 ? "No learners found." : grid.Rows.Count == 1 ? "1 learner" : grid.Rows.Count + " learners";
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
            btnEdit.Enabled = btnPrintOne.Enabled = btnReport.Enabled = btnDelete.Enabled = shown != null;
            if (shown == null) details.Display("", null, new KeyValuePair<string, string>[0]);
            else if (rbFamily.Checked) details.Display(shown.Name, null, Family(shown));
            else details.Display(shown.Name, ScreenStyle.Picture(shown.Photo) ?? ScreenStyle.NoPicture(), Child(shown));
        }

        private static KeyValuePair<string, string> Line(string name, string value)
        {
            return new KeyValuePair<string, string>(name, string.IsNullOrEmpty(value) ? "Not recorded" : value);
        }

        private static IEnumerable<KeyValuePair<string, string>> Child(Learner learner)
        {
            yield return Line("Medical", learner.Medical);
            yield return Line("Gender", learner.Gender);
            yield return Line("Born", learner.BirthDate?.ToString("yyyy-MM-dd"));
            yield return Line("Age", learner.Age?.ToString());
            yield return Line("Nationality", learner.Nationality);
            yield return Line("Birth cert.", learner.BirthCertificate);
            yield return Line("Admitted", learner.Admitted?.ToString("yyyy-MM-dd"));
            yield return Line("Town", learner.Town);
        }

        private static IEnumerable<KeyValuePair<string, string>> Family(Learner learner)
        {
            yield return Line("Mother", Describe(learner.Mother));
            yield return Line("Father", Describe(learner.Father));
            yield return Line("Guardian", Describe(learner.Guardian));
            yield return Line("May collect", Describe(learner.Collector));
        }

        private static string Describe(LearnerContact contact)
        {
            string Labelled(string label, string value) => value == "" ? "" : label + value;
            return string.Join("\n", new[] { contact.Name, Labelled("Mobile ", contact.Mobile), Labelled("Work ", contact.Work), contact.Address }.Where(part => part != ""));
        }

        private void View_Changed(object sender, EventArgs e)
        {
            if (!loading) ShowDetails();
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            if (shown == null) return;
            using (var form = new MarkSheetForm(shown)) form.ShowDialog(this);
        }

        private void btnDeleteAll_Click(object sender, EventArgs e)
        {
            Open(new DeleteAllLearnersForm());
        }

        private void Open(Form form)
        {
            using (form) form.ShowDialog(this);
            Reload();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Open(new LearnerForm());
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (shown != null) Open(new LearnerForm(shown));
        }

        private void grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && btnEdit.Visible) btnEdit.PerformClick();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (shown == null || MessageBox.Show("The record of " + shown.Name + " and the details of the parents and guardians will be deleted for good.\n\nClass lists and the attendance register stay.", Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) != DialogResult.OK) return;
            if (Account.Try(() => store.Delete(shown.Id))) Reload();
        }

        private void btnPrintList_Click(object sender, EventArgs e)
        {
            if (grid.Rows.Count == 0) return;
            RecordPrinter.List(grid, Church.Name + " Preschool Learners");
        }

        private void btnPrintOne_Click(object sender, EventArgs e)
        {
            if (shown != null) RecordPrinter.Preview(this, Church.Name + " Preschool Learner", shown.Name, shown.Photo, Child(shown).Concat(Family(shown)));
        }
    }
}
