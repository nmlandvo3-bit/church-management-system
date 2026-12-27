using System;
using System.Linq;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.Ministries
{
    /// <summary>Adds one ministry record. Only the fields that this kind of record uses are shown.</summary>
    public partial class MinistryRecordForm : ChurchForm
    {
        private readonly MinistryStore store = new MinistryStore(Session.ConnectionString);
        private readonly MinistryView view;
        private string filled = "";

        public MinistryRecordForm() : this(MinistryView.Services)
        {
        }

        public MinistryRecordForm(MinistryView view)
        {
            this.view = view;
            InitializeComponent();
            ScreenStyle.Apply(this);
            cmbClass.Items.AddRange(MinistryStore.Classes);
            dtpStart.Value = DateTime.Today.AddHours(9);
            dtpEnd.Value = DateTime.Today.AddHours(12);
            dtpStart.Checked = dtpEnd.Checked = dtpBirth.Checked = dtpJoined.Checked = false;
            ShowFields();
        }

        private void ShowFields()
        {
            lblPastor.Text = view == MinistryView.Services ? "Preacher *" : "Pastor *";
            switch (view)
            {
                case MinistryView.Services:
                    Start("Add service", "Date of the service *", txtService, txtPastor, txtScripture, dtpDate, dtpStart, dtpEnd);
                    break;
                case MinistryView.Absences:
                    Start("Add absence", "Sunday of absence *", cmbName, txtMobile, txtAddress, dtpDate, txtReason);
                    dtpDate.Value = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
                    break;
                case MinistryView.Baptisms:
                    Start("Add baptism", "Date of baptism *", cmbName, txtAge, txtPastor, txtVenue, dtpDate);
                    break;
                case MinistryView.Converts:
                    Start("Add convert", "Date of conversion *", cmbName, txtAge, txtPastor, txtScripture, txtAddress, dtpDate);
                    break;
                case MinistryView.Deaths:
                    Start("Add death", "Date of death *", cmbName, txtAge, dtpBirth, dtpJoined, txtAddress, dtpDate, txtCertificate);
                    lblNote.Text = "Saving also removes this person from the members and the staff.";
                    lblNote.Visible = true;
                    break;
                case MinistryView.Teachers:
                    Start("Add teacher", "", cmbName, cmbGender, dtpBirth, txtMobile, txtEmail, cmbClass, txtAddress);
                    lblBirth.Text = "Date of birth";
                    break;
            }
        }

        /// <summary>Each row of the table holds a label and a field.</summary>
        private void Start(string title, string dateText, params Control[] used)
        {
            Text = title;
            lblDate.Text = dateText;
            foreach (Control label in fields.Controls.OfType<Label>().Where(l => l != lblNote))
            {
                Control field = fields.GetControlFromPosition(1, fields.GetRow(label));
                label.Visible = field.Visible = used.Contains(field);
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!Screens.Allowed(GetType())) return;
            if (view != MinistryView.Services) Account.Try(() => cmbName.Items.AddRange(store.MemberNames()));
        }

        /// <summary>Copies the details of a member. Someone who is not a member can be typed in by hand.</summary>
        private void cmbName_Fill(object sender, EventArgs e)
        {
            // Going back to the same name must not undo what was typed since.
            if (cmbName.Text.Trim() == filled) return;
            filled = cmbName.Text.Trim();
            Member member = null;
            if (filled == "" || !Account.Try(() => member = store.FindMember(cmbName.Text)) || member == null) return;
            txtAge.Text = member.Age?.ToString();
            cmbGender.SelectedIndex = cmbGender.FindStringExact(member.Gender);
            Set(dtpBirth, member.BirthDate);
            Set(dtpJoined, member.Joined);
            txtMobile.Text = member.Mobile;
            txtEmail.Text = member.Email;
            txtAddress.Text = member.Address;
        }

        private static void Set(DateTimePicker picker, DateTime? date)
        {
            if (date.HasValue && date >= picker.MinDate && date <= picker.MaxDate) picker.Value = date.Value;
            picker.Checked = date.HasValue;
        }

        private void txtMobile_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !UserInput.IsPhoneKey(e.KeyChar);
        }

        private void Digits_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsControl(e.KeyChar) && (e.KeyChar < '0' || e.KeyChar > '9');
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = view == MinistryView.Services ? txtService.Text : cmbName.Text;
            var record = new MinistryRecord
            {
                Name = name,
                Date = dtpDate.Value.Date,
                Gender = cmbGender.Text,
                Age = txtAge.Text,
                BirthDate = dtpBirth.Checked ? dtpBirth.Value.Date : (DateTime?)null,
                Joined = dtpJoined.Checked ? dtpJoined.Value.Date : (DateTime?)null,
                Mobile = txtMobile.Text,
                Email = txtEmail.Text,
                Address = txtAddress.Text,
                Class = cmbClass.Text,
                Pastor = txtPastor.Text,
                Scripture = txtScripture.Text,
                Venue = txtVenue.Text,
                Reason = txtReason.Text,
                CertificateId = txtCertificate.Text,
                StartTime = dtpStart.Checked ? dtpStart.Value.ToString("HH:mm") : "",
                EndTime = dtpEnd.Checked ? dtpEnd.Value.ToString("HH:mm") : ""
            };
            if (view == MinistryView.Deaths && name.Trim() != "" && MessageBox.Show("The death of " + name.Trim() + " will be recorded. The person's member record, with the photo, and staff record will be deleted for good.",
                Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) != DialogResult.OK) return;
            if (Account.Try(() => store.Add(view, record))) DialogResult = DialogResult.OK;
        }
    }
}
