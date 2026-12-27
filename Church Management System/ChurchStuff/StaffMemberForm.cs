using System;
using System.IO;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.ChurchStuff
{
    /// <summary>Adds staff, or changes the details of one person.</summary>
    public partial class StaffMemberForm : ChurchForm
    {
        private readonly StaffStore store = new StaffStore(Session.ConnectionString);
        private StaffMember person = new StaffMember();

        public StaffMemberForm()
        {
            InitializeComponent();
            ScreenStyle.Apply(this);
            cmbRole.Items.AddRange(StaffStore.Roles);
            dtpBirth.MaxDate = DateTime.Today.AddDays(1).AddSeconds(-1);
            Clear();
            if (!Session.Can(Area.Members, AccessLevel.View)) btnMember.Visible = false;
            else Account.Try(() => txtName.AutoCompleteCustomSource.AddRange(store.MemberNames()));
        }

        public StaffMemberForm(StaffMember person) : this()
        {
            this.person = person;
            Text = "Edit staff member";
            btnCancel.Text = "Cancel";
            txtName.Text = person.Name;
            txtName.ReadOnly = true;
            txtName.TabStop = false;
            lblNameHint.Visible = true;
            btnMember.Visible = false;
            Show(person);

            // Only a newly chosen picture is saved again.
            person.Photo = null;
        }

        private void Show(StaffMember details)
        {
            rbMale.Checked = details.Gender.Equals("Male", StringComparison.OrdinalIgnoreCase);
            rbFemale.Checked = details.Gender.Equals("Female", StringComparison.OrdinalIgnoreCase);
            Set(dtpBirth, details.BirthDate);
            txtMobile.Text = details.Mobile;
            txtEmail.Text = details.Email;
            if (details.Role != "") Choose(cmbRole, details.Role);
            txtAddress.Text = details.Address;
            picPhoto.Image = ScreenStyle.Picture(details.Photo) ?? ScreenStyle.NoPicture();
        }

        private void btnMember_Click(object sender, EventArgs e)
        {
            Account.Try(() =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text)) throw new UserMessageException("Please type the name of the church member first.");
                StaffMember found = store.FromMember(txtName.Text);
                if (found == null) throw new UserMessageException("There is no church member named " + txtName.Text.Trim() + ". You can fill in the details yourself.");
                txtName.Text = found.Name;
                person.Photo = found.Photo;
                Show(found);
                cmbRole.Focus();
            });
        }

        private static void Set(DateTimePicker picker, DateTime? date)
        {
            if (date.HasValue && date >= picker.MinDate && date <= picker.MaxDate) picker.Value = date.Value;
            picker.Checked = date.HasValue;
        }

        /// <summary>Old records can hold a word that is no longer offered. It stays until another one is chosen.</summary>
        private static void Choose(ComboBox box, string value)
        {
            box.SelectedIndex = box.FindStringExact(value);
            if (box.SelectedIndex < 0 && value != "") box.SelectedIndex = box.Items.Add(value);
        }

        private void Clear()
        {
            person = new StaffMember();
            foreach (TextBox box in new[] { txtName, txtMobile, txtEmail, txtAddress }) box.Clear();
            rbMale.Checked = rbFemale.Checked = false;
            cmbRole.SelectedIndex = -1;
            dtpBirth.Value = DateTime.Today;
            dtpBirth.Checked = false;
            picPhoto.Image = ScreenStyle.NoPicture();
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
            person.Photo = photo;
        }

        private void txtMobile_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !UserInput.IsPhoneKey(e.KeyChar);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bool isNew = person.Id == 0;
            person.Name = txtName.Text;
            person.Gender = rbMale.Checked ? "Male" : rbFemale.Checked ? "Female" : "";
            person.BirthDate = dtpBirth.Checked ? dtpBirth.Value.Date : (DateTime?)null;
            person.Mobile = txtMobile.Text;
            person.Email = txtEmail.Text;
            person.Role = cmbRole.Text;
            person.Address = txtAddress.Text;
            if (!Account.Try(() => { if (isNew) store.Add(person); else store.Update(person); })) return;
            if (!isNew)
            {
                DialogResult = DialogResult.OK;
                return;
            }

            MessageBox.Show(person.Name.Trim() + " is saved. You can add someone else or close this window.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            Clear();
        }
    }
}
