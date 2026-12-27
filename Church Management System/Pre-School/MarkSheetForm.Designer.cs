namespace Church_Management_System.Pre_School
{
    partial class MarkSheetForm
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
            this.lblChild = new System.Windows.Forms.Label();
            this.lblClass = new System.Windows.Forms.Label();
            this.txtClass = new System.Windows.Forms.TextBox();
            this.lblRoom = new System.Windows.Forms.Label();
            this.txtRoom = new System.Windows.Forms.TextBox();
            this.lblMarks = new System.Windows.Forms.Label();
            this.lblSubject1 = new System.Windows.Forms.Label();
            this.txtMark1 = new System.Windows.Forms.TextBox();
            this.lblGrade1 = new System.Windows.Forms.Label();
            this.lblSubject2 = new System.Windows.Forms.Label();
            this.txtMark2 = new System.Windows.Forms.TextBox();
            this.lblGrade2 = new System.Windows.Forms.Label();
            this.lblSubject3 = new System.Windows.Forms.Label();
            this.txtMark3 = new System.Windows.Forms.TextBox();
            this.lblGrade3 = new System.Windows.Forms.Label();
            this.lblSubject4 = new System.Windows.Forms.Label();
            this.txtMark4 = new System.Windows.Forms.TextBox();
            this.lblGrade4 = new System.Windows.Forms.Label();
            this.lblSubject5 = new System.Windows.Forms.Label();
            this.txtMark5 = new System.Windows.Forms.TextBox();
            this.lblGrade5 = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblChild
            // 
            this.lblChild.Text = "Learner";
            this.lblChild.Location = new System.Drawing.Point(20, 20);
            this.lblChild.Name = "lblChild";
            this.lblChild.Size = new System.Drawing.Size(440, 24);
            this.lblChild.TabIndex = 0;
            // 
            // lblClass
            // 
            this.lblClass.Text = "Class";
            this.lblClass.Location = new System.Drawing.Point(20, 59);
            this.lblClass.Name = "lblClass";
            this.lblClass.Size = new System.Drawing.Size(70, 20);
            this.lblClass.TabIndex = 1;
            // 
            // txtClass
            // 
            this.txtClass.MaxLength = 20;
            this.txtClass.Location = new System.Drawing.Point(100, 56);
            this.txtClass.Name = "txtClass";
            this.txtClass.Size = new System.Drawing.Size(110, 25);
            this.txtClass.TabIndex = 2;
            // 
            // lblRoom
            // 
            this.lblRoom.Text = "Room";
            this.lblRoom.Location = new System.Drawing.Point(240, 59);
            this.lblRoom.Name = "lblRoom";
            this.lblRoom.Size = new System.Drawing.Size(60, 20);
            this.lblRoom.TabIndex = 3;
            // 
            // txtRoom
            // 
            this.txtRoom.MaxLength = 20;
            this.txtRoom.Location = new System.Drawing.Point(310, 56);
            this.txtRoom.Name = "txtRoom";
            this.txtRoom.Size = new System.Drawing.Size(110, 25);
            this.txtRoom.TabIndex = 4;
            // 
            // lblMarks
            // 
            this.lblMarks.Text = "Marks from 0 to 50";
            this.lblMarks.Location = new System.Drawing.Point(20, 100);
            this.lblMarks.Name = "lblMarks";
            this.lblMarks.Size = new System.Drawing.Size(440, 20);
            this.lblMarks.TabIndex = 5;
            // 
            // lblSubject1
            // 
            this.lblSubject1.Text = "Subject";
            this.lblSubject1.Location = new System.Drawing.Point(20, 133);
            this.lblSubject1.Name = "lblSubject1";
            this.lblSubject1.Size = new System.Drawing.Size(190, 20);
            this.lblSubject1.TabIndex = 6;
            // 
            // txtMark1
            // 
            this.txtMark1.MaxLength = 2;
            this.txtMark1.TextChanged += new System.EventHandler(this.Mark_Changed);
            this.txtMark1.Location = new System.Drawing.Point(220, 130);
            this.txtMark1.Name = "txtMark1";
            this.txtMark1.Size = new System.Drawing.Size(70, 25);
            this.txtMark1.TabIndex = 7;
            // 
            // lblGrade1
            // 
            this.lblGrade1.Text = "";
            this.lblGrade1.Location = new System.Drawing.Point(310, 133);
            this.lblGrade1.Name = "lblGrade1";
            this.lblGrade1.Size = new System.Drawing.Size(160, 20);
            this.lblGrade1.TabIndex = 8;
            // 
            // lblSubject2
            // 
            this.lblSubject2.Text = "Subject";
            this.lblSubject2.Location = new System.Drawing.Point(20, 171);
            this.lblSubject2.Name = "lblSubject2";
            this.lblSubject2.Size = new System.Drawing.Size(190, 20);
            this.lblSubject2.TabIndex = 9;
            // 
            // txtMark2
            // 
            this.txtMark2.MaxLength = 2;
            this.txtMark2.TextChanged += new System.EventHandler(this.Mark_Changed);
            this.txtMark2.Location = new System.Drawing.Point(220, 168);
            this.txtMark2.Name = "txtMark2";
            this.txtMark2.Size = new System.Drawing.Size(70, 25);
            this.txtMark2.TabIndex = 10;
            // 
            // lblGrade2
            // 
            this.lblGrade2.Text = "";
            this.lblGrade2.Location = new System.Drawing.Point(310, 171);
            this.lblGrade2.Name = "lblGrade2";
            this.lblGrade2.Size = new System.Drawing.Size(160, 20);
            this.lblGrade2.TabIndex = 11;
            // 
            // lblSubject3
            // 
            this.lblSubject3.Text = "Subject";
            this.lblSubject3.Location = new System.Drawing.Point(20, 209);
            this.lblSubject3.Name = "lblSubject3";
            this.lblSubject3.Size = new System.Drawing.Size(190, 20);
            this.lblSubject3.TabIndex = 12;
            // 
            // txtMark3
            // 
            this.txtMark3.MaxLength = 2;
            this.txtMark3.TextChanged += new System.EventHandler(this.Mark_Changed);
            this.txtMark3.Location = new System.Drawing.Point(220, 206);
            this.txtMark3.Name = "txtMark3";
            this.txtMark3.Size = new System.Drawing.Size(70, 25);
            this.txtMark3.TabIndex = 13;
            // 
            // lblGrade3
            // 
            this.lblGrade3.Text = "";
            this.lblGrade3.Location = new System.Drawing.Point(310, 209);
            this.lblGrade3.Name = "lblGrade3";
            this.lblGrade3.Size = new System.Drawing.Size(160, 20);
            this.lblGrade3.TabIndex = 14;
            // 
            // lblSubject4
            // 
            this.lblSubject4.Text = "Subject";
            this.lblSubject4.Location = new System.Drawing.Point(20, 247);
            this.lblSubject4.Name = "lblSubject4";
            this.lblSubject4.Size = new System.Drawing.Size(190, 20);
            this.lblSubject4.TabIndex = 15;
            // 
            // txtMark4
            // 
            this.txtMark4.MaxLength = 2;
            this.txtMark4.TextChanged += new System.EventHandler(this.Mark_Changed);
            this.txtMark4.Location = new System.Drawing.Point(220, 244);
            this.txtMark4.Name = "txtMark4";
            this.txtMark4.Size = new System.Drawing.Size(70, 25);
            this.txtMark4.TabIndex = 16;
            // 
            // lblGrade4
            // 
            this.lblGrade4.Text = "";
            this.lblGrade4.Location = new System.Drawing.Point(310, 247);
            this.lblGrade4.Name = "lblGrade4";
            this.lblGrade4.Size = new System.Drawing.Size(160, 20);
            this.lblGrade4.TabIndex = 17;
            // 
            // lblSubject5
            // 
            this.lblSubject5.Text = "Subject";
            this.lblSubject5.Location = new System.Drawing.Point(20, 285);
            this.lblSubject5.Name = "lblSubject5";
            this.lblSubject5.Size = new System.Drawing.Size(190, 20);
            this.lblSubject5.TabIndex = 18;
            // 
            // txtMark5
            // 
            this.txtMark5.MaxLength = 2;
            this.txtMark5.TextChanged += new System.EventHandler(this.Mark_Changed);
            this.txtMark5.Location = new System.Drawing.Point(220, 282);
            this.txtMark5.Name = "txtMark5";
            this.txtMark5.Size = new System.Drawing.Size(70, 25);
            this.txtMark5.TabIndex = 19;
            // 
            // lblGrade5
            // 
            this.lblGrade5.Text = "";
            this.lblGrade5.Location = new System.Drawing.Point(310, 285);
            this.lblGrade5.Name = "lblGrade5";
            this.lblGrade5.Size = new System.Drawing.Size(160, 20);
            this.lblGrade5.TabIndex = 20;
            // 
            // lblTotal
            // 
            this.lblTotal.Text = "";
            this.lblTotal.Location = new System.Drawing.Point(20, 330);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(440, 24);
            this.lblTotal.TabIndex = 21;
            // 
            // lblHint
            // 
            this.lblHint.Text = "The marks are only printed. They are not saved.";
            this.lblHint.Location = new System.Drawing.Point(20, 360);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(440, 20);
            this.lblHint.TabIndex = 22;
            // 
            // btnSave
            // 
            this.btnSave.Text = "Print";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnSave.Location = new System.Drawing.Point(220, 396);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 34);
            this.btnSave.TabIndex = 23;
            // 
            // btnCancel
            // 
            this.btnCancel.Text = "Close";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(350, 396);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 34);
            this.btnCancel.TabIndex = 24;
            // 
            // MarkSheetForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(480, 446);
            this.Controls.Add(this.lblChild);
            this.Controls.Add(this.lblClass);
            this.Controls.Add(this.txtClass);
            this.Controls.Add(this.lblRoom);
            this.Controls.Add(this.txtRoom);
            this.Controls.Add(this.lblMarks);
            this.Controls.Add(this.lblSubject1);
            this.Controls.Add(this.txtMark1);
            this.Controls.Add(this.lblGrade1);
            this.Controls.Add(this.lblSubject2);
            this.Controls.Add(this.txtMark2);
            this.Controls.Add(this.lblGrade2);
            this.Controls.Add(this.lblSubject3);
            this.Controls.Add(this.txtMark3);
            this.Controls.Add(this.lblGrade3);
            this.Controls.Add(this.lblSubject4);
            this.Controls.Add(this.txtMark4);
            this.Controls.Add(this.lblGrade4);
            this.Controls.Add(this.lblSubject5);
            this.Controls.Add(this.txtMark5);
            this.Controls.Add(this.lblGrade5);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "MarkSheetForm";
            this.ShowIcon = false;
            this.Text = "School report";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblChild;
        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.TextBox txtClass;
        private System.Windows.Forms.Label lblRoom;
        private System.Windows.Forms.TextBox txtRoom;
        private System.Windows.Forms.Label lblMarks;
        private System.Windows.Forms.Label lblSubject1;
        private System.Windows.Forms.TextBox txtMark1;
        private System.Windows.Forms.Label lblGrade1;
        private System.Windows.Forms.Label lblSubject2;
        private System.Windows.Forms.TextBox txtMark2;
        private System.Windows.Forms.Label lblGrade2;
        private System.Windows.Forms.Label lblSubject3;
        private System.Windows.Forms.TextBox txtMark3;
        private System.Windows.Forms.Label lblGrade3;
        private System.Windows.Forms.Label lblSubject4;
        private System.Windows.Forms.TextBox txtMark4;
        private System.Windows.Forms.Label lblGrade4;
        private System.Windows.Forms.Label lblSubject5;
        private System.Windows.Forms.TextBox txtMark5;
        private System.Windows.Forms.Label lblGrade5;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
