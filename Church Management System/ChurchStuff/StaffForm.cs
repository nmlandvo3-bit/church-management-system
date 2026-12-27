using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.ChurchStuff
{
    /// <summary>Everyone who works for the church, with search, details, printing and deleting.</summary>
    public partial class StaffForm : ChurchForm
    {
        private readonly StaffStore store = new StaffStore(Session.ConnectionString);
        private bool loading = true;
        private StaffMember shown;

        public StaffForm()
        {
            InitializeComponent();
            ScreenStyle.Apply(this);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!Screens.Allowed(GetType())) return;
            cmbRole.Items.Add("All roles");
            cmbRole.Items.AddRange(StaffStore.Roles);
            cmbRole.Items.Add(StaffStore.OtherRole);
            cmbRole.SelectedIndex = cmbGender.SelectedIndex = 0;
            btnAdd.Visible = btnEdit.Visible = Session.Can(Area.Staff, AccessLevel.Change);
            btnDelete.Visible = Session.Can(Area.Staff, AccessLevel.Delete);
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
            bool read = Account.Try(() => grid.DataSource = store.List(txtSearch.Text, cmbRole.SelectedIndex > 0 ? cmbRole.Text : "", Gender));
            if (read)
            {
                grid.Columns["ID"].Visible = false;
                grid.Columns["Name"].FillWeight = 170;
                grid.Columns["Address"].FillWeight = 170;
                grid.Columns["Role"].MinimumWidth = Theme.Px(134);
                grid.Columns["Mobile"].MinimumWidth = Theme.Px(108);
                grid.Columns["Gender"].FillWeight = 65;
                grid.Columns["Gender"].MinimumWidth = Theme.Px(74);
                DataGridViewRow row = grid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => (int)r.Cells["ID"].Value == selected);
                if (row != null) grid.CurrentCell = row.Cells["Name"];
            }

            loading = false;
            lblCount.Text = grid.Rows.Count == 0 ? "No staff found." : grid.Rows.Count == 1 ? "1 staff person" : grid.Rows.Count + " staff members";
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
            else details.Display(shown.Name, ScreenStyle.Picture(shown.Photo) ?? ScreenStyle.NoPicture(), Details(shown));
        }

        private static IEnumerable<KeyValuePair<string, string>> Details(StaffMember person)
        {
            KeyValuePair<string, string> Line(string name, string value) => new KeyValuePair<string, string>(name, string.IsNullOrEmpty(value) ? "Not recorded" : value);
            yield return Line("Role", person.Role);
            yield return Line("Gender", person.Gender);
            yield return Line("Born", person.BirthDate?.ToString("yyyy-MM-dd"));
            yield return Line("Age", person.Age?.ToString());
            yield return Line("Mobile", person.Mobile);
            yield return Line("Email", person.Email);
            yield return Line("Address", person.Address);
        }

        private void Open(Form form)
        {
            using (form) form.ShowDialog(this);
            Reload();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Open(new StaffMemberForm());
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (shown != null) Open(new StaffMemberForm(shown));
        }

        private void grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && btnEdit.Visible) btnEdit.PerformClick();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (shown == null || MessageBox.Show("The staff record of " + shown.Name + " will be deleted for good. A membership record stays.", Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) != DialogResult.OK) return;
            if (Account.Try(() => store.Delete(shown.Id))) Reload();
        }

        private void btnPrintList_Click(object sender, EventArgs e)
        {
            if (grid.Rows.Count == 0) return;
            string which = cmbRole.SelectedIndex > 0 ? ": " + cmbRole.Text : "";
            RecordPrinter.List(grid, Church.Name + " Staff" + which);
        }

        private void btnPrintOne_Click(object sender, EventArgs e)
        {
            if (shown != null) RecordPrinter.Preview(this, Church.Name + " Staff Record", shown.Name, shown.Photo, Details(shown));
        }
    }
}
