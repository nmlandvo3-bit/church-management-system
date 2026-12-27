using System;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.Pre_School
{
    /// <summary>Adds preschool teachers, or changes the details of one.</summary>
    public partial class PreschoolTeacherForm : ChurchForm
    {
        private readonly PreschoolTeacherStore store = new PreschoolTeacherStore(Session.ConnectionString);
        private PreschoolTeacher teacher = new PreschoolTeacher();

        public PreschoolTeacherForm()
        {
            InitializeComponent();
            ScreenStyle.Apply(this);
            dtpBirth.MaxDate = DateTime.Today.AddDays(1).AddSeconds(-1);
            Clear();
        }

        public PreschoolTeacherForm(PreschoolTeacher teacher) : this()
        {
            this.teacher = teacher;
            Text = "Edit preschool teacher";
            btnCancel.Text = "Cancel";
            txtName.MaxLength = 250;
            txtName.Text = teacher.Name;
            txtName.ReadOnly = true;
            txtName.TabStop = false;
            lblNameHint.Visible = true;
            rbMale.Checked = teacher.Gender.Equals("Male", StringComparison.OrdinalIgnoreCase);
            rbFemale.Checked = teacher.Gender.Equals("Female", StringComparison.OrdinalIgnoreCase);
            if (teacher.BirthDate >= dtpBirth.MinDate && teacher.BirthDate <= dtpBirth.MaxDate) dtpBirth.Value = teacher.BirthDate.Value;
            dtpBirth.Checked = teacher.BirthDate.HasValue;
            txtNational.Text = teacher.NationalId;
            txtMobile.Text = teacher.Mobile;
            txtEmail.Text = teacher.Email;
            txtSubjects.Text = teacher.Subjects;
            txtAddress.Text = teacher.Address;
        }

        private void Clear()
        {
            teacher = new PreschoolTeacher();
            foreach (Control control in Controls)
                if (control is TextBox box) box.Clear();
            rbMale.Checked = rbFemale.Checked = false;
            dtpBirth.Value = DateTime.Today;
            dtpBirth.Checked = false;
            ActiveControl = txtName;
        }

        private void Phone_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !UserInput.IsPhoneKey(e.KeyChar);
        }

        private void National_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsControl(e.KeyChar) && (e.KeyChar < '0' || e.KeyChar > '9');
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bool isNew = teacher.Id == 0;
            teacher.Name = txtName.Text;
            teacher.Gender = rbMale.Checked ? "Male" : rbFemale.Checked ? "Female" : "";
            teacher.BirthDate = dtpBirth.Checked ? dtpBirth.Value.Date : (DateTime?)null;
            teacher.NationalId = txtNational.Text;
            teacher.Mobile = txtMobile.Text;
            teacher.Email = txtEmail.Text;
            teacher.Subjects = txtSubjects.Text;
            teacher.Address = txtAddress.Text;
            if (!Account.Try(() => { if (isNew) store.Add(teacher); else store.Update(teacher); })) return;
            if (!isNew)
            {
                DialogResult = DialogResult.OK;
                return;
            }

            MessageBox.Show(teacher.Name.Trim() + " is saved. You can add another teacher or close this window.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            Clear();
        }
    }
}
