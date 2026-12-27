using System;
using System.Drawing;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.ChurchMemberFiles
{
    /// <summary>Members by group and gender, and the number of ushers.</summary>
    public partial class MemberStatisticsForm : ChurchForm
    {
        public MemberStatisticsForm()
        {
            InitializeComponent();
            ScreenStyle.Apply(this);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!Screens.Allowed(GetType())) return;
            Account.Try(() =>
            {
                var store = new MemberStore(Session.ConnectionString);
                grid.DataSource = store.Statistics();
                lblUshers.Text = "Ushers among the staff: " + store.Ushers();
            });
            if (grid.Columns.Count == 0) return;
            foreach (DataGridViewColumn column in grid.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
                if (column.Index == 0) column.FillWeight = 180;
                else column.DefaultCellStyle.Alignment = column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            grid.Rows[grid.Rows.Count - 1].DefaultCellStyle.Font = Theme.Strong;
            grid.ClearSelection();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (grid.Rows.Count == 0) return;
            new GridPrinter
            {
                Title = Church.Name + " Member Statistics",
                SubTitle = "Date: " + DateTime.Today.ToString("yyyy-MM-dd") + "     " + lblUshers.Text,
                Footer = Church.Name + " Document"
            }.Print(grid);
        }
    }
}
