namespace Church_Management_System.Pre_School
{
    partial class SubjectsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lstSubjects = new System.Windows.Forms.ListBox();
            this.lblNew = new System.Windows.Forms.Label();
            this.txtSubject = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lstSubjects
            // 
            this.lstSubjects.IntegralHeight = false;
            this.lstSubjects.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.lstSubjects.SelectedIndexChanged += new System.EventHandler(this.lstSubjects_Changed);
            this.lstSubjects.Location = new System.Drawing.Point(20, 20);
            this.lstSubjects.Name = "lstSubjects";
            this.lstSubjects.Size = new System.Drawing.Size(360, 220);
            this.lstSubjects.TabIndex = 0;
            // 
            // lblNew
            // 
            this.lblNew.Text = "New subject";
            this.lblNew.Location = new System.Drawing.Point(20, 259);
            this.lblNew.Name = "lblNew";
            this.lblNew.Size = new System.Drawing.Size(90, 20);
            this.lblNew.TabIndex = 1;
            // 
            // txtSubject
            // 
            this.txtSubject.MaxLength = 50;
            this.txtSubject.Location = new System.Drawing.Point(112, 256);
            this.txtSubject.Name = "txtSubject";
            this.txtSubject.Size = new System.Drawing.Size(166, 25);
            this.txtSubject.TabIndex = 2;
            // 
            // btnSave
            // 
            this.btnSave.Text = "Add";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnSave.Location = new System.Drawing.Point(288, 252);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(92, 34);
            this.btnSave.TabIndex = 3;
            // 
            // btnDelete
            // 
            this.btnDelete.Text = "Delete selected";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.btnDelete.Location = new System.Drawing.Point(20, 350);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(150, 34);
            this.btnDelete.TabIndex = 4;
            // 
            // btnCancel
            // 
            this.btnCancel.Text = "Close";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(270, 350);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 34);
            this.btnCancel.TabIndex = 5;
            // 
            // lblHint
            // 
            this.lblHint.Text = "Saved timetables keep a subject that is deleted here.";
            this.lblHint.Location = new System.Drawing.Point(20, 300);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(360, 40);
            this.lblHint.TabIndex = 6;
            // 
            // SubjectsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(400, 400);
            this.Controls.Add(this.lstSubjects);
            this.Controls.Add(this.lblNew);
            this.Controls.Add(this.txtSubject);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.lblHint);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "SubjectsForm";
            this.ShowIcon = false;
            this.Text = "Preschool subjects";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ListBox lstSubjects;
        private System.Windows.Forms.Label lblNew;
        private System.Windows.Forms.TextBox txtSubject;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblHint;
    }
}
