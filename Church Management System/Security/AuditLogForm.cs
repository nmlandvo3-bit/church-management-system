using System;
using System.Data;
using System.Windows.Forms;
using Church_Management_System.Look;
using ChurchManagementSystem.Core;

namespace Church_Management_System.Security
{
    public partial class AuditLogForm : ChurchForm
    {
        public AuditLogForm()
        {
            InitializeComponent();
            ScreenStyle.Apply(this);
            dtFrom.Value = DateTime.Today.AddDays(-7);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (Screens.Allowed(GetType())) btnOk_Click(this, e);
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            DataTable found = null;
            if (!Account.Try(() => found = AuditStore.Find(Session.ConnectionString, dtFrom.Value, dtTo.Value, txtFind.Text))) return;
            grid.DataSource = found;
            grid.Columns["When"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss";
            grid.Columns["Before"].Visible = grid.Columns["After"].Visible = false;
            lblCount.Text = found.Rows.Count + (found.Rows.Count == AuditStore.MostRows ? " newest entries shown. Choose fewer days to see older ones." : " entries");
        }

        private void grid_SelectionChanged(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null || !(grid.CurrentRow.DataBoundItem is DataRowView row)) return;
            txtDetails.Text = "Before: " + row["Before"] + Environment.NewLine + Environment.NewLine + "After: " + row["After"];
        }
    }
}
