using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.ChurchMemberFiles
{
    /// <summary>Every member, with search, details, printing and deleting.</summary>
    public partial class MembersForm : ChurchForm
    {
        private readonly MemberStore store = new MemberStore(Session.ConnectionString);
        private bool loading = true;
        private Member shown;

        public MembersForm()
        {
            InitializeComponent();
            ScreenStyle.Apply(this);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!Screens.Allowed(GetType())) return;
            cmbGroup.Items.AddRange(MemberFilter.All().ToArray());
            cmbGroup.SelectedIndex = cmbGender.SelectedIndex = 0;
            btnAdd.Visible = btnEdit.Visible = Session.Can(Area.Members, AccessLevel.Change);
            btnDelete.Visible = btnDeleteAll.Visible = Session.Can(Area.Members, AccessLevel.Delete);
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
            bool read = Account.Try(() => grid.DataSource = store.List(txtSearch.Text, (MemberFilter)cmbGroup.SelectedItem, Gender));
            if (read)
            {
                grid.Columns["ID"].Visible = false;
                grid.Columns["Name"].FillWeight = 170;
                grid.Columns["Address"].FillWeight = 170;
                grid.Columns["Age"].FillWeight = 50;
                grid.Columns["Age"].MinimumWidth = Theme.Px(54);
                grid.Columns["Gender"].FillWeight = 65;
                grid.Columns["Gender"].MinimumWidth = Theme.Px(74);
                DataGridViewRow row = grid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => (int)r.Cells["ID"].Value == selected);
                if (row != null) grid.CurrentCell = row.Cells["Name"];
            }

            loading = false;
            lblCount.Text = grid.Rows.Count == 0 ? "No members found." : grid.Rows.Count == 1 ? "1 member" : grid.Rows.Count + " members";
            ShowDetails();
        }

        private int? SelectedId()
        {
            // The highlighted row, not CurrentRow: that one can still be the previous member while the selection changes.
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

        private static IEnumerable<KeyValuePair<string, string>> Details(Member member)
        {
            KeyValuePair<string, string> Line(string name, string value) => new KeyValuePair<string, string>(name, string.IsNullOrEmpty(value) ? "Not recorded" : value);
            yield return Line("Group", member.Group);
            yield return Line("Gender", member.Gender);
            yield return Line("Born", member.BirthDate?.ToString("yyyy-MM-dd"));
            yield return Line("Age", member.Age?.ToString());
            yield return Line("Joined", member.Joined?.ToString("yyyy-MM-dd"));
            yield return Line("Marital status", member.Marital);
            yield return Line("Mobile", member.Mobile);
            yield return Line("Email", member.Email);
            yield return Line("Address", member.Address);
        }

        private void Open(Form form)
        {
            using (form) form.ShowDialog(this);
            Reload();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Open(new MemberForm());
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (shown != null) Open(new MemberForm(shown));
        }

        private void grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && btnEdit.Visible) btnEdit.PerformClick();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (shown == null || MessageBox.Show("The record of " + shown.Name + " will be deleted for good.", Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) != DialogResult.OK) return;
            if (Account.Try(() => store.Delete(shown.Id))) Reload();
        }

        private void btnDeleteAll_Click(object sender, EventArgs e)
        {
            Open(new DeleteAllMembersForm());
        }

        private void btnPrintList_Click(object sender, EventArgs e)
        {
            if (grid.Rows.Count == 0) return;
            string which = cmbGroup.SelectedIndex > 0 ? ": " + cmbGroup.Text : "";
            RecordPrinter.List(grid, Church.Name + " Members" + which);
        }

        private void btnPrintOne_Click(object sender, EventArgs e)
        {
            if (shown != null) RecordPrinter.Preview(this, Church.Name + " Member Record", shown.Name, shown.Photo, Details(shown));
        }
    }
}
