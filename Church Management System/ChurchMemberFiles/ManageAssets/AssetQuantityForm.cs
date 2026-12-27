using System;
using System.Windows.Forms;
using Church_Management_System.Security;

namespace Church_Management_System.ChurchMemberFiles.ManageAssets
{
    /// <summary>Asks for a quantity, a date and, if needed, serial numbers. Used to add stock, return items and record damage.</summary>
    public partial class AssetQuantityForm : ChurchForm
    {
        private readonly Action<int, DateTime, string> save;

        public AssetQuantityForm()
        {
            InitializeComponent();
            dtpDate.MaxDate = DateTime.Today.AddDays(1).AddSeconds(-1);
        }

        /// <param name="serialsLabel">Null hides the serial numbers.</param>
        public AssetQuantityForm(string title, string dateLabel, string serialsLabel, bool serialsRequired, Action<int, DateTime, string> save) : this()
        {
            this.save = save;
            lblTitle.Text = title;
            lblDate.Text = dateLabel;
            lblSerials.Text = serialsLabel + (serialsRequired ? " *" : "");
            lblSerials.Visible = txtSerials.Visible = serialsLabel != null;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (Account.Try(() => save((int)numQuantity.Value, dtpDate.Value, txtSerials.Text))) DialogResult = DialogResult.OK;
        }
    }
}
