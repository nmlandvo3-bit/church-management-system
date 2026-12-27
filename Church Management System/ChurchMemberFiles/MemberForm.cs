using System;
using System.IO;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.ChurchMemberFiles
{
    /// <summary>Adds members, or changes the details of one.</summary>
    public partial class MemberForm : ChurchForm
    {
        private readonly MemberStore store = new MemberStore(Session.ConnectionString);
        private Member member = new Member();

        public MemberForm()
        {
            InitializeComponent();
            ScreenStyle.Apply(this);
            cmbGroup.Items.AddRange(MemberStore.Groups);
            dtpBirth.MaxDate = dtpJoined.MaxDate = DateTime.Today.AddDays(1).AddSeconds(-1);
            Clear();
        }

        public MemberForm(Member member) : this()
        {
            this.member = member;
            Text = "Edit member";
            btnCancel.Text = "Cancel";
            txtName.Text = member.Name;
            txtName.ReadOnly = true;
            txtName.TabStop = false;
            lblNameHint.Visible = true;
            rbMale.Checked = member.Gender.Equals("Male", StringComparison.OrdinalIgnoreCase);
            rbFemale.Checked = member.Gender.Equals("Female", StringComparison.OrdinalIgnoreCase);
            Set(dtpBirth, member.BirthDate);
            Set(dtpJoined, member.Joined);
            txtMobile.Text = member.Mobile;
            txtEmail.Text = member.Email;
            Choose(cmbGroup, member.Group);
            Choose(cmbMarital, member.Marital);
            txtAddress.Text = member.Address;
            picPhoto.Image = ScreenStyle.Picture(member.Photo) ?? ScreenStyle.NoPicture();

            // Only a newly chosen picture is saved again.
            member.Photo = null;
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
            member = new Member();
            foreach (TextBox box in new[] { txtName, txtMobile, txtEmail, txtAddress }) box.Clear();
            rbMale.Checked = rbFemale.Checked = false;
            cmbGroup.SelectedIndex = cmbMarital.SelectedIndex = -1;
            dtpBirth.Value = dtpJoined.Value = DateTime.Today;
            dtpBirth.Checked = false;
            dtpJoined.Checked = true;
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
            member.Photo = photo;
        }

        private void txtMobile_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !UserInput.IsPhoneKey(e.KeyChar);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bool isNew = member.Id == 0;
            member.Name = txtName.Text;
            member.Gender = rbMale.Checked ? "Male" : rbFemale.Checked ? "Female" : "";
            member.BirthDate = dtpBirth.Checked ? dtpBirth.Value.Date : (DateTime?)null;
            member.Joined = dtpJoined.Checked ? dtpJoined.Value.Date : (DateTime?)null;
            member.Mobile = txtMobile.Text;
            member.Email = txtEmail.Text;
            member.Group = cmbGroup.Text;
            member.Marital = cmbMarital.Text;
            member.Address = txtAddress.Text;
            if (!Account.Try(() => { if (isNew) store.Add(member); else store.Update(member); })) return;
            if (!isNew)
            {
                DialogResult = DialogResult.OK;
                return;
            }

            MessageBox.Show(member.Name.Trim() + " is saved. You can add another member or close this window.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            Clear();
        }
    }
}
