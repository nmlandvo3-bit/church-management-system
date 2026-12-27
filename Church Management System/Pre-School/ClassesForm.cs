using System;
using System.Linq;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.Pre_School
{
    /// <summary>The learners and teachers of the two preschool classes.</summary>
    public partial class ClassesForm : ChurchForm
    {
        private readonly ClassStore store = new ClassStore(Session.ConnectionString);

        public ClassesForm()
        {
            InitializeComponent();
            ScreenStyle.Apply(this);
            lblAdd.Font = lblTeachers.Font = Theme.Strong;
        }

        private string ClassName => cmbClass.Text;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!Screens.Allowed(GetType())) return;
            bool change = Session.Can(Area.PreschoolClasses, AccessLevel.Change), delete = Session.Can(Area.PreschoolClasses, AccessLevel.Delete);
            lblAdd.Visible = cmbLearner.Visible = btnAdd.Visible = cmbTeacher.Visible = btnAddTeacher.Visible = change;
            btnRemove.Visible = btnEmpty.Visible = btnRemoveTeacher.Visible = delete;
            cmbClass.SelectedIndex = 0;
        }

        private void cmbClass_Changed(object sender, EventArgs e)
        {
            Reload();
        }

        private void Reload()
        {
            Account.Try(() =>
            {
                grid.DataSource = store.Learners(ClassName);
                grid.Columns["No."].FillWeight = 30;
                grid.Columns["Name"].FillWeight = 130;
                lblCount.Text = grid.Rows.Count + " of " + ClassStore.MostLearners + " learners";
                Fill(lstTeachers.Items, store.ClassTeachers(ClassName));
                if (!btnAdd.Visible) return;
                Fill(cmbLearner.Items, store.WithoutClass());
                Fill(cmbTeacher.Items, store.TeacherNames().Except(lstTeachers.Items.Cast<string>(), StringComparer.OrdinalIgnoreCase).ToArray());
                btnAdd.Enabled = cmbLearner.Enabled = cmbLearner.Items.Count > 0;
                btnAddTeacher.Enabled = cmbTeacher.Enabled = cmbTeacher.Items.Count > 0;
            });
            btnRemoveTeacher.Enabled = lstTeachers.Items.Count > 0;
            btnRemove.Enabled = grid.SelectedRows.Count > 0;
        }

        private static void Fill(System.Collections.IList items, string[] names)
        {
            items.Clear();
            foreach (string name in names) items.Add(name);
        }

        private void grid_SelectionChanged(object sender, EventArgs e)
        {
            btnRemove.Enabled = grid.SelectedRows.Count > 0;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (Account.Try(() => store.AddLearner(ClassName, cmbLearner.Text))) Reload();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0) return;
            DataGridViewCellCollection learner = grid.SelectedRows[0].Cells;
            if (!Agreed(learner["Name"].Value + " will be taken off the list of class " + ClassName + ". The admission and the attendance register stay.")) return;
            if (Account.Try(() => store.RemoveLearner(ClassName, (int)learner["No."].Value))) Reload();
        }

        private void btnAddTeacher_Click(object sender, EventArgs e)
        {
            if (Account.Try(() => store.AddClassTeacher(ClassName, cmbTeacher.Text))) Reload();
        }

        private void btnRemoveTeacher_Click(object sender, EventArgs e)
        {
            if (!(lstTeachers.SelectedItem is string name))
            {
                MessageBox.Show("Please select a class teacher first.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (Agreed(name + " will no longer be a teacher of class " + ClassName + ".") && Account.Try(() => store.RemoveClassTeacher(ClassName, name))) Reload();
        }

        private bool Agreed(string message)
        {
            return MessageBox.Show(message, Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (grid.Rows.Count > 0) RecordPrinter.List(grid, Church.Name + " Preschool, class " + ClassName);
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            using (var form = new RegisterForm(ClassName)) form.ShowDialog(this);
        }

        private void btnTimetable_Click(object sender, EventArgs e)
        {
            using (var form = new TimetableForm(ClassName)) form.ShowDialog(this);
        }

        private void btnEmpty_Click(object sender, EventArgs e)
        {
            using (var form = new DeleteClassRecordsForm("Empty the lists of BOTH classes?", () => store.EmptyLists() + " learners were taken off the class lists.")) form.ShowDialog(this);
            Reload();
        }
    }
}
