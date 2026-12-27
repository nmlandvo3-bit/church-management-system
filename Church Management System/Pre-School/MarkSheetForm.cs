using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Church_Management_System.Look;
using ChurchManagementSystem.Core;

namespace Church_Management_System.Pre_School
{
    /// <summary>Works out the grades of one learner and prints them.</summary>
    public partial class MarkSheetForm : ChurchForm
    {
        private readonly Learner learner;
        private readonly TextBox[] marks;
        private readonly Label[] grades;

        public MarkSheetForm() : this(new Learner { Name = "" })
        {
        }

        public MarkSheetForm(Learner learner)
        {
            InitializeComponent();
            ScreenStyle.Apply(this);
            this.learner = learner;
            marks = new[] { txtMark1, txtMark2, txtMark3, txtMark4, txtMark5 };
            grades = new[] { lblGrade1, lblGrade2, lblGrade3, lblGrade4, lblGrade5 };
            Label[] subjects = { lblSubject1, lblSubject2, lblSubject3, lblSubject4, lblSubject5 };
            for (int i = 0; i < subjects.Length; i++) marks[i].AccessibleName = subjects[i].Text = MarkSheet.Subjects[i];
            lblChild.Text = learner.Name;
            lblChild.Font = lblTotal.Font = Theme.Heading;
            lblHint.ForeColor = Theme.TextMuted;
            Mark_Changed(this, EventArgs.Empty);
        }

        private void Mark_Changed(object sender, EventArgs e)
        {
            int?[] read = marks.Select(box => MarkSheet.Mark(box.Text)).ToArray();
            for (int i = 0; i < read.Length; i++)
            {
                grades[i].ForeColor = read[i].HasValue || marks[i].Text == "" ? Theme.Text : Theme.Danger;
                grades[i].Text = read[i].HasValue ? MarkSheet.Percent(read[i].Value, MarkSheet.Most) + "   Grade " + MarkSheet.Grade(MarkSheet.Subjects[i], read[i].Value) : marks[i].Text == "" ? "" : "0 to 50, please";
            }

            btnSave.Enabled = read.All(m => m.HasValue);
            lblTotal.Text = btnSave.Enabled ? "Total: " + MarkSheet.Lines(read.Select(m => m.Value).ToArray()).Last().Value : "Total: fill in every mark";
        }

        private IEnumerable<KeyValuePair<string, string>> Report()
        {
            yield return new KeyValuePair<string, string>("Class", txtClass.Text.Trim());
            yield return new KeyValuePair<string, string>("Room", txtRoom.Text.Trim());
            foreach (KeyValuePair<string, string> line in MarkSheet.Lines(marks.Select(box => MarkSheet.Mark(box.Text) ?? 0).ToArray())) yield return line;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            RecordPrinter.Preview(this, Church.Name + " Preschool Report", learner.Name, null, Report().ToArray());
        }
    }
}
