using System;
using System.IO;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.Pre_School
{
    /// <summary>Admits learners with their parents and guardians, or changes the details of one.</summary>
    public partial class LearnerForm : ChurchForm
    {
        private readonly LearnerStore store = new LearnerStore(Session.ConnectionString);
        private Learner learner = new Learner();

        public LearnerForm()
        {
            InitializeComponent();
            ScreenStyle.Apply(this);
            foreach (Label heading in new[] { lblMother, lblFather, lblGuardian, lblCollector }) heading.Font = Theme.Strong;
            dtpBirth.MaxDate = dtpAdmitted.MaxDate = DateTime.Today.AddDays(1).AddSeconds(-1);
            Clear();
        }

        public LearnerForm(Learner learner) : this()
        {
            this.learner = learner;
            Text = "Edit learner";
            btnCancel.Text = "Cancel";
            txtName.Text = learner.Name;
            txtName.ReadOnly = true;
            txtName.TabStop = false;
            lblNameHint.Visible = true;
            rbMale.Checked = learner.Gender.Equals("Male", StringComparison.OrdinalIgnoreCase);
            rbFemale.Checked = learner.Gender.Equals("Female", StringComparison.OrdinalIgnoreCase);
            Set(dtpBirth, learner.BirthDate);
            Set(dtpAdmitted, learner.Admitted);
            txtNationality.Text = learner.Nationality;
            txtCertificate.Text = learner.BirthCertificate;
            txtTown.Text = learner.Town;
            txtMedical.Text = learner.Medical;
            Show(learner.Mother, txtMotherName, txtMotherMobile, txtMotherWork, txtMotherAddress);
            Show(learner.Father, txtFatherName, txtFatherMobile, txtFatherWork, txtFatherAddress);
            Show(learner.Guardian, txtGuardianName, txtGuardianMobile, txtGuardianWork, txtGuardianAddress);
            txtCollectorName.Text = learner.Collector.Name;
            txtCollectorMobile.Text = learner.Collector.Mobile;
            picPhoto.Image = ScreenStyle.Picture(learner.Photo) ?? ScreenStyle.NoPicture();

            // Only a newly chosen picture is saved again.
            learner.Photo = null;
        }

        private static void Set(DateTimePicker picker, DateTime? date)
        {
            if (date.HasValue && date >= picker.MinDate && date <= picker.MaxDate) picker.Value = date.Value;
            picker.Checked = date.HasValue;
        }

        private static void Show(LearnerContact contact, TextBox name, TextBox mobile, TextBox work, TextBox address)
        {
            name.Text = contact.Name;
            mobile.Text = contact.Mobile;
            work.Text = contact.Work;
            address.Text = contact.Address;
        }

        private static LearnerContact Read(TextBox name, TextBox mobile, TextBox work, TextBox address)
        {
            return new LearnerContact { Name = name.Text.Trim(), Mobile = mobile.Text.Trim(), Work = work.Text.Trim(), Address = address.Text.Trim() };
        }

        private void Clear()
        {
            learner = new Learner();
            foreach (TabPage page in tabs.TabPages)
                foreach (Control control in page.Controls)
                    if (control is TextBox box) box.Clear();
            rbMale.Checked = rbFemale.Checked = false;
            dtpBirth.Value = dtpAdmitted.Value = DateTime.Today;
            dtpBirth.Checked = false;
            dtpAdmitted.Checked = true;
            picPhoto.Image = ScreenStyle.NoPicture();
            tabs.SelectedTab = pageChild;
            ActiveControl = txtName;
        }

        private void btnPhoto_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog { Title = "Choose a photo", Filter = "Pictures (*.jpg;*.jpeg;*.png;*.gif;*.bmp)|*.jpg;*.jpeg;*.png;*.gif;*.bmp" })
            {
                if (dialog.ShowDialog(this) == DialogResult.OK) Account.Try(() => UsePhoto(dialog.FileName));
            }
        }

        private void UsePhoto(string file)
        {
            if (new FileInfo(file).Length > MemberStore.LargestPhoto) throw new UserMessageException("This picture is larger than 10 MB. Please choose a smaller one.");
            byte[] photo = File.ReadAllBytes(file);
            picPhoto.Image = ScreenStyle.Picture(photo) ?? throw new UserMessageException("This file is not a picture that can be shown.");
            learner.Photo = photo;
        }

        private void Phone_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !UserInput.IsPhoneKey(e.KeyChar);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bool isNew = learner.Id == 0;
            learner.Name = txtName.Text;
            learner.Gender = rbMale.Checked ? "Male" : rbFemale.Checked ? "Female" : "";
            learner.BirthDate = dtpBirth.Checked ? dtpBirth.Value.Date : (DateTime?)null;
            learner.Admitted = dtpAdmitted.Checked ? dtpAdmitted.Value.Date : (DateTime?)null;
            learner.Nationality = txtNationality.Text;
            learner.BirthCertificate = txtCertificate.Text;
            learner.Town = txtTown.Text;
            learner.Medical = txtMedical.Text;
            learner.Mother = Read(txtMotherName, txtMotherMobile, txtMotherWork, txtMotherAddress);
            learner.Father = Read(txtFatherName, txtFatherMobile, txtFatherWork, txtFatherAddress);
            learner.Guardian = Read(txtGuardianName, txtGuardianMobile, txtGuardianWork, txtGuardianAddress);
            learner.Collector = new LearnerContact { Name = txtCollectorName.Text.Trim(), Mobile = txtCollectorMobile.Text.Trim() };
            if (!Account.Try(() => { if (isNew) store.Add(learner); else store.Update(learner); })) return;
            if (!isNew)
            {
                DialogResult = DialogResult.OK;
                return;
            }

            MessageBox.Show(learner.Name.Trim() + " is admitted. You can admit another child or close this window.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            Clear();
        }
    }
}
