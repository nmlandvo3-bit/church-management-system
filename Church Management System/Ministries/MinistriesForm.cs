using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.Ministries
{
    /// <summary>Church services, absences, baptisms, converts, deaths and teachers, one tab each.</summary>
    public partial class MinistriesForm : ChurchForm
    {
        // In the order of the tabs.
        private static readonly string[] AddTexts = { "Add service", "Add absence", "Add baptism", "Add convert", "Add death", "Add teacher", "" };

        private readonly MinistryStore store = new MinistryStore(Session.ConnectionString);
        private bool loading = true;

        public MinistriesForm() : this(MinistryView.Services)
        {
        }

        public MinistriesForm(MinistryView view)
        {
            InitializeComponent();
            ScreenStyle.Apply(this);
            cmbClass.Items.AddRange(MinistryStore.Classes);
            cmbClass.SelectedIndex = 0;
            dtpMonth.Value = DateTime.Today;
            dtpMonth.Checked = false;
            tabs.SelectedIndex = (int)view;
        }

        private MinistryView View => (MinistryView)tabs.SelectedIndex;
        private DateTime? Month => dtpMonth.Checked ? dtpMonth.Value : (DateTime?)null;
        private string Class => cmbClass.SelectedIndex > 0 ? cmbClass.Text : "";

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!Screens.Allowed(GetType())) return;
            loading = false;
            Reload();
            ActiveControl = txtSearch;
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            if (!loading) Reload();
        }

        private void Reload()
        {
            bool summary = View == MinistryView.Summary, teachers = View == MinistryView.Teachers;
            lblSearch.Visible = txtSearch.Visible = !summary;
            lblMonth.Visible = dtpMonth.Visible = !teachers;
            lblClass.Visible = cmbClass.Visible = teachers;
            btnAdd.Text = AddTexts[(int)View];
            btnAdd.Visible = !summary && Session.Can(Area.Ministries, AccessLevel.Change) &&
                (View != MinistryView.Deaths || (Session.Can(Area.Members, AccessLevel.Delete) && Session.Can(Area.Staff, AccessLevel.Delete)));
            btnDelete.Visible = btnDeleteAll.Visible = !summary && Session.Can(Area.Ministries, AccessLevel.Delete);
            grid.DataSource = null;
            if (!Account.Try(() => grid.DataSource = summary ? store.Summary(Month ?? DateTime.Today) : store.List(View, txtSearch.Text, Month, Class))) return;
            if (summary)
            {
                grid.Columns["Month"].HeaderText = (Month ?? DateTime.Today).ToString("MMMM yyyy");
                grid.Columns["All"].HeaderText = "All records";
                lblCount.Text = "Baptisms, converts and deaths count each name once.";
            }
            else
            {
                grid.Columns[MinistryStore.Key].Visible = false;
                foreach (DataGridViewColumn column in grid.Columns)
                {
                    if (column.Name == "Name" || column.Name == "Address" || column.Name == "Service") column.FillWeight = 150;
                    if (column.Name == "Age" || column.Name == "Start" || column.Name == "End") column.FillWeight = 50;
                }

                lblCount.Text = grid.Rows.Count == 0 ? "No records found." : grid.Rows.Count == 1 ? "1 record" : grid.Rows.Count + " records";
            }

            btnPrint.Enabled = btnDelete.Enabled = grid.Rows.Count > 0;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new MinistryRecordForm(View)) form.ShowDialog(this);
            Reload();
        }

        private bool Sure(string question)
        {
            return MessageBox.Show(question, Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.OK;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0) return;
            DataRow row = ((DataRowView)grid.SelectedRows[0].DataBoundItem).Row;
            string date = row.Table.Columns.Contains("Date") ? " (" + row["Date"] + ")" : "";
            if (!Sure("This record will be deleted for good:\n\n" + row[1] + date)) return;
            if (Account.Try(() => store.Delete(View, row[MinistryStore.Key]))) Reload();
        }

        private void btnDeleteAll_Click(object sender, EventArgs e)
        {
            string kind = tabs.SelectedTab.Text.ToLowerInvariant();
            if (!Sure("ALL records under \"" + kind + "\" will be deleted for good, not only the ones shown now. Make a backup first if you may need them.")) return;
            Account.Try(() =>
            {
                int count = store.DeleteAll(View);
                MessageBox.Show(count + " records were deleted.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
            Reload();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            string which = View == MinistryView.Teachers ? Class : View == MinistryView.Summary || !Month.HasValue ? "" : Month.Value.ToString("MMMM yyyy");
            new GridPrinter
            {
                Title = Church.Name + " " + tabs.SelectedTab.Text + (which == "" ? "" : ": " + which),
                SubTitle = "Date: " + DateTime.Today.ToString("yyyy-MM-dd"),
                Footer = Church.Name + " Document"
            }.Print(grid);
        }
    }
}
