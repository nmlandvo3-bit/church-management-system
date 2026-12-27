using System;
using System.Linq;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.Pre_School
{
    /// <summary>The week of one class: five days with four lessons.</summary>
    public partial class TimetableForm : ChurchForm
    {
        private readonly ClassStore store = new ClassStore(Session.ConnectionString);
        private readonly ComboBox[,] lessons;
        private readonly string first;
        private string shownClass;
        private bool loading = true, changed;

        public TimetableForm() : this("A")
        {
        }

        public TimetableForm(string className)
        {
            InitializeComponent();
            ScreenStyle.Apply(this);
            first = className;
            lessons = new[,]
            {
                { cmbMon1, cmbMon2, cmbMon3, cmbMon4 }, { cmbTue1, cmbTue2, cmbTue3, cmbTue4 }, { cmbWed1, cmbWed2, cmbWed3, cmbWed4 },
                { cmbThu1, cmbThu2, cmbThu3, cmbThu4 }, { cmbFri1, cmbFri2, cmbFri3, cmbFri4 }
            };
            Label[] days = { lblMon, lblTue, lblWed, lblThu, lblFri }, times = { lblTime1, lblTime2, lblTime4, lblTime5 };
            foreach (Label day in days) day.Font = Theme.Strong;
            lblPause3.ForeColor = lblPause6.ForeColor = Theme.TextMuted;
            for (int d = 0; d < Timetable.Days; d++)
                for (int l = 0; l < Timetable.Lessons; l++) lessons[d, l].AccessibleName = days[d].Text + " " + times[l].Text;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!Screens.Allowed(GetType())) return;
            bool change = Session.Can(Area.PreschoolClasses, AccessLevel.Change);
            btnSave.Visible = change;
            btnDelete.Visible = Session.Can(Area.PreschoolClasses, AccessLevel.Delete);
            cmbTeacher.Enabled = change;
            foreach (ComboBox box in lessons) box.Enabled = change;
            cmbClass.Text = first;
            loading = false;
            Reload();
        }

        private void cmbClass_Changed(object sender, EventArgs e)
        {
            if (loading || cmbClass.Text == shownClass) return;
            if (MayLeave())
            {
                Reload();
                return;
            }

            loading = true;
            cmbClass.Text = shownClass;
            loading = false;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!MayLeave()) e.Cancel = true;
            base.OnFormClosing(e);
        }

        private bool MayLeave()
        {
            if (!changed) return true;
            DialogResult answer = MessageBox.Show("Save the changes to the timetable of class " + shownClass + "?", Text, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            return answer == DialogResult.No || (answer == DialogResult.Yes && Save());
        }

        private void Reload()
        {
            shownClass = cmbClass.Text;
            Timetable saved = null;
            Account.Try(() =>
            {
                saved = store.GetTimetable(shownClass);
                cmbTeacher.Items.Clear();
                if (cmbTeacher.Enabled) cmbTeacher.Items.AddRange(store.TeacherNames());
            });
            Show(saved ?? new Timetable());
            btnDelete.Enabled = btnPrint.Enabled = saved != null;
        }

        private void Show(Timetable timetable)
        {
            string[] subjects = new string[0];
            Account.Try(() => subjects = store.Subjects());
            loading = true;
            cmbTeacher.Text = timetable.Teacher;
            for (int d = 0; d < Timetable.Days; d++)
                for (int l = 0; l < Timetable.Lessons; l++)
                {
                    // A subject that is no longer on the list stays in a saved timetable.
                    string subject = timetable.Subjects[d, l] ?? "";
                    ComboBox box = lessons[d, l];
                    box.Items.Clear();
                    box.Items.Add("");
                    box.Items.AddRange(subjects);
                    if (!box.Items.Contains(subject)) box.Items.Add(subject);
                    box.SelectedItem = subject;
                }

            loading = changed = false;
        }

        private Timetable Shown()
        {
            var timetable = new Timetable { Teacher = cmbTeacher.Text };
            for (int d = 0; d < Timetable.Days; d++)
                for (int l = 0; l < Timetable.Lessons; l++) timetable.Subjects[d, l] = lessons[d, l].Text;
            return timetable;
        }

        private void Lesson_Changed(object sender, EventArgs e)
        {
            if (!loading) changed = true;
        }

        private bool Save()
        {
            if (!Account.Try(() => store.SaveTimetable(shownClass, Shown()))) return false;
            changed = false;
            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!Save()) return;
            Reload();
            MessageBox.Show("The timetable of class " + shownClass + " is saved.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSubjects_Click(object sender, EventArgs e)
        {
            using (var form = new SubjectsForm()) form.ShowDialog(this);
            bool before = changed;
            Show(Shown());
            changed = before;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("The timetable of class " + shownClass + " will be deleted for good.", Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) != DialogResult.OK) return;
            if (Account.Try(() => store.DeleteTimetable(shownClass))) Reload();
        }

        private DataGridView Table()
        {
            var table = new DataGridView { AllowUserToAddRows = false, RowHeadersVisible = false, Font = Theme.Body };
            table.Columns.Add("Time", "Time");
            foreach (Label day in new[] { lblMon, lblTue, lblWed, lblThu, lblFri }) table.Columns.Add(day.Text, day.Text);
            void Row(Label time, Func<int, string> text) => table.Rows.Add(new object[] { time.Text }.Concat(Enumerable.Range(0, Timetable.Days).Select(text)).ToArray());
            Row(lblTime1, d => lessons[d, 0].Text);
            Row(lblTime2, d => lessons[d, 1].Text);
            Row(lblTime3, d => lblPause3.Text);
            Row(lblTime4, d => lessons[d, 2].Text);
            Row(lblTime5, d => lessons[d, 3].Text);
            Row(lblTime6, d => lblPause6.Text);
            return table;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            using (DataGridView table = Table()) RecordPrinter.List(table, Church.Name + " Preschool, class " + shownClass + ", " + cmbTeacher.Text);
        }
    }
}
