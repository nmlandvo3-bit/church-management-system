using System;
using System.Linq;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.Pre_School
{
    /// <summary>The subjects that can be chosen for the timetable.</summary>
    public partial class SubjectsForm : ChurchForm
    {
        private readonly ClassStore store = new ClassStore(Session.ConnectionString);

        public SubjectsForm()
        {
            InitializeComponent();
            ScreenStyle.Apply(this);
            lblHint.ForeColor = Theme.TextMuted;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!Screens.Allowed(GetType())) return;
            lblNew.Visible = txtSubject.Visible = btnSave.Visible = Session.Can(Area.PreschoolClasses, AccessLevel.Change);
            btnDelete.Visible = lblHint.Visible = Session.Can(Area.PreschoolClasses, AccessLevel.Delete);
            Reload();
        }

        private void Reload()
        {
            Account.Try(() =>
            {
                string[] subjects = store.Subjects();
                lstSubjects.Items.Clear();
                lstSubjects.Items.AddRange(subjects);
            });
            btnDelete.Enabled = false;
        }

        private void lstSubjects_Changed(object sender, EventArgs e)
        {
            btnDelete.Enabled = lstSubjects.SelectedItems.Count > 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!Account.Try(() => store.AddSubject(txtSubject.Text))) return;
            txtSubject.Clear();
            txtSubject.Focus();
            Reload();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string[] names = lstSubjects.SelectedItems.Cast<string>().ToArray();
            if (MessageBox.Show("These subjects will be deleted: " + string.Join(", ", names) + ".", Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) != DialogResult.OK) return;
            if (Account.Try(() => store.DeleteSubjects(names))) Reload();
        }
    }
}
