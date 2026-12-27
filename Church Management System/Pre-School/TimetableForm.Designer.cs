namespace Church_Management_System.Pre_School
{
    partial class TimetableForm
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
            this.lblClass = new System.Windows.Forms.Label();
            this.cmbClass = new System.Windows.Forms.ComboBox();
            this.lblTeacher = new System.Windows.Forms.Label();
            this.cmbTeacher = new System.Windows.Forms.ComboBox();
            this.lblMon = new System.Windows.Forms.Label();
            this.lblTue = new System.Windows.Forms.Label();
            this.lblWed = new System.Windows.Forms.Label();
            this.lblThu = new System.Windows.Forms.Label();
            this.lblFri = new System.Windows.Forms.Label();
            this.lblTime1 = new System.Windows.Forms.Label();
            this.cmbMon1 = new System.Windows.Forms.ComboBox();
            this.cmbTue1 = new System.Windows.Forms.ComboBox();
            this.cmbWed1 = new System.Windows.Forms.ComboBox();
            this.cmbThu1 = new System.Windows.Forms.ComboBox();
            this.cmbFri1 = new System.Windows.Forms.ComboBox();
            this.lblTime2 = new System.Windows.Forms.Label();
            this.cmbMon2 = new System.Windows.Forms.ComboBox();
            this.cmbTue2 = new System.Windows.Forms.ComboBox();
            this.cmbWed2 = new System.Windows.Forms.ComboBox();
            this.cmbThu2 = new System.Windows.Forms.ComboBox();
            this.cmbFri2 = new System.Windows.Forms.ComboBox();
            this.lblTime3 = new System.Windows.Forms.Label();
            this.lblPause3 = new System.Windows.Forms.Label();
            this.lblTime4 = new System.Windows.Forms.Label();
            this.cmbMon3 = new System.Windows.Forms.ComboBox();
            this.cmbTue3 = new System.Windows.Forms.ComboBox();
            this.cmbWed3 = new System.Windows.Forms.ComboBox();
            this.cmbThu3 = new System.Windows.Forms.ComboBox();
            this.cmbFri3 = new System.Windows.Forms.ComboBox();
            this.lblTime5 = new System.Windows.Forms.Label();
            this.cmbMon4 = new System.Windows.Forms.ComboBox();
            this.cmbTue4 = new System.Windows.Forms.ComboBox();
            this.cmbWed4 = new System.Windows.Forms.ComboBox();
            this.cmbThu4 = new System.Windows.Forms.ComboBox();
            this.cmbFri4 = new System.Windows.Forms.ComboBox();
            this.lblTime6 = new System.Windows.Forms.Label();
            this.lblPause6 = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnSubjects = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblClass
            // 
            this.lblClass.Text = "Class";
            this.lblClass.Location = new System.Drawing.Point(20, 20);
            this.lblClass.Name = "lblClass";
            this.lblClass.Size = new System.Drawing.Size(56, 20);
            this.lblClass.TabIndex = 0;
            // 
            // cmbClass
            // 
            this.cmbClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClass.Items.AddRange(new object[] { "A", "B" });
            this.cmbClass.SelectedIndexChanged += new System.EventHandler(this.cmbClass_Changed);
            this.cmbClass.Location = new System.Drawing.Point(78, 17);
            this.cmbClass.Name = "cmbClass";
            this.cmbClass.Size = new System.Drawing.Size(70, 25);
            this.cmbClass.TabIndex = 1;
            // 
            // lblTeacher
            // 
            this.lblTeacher.Text = "Class teacher";
            this.lblTeacher.Location = new System.Drawing.Point(176, 20);
            this.lblTeacher.Name = "lblTeacher";
            this.lblTeacher.Size = new System.Drawing.Size(104, 20);
            this.lblTeacher.TabIndex = 2;
            // 
            // cmbTeacher
            // 
            this.cmbTeacher.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbTeacher.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbTeacher.MaxLength = 80;
            this.cmbTeacher.TextChanged += new System.EventHandler(this.Lesson_Changed);
            this.cmbTeacher.Location = new System.Drawing.Point(284, 17);
            this.cmbTeacher.Name = "cmbTeacher";
            this.cmbTeacher.Size = new System.Drawing.Size(260, 25);
            this.cmbTeacher.TabIndex = 3;
            // 
            // lblMon
            // 
            this.lblMon.Text = "Monday";
            this.lblMon.Location = new System.Drawing.Point(130, 60);
            this.lblMon.Name = "lblMon";
            this.lblMon.Size = new System.Drawing.Size(152, 20);
            this.lblMon.TabIndex = 4;
            // 
            // lblTue
            // 
            this.lblTue.Text = "Tuesday";
            this.lblTue.Location = new System.Drawing.Point(292, 60);
            this.lblTue.Name = "lblTue";
            this.lblTue.Size = new System.Drawing.Size(152, 20);
            this.lblTue.TabIndex = 5;
            // 
            // lblWed
            // 
            this.lblWed.Text = "Wednesday";
            this.lblWed.Location = new System.Drawing.Point(454, 60);
            this.lblWed.Name = "lblWed";
            this.lblWed.Size = new System.Drawing.Size(152, 20);
            this.lblWed.TabIndex = 6;
            // 
            // lblThu
            // 
            this.lblThu.Text = "Thursday";
            this.lblThu.Location = new System.Drawing.Point(616, 60);
            this.lblThu.Name = "lblThu";
            this.lblThu.Size = new System.Drawing.Size(152, 20);
            this.lblThu.TabIndex = 7;
            // 
            // lblFri
            // 
            this.lblFri.Text = "Friday";
            this.lblFri.Location = new System.Drawing.Point(778, 60);
            this.lblFri.Name = "lblFri";
            this.lblFri.Size = new System.Drawing.Size(152, 20);
            this.lblFri.TabIndex = 8;
            // 
            // lblTime1
            // 
            this.lblTime1.Text = "8 - 9 AM";
            this.lblTime1.Location = new System.Drawing.Point(20, 93);
            this.lblTime1.Name = "lblTime1";
            this.lblTime1.Size = new System.Drawing.Size(106, 20);
            this.lblTime1.TabIndex = 9;
            // 
            // cmbMon1
            // 
            this.cmbMon1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMon1.SelectedIndexChanged += new System.EventHandler(this.Lesson_Changed);
            this.cmbMon1.Location = new System.Drawing.Point(130, 90);
            this.cmbMon1.Name = "cmbMon1";
            this.cmbMon1.Size = new System.Drawing.Size(152, 25);
            this.cmbMon1.TabIndex = 10;
            // 
            // cmbTue1
            // 
            this.cmbTue1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTue1.SelectedIndexChanged += new System.EventHandler(this.Lesson_Changed);
            this.cmbTue1.Location = new System.Drawing.Point(292, 90);
            this.cmbTue1.Name = "cmbTue1";
            this.cmbTue1.Size = new System.Drawing.Size(152, 25);
            this.cmbTue1.TabIndex = 11;
            // 
            // cmbWed1
            // 
            this.cmbWed1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbWed1.SelectedIndexChanged += new System.EventHandler(this.Lesson_Changed);
            this.cmbWed1.Location = new System.Drawing.Point(454, 90);
            this.cmbWed1.Name = "cmbWed1";
            this.cmbWed1.Size = new System.Drawing.Size(152, 25);
            this.cmbWed1.TabIndex = 12;
            // 
            // cmbThu1
            // 
            this.cmbThu1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbThu1.SelectedIndexChanged += new System.EventHandler(this.Lesson_Changed);
            this.cmbThu1.Location = new System.Drawing.Point(616, 90);
            this.cmbThu1.Name = "cmbThu1";
            this.cmbThu1.Size = new System.Drawing.Size(152, 25);
            this.cmbThu1.TabIndex = 13;
            // 
            // cmbFri1
            // 
            this.cmbFri1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFri1.SelectedIndexChanged += new System.EventHandler(this.Lesson_Changed);
            this.cmbFri1.Location = new System.Drawing.Point(778, 90);
            this.cmbFri1.Name = "cmbFri1";
            this.cmbFri1.Size = new System.Drawing.Size(152, 25);
            this.cmbFri1.TabIndex = 14;
            // 
            // lblTime2
            // 
            this.lblTime2.Text = "9 - 10 AM";
            this.lblTime2.Location = new System.Drawing.Point(20, 133);
            this.lblTime2.Name = "lblTime2";
            this.lblTime2.Size = new System.Drawing.Size(106, 20);
            this.lblTime2.TabIndex = 15;
            // 
            // cmbMon2
            // 
            this.cmbMon2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMon2.SelectedIndexChanged += new System.EventHandler(this.Lesson_Changed);
            this.cmbMon2.Location = new System.Drawing.Point(130, 130);
            this.cmbMon2.Name = "cmbMon2";
            this.cmbMon2.Size = new System.Drawing.Size(152, 25);
            this.cmbMon2.TabIndex = 16;
            // 
            // cmbTue2
            // 
            this.cmbTue2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTue2.SelectedIndexChanged += new System.EventHandler(this.Lesson_Changed);
            this.cmbTue2.Location = new System.Drawing.Point(292, 130);
            this.cmbTue2.Name = "cmbTue2";
            this.cmbTue2.Size = new System.Drawing.Size(152, 25);
            this.cmbTue2.TabIndex = 17;
            // 
            // cmbWed2
            // 
            this.cmbWed2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbWed2.SelectedIndexChanged += new System.EventHandler(this.Lesson_Changed);
            this.cmbWed2.Location = new System.Drawing.Point(454, 130);
            this.cmbWed2.Name = "cmbWed2";
            this.cmbWed2.Size = new System.Drawing.Size(152, 25);
            this.cmbWed2.TabIndex = 18;
            // 
            // cmbThu2
            // 
            this.cmbThu2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbThu2.SelectedIndexChanged += new System.EventHandler(this.Lesson_Changed);
            this.cmbThu2.Location = new System.Drawing.Point(616, 130);
            this.cmbThu2.Name = "cmbThu2";
            this.cmbThu2.Size = new System.Drawing.Size(152, 25);
            this.cmbThu2.TabIndex = 19;
            // 
            // cmbFri2
            // 
            this.cmbFri2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFri2.SelectedIndexChanged += new System.EventHandler(this.Lesson_Changed);
            this.cmbFri2.Location = new System.Drawing.Point(778, 130);
            this.cmbFri2.Name = "cmbFri2";
            this.cmbFri2.Size = new System.Drawing.Size(152, 25);
            this.cmbFri2.TabIndex = 20;
            // 
            // lblTime3
            // 
            this.lblTime3.Text = "10 - 11 AM";
            this.lblTime3.Location = new System.Drawing.Point(20, 173);
            this.lblTime3.Name = "lblTime3";
            this.lblTime3.Size = new System.Drawing.Size(106, 20);
            this.lblTime3.TabIndex = 21;
            // 
            // lblPause3
            // 
            this.lblPause3.Text = "Break";
            this.lblPause3.Location = new System.Drawing.Point(130, 173);
            this.lblPause3.Name = "lblPause3";
            this.lblPause3.Size = new System.Drawing.Size(800, 20);
            this.lblPause3.TabIndex = 22;
            // 
            // lblTime4
            // 
            this.lblTime4.Text = "11 AM - 12 PM";
            this.lblTime4.Location = new System.Drawing.Point(20, 213);
            this.lblTime4.Name = "lblTime4";
            this.lblTime4.Size = new System.Drawing.Size(106, 20);
            this.lblTime4.TabIndex = 23;
            // 
            // cmbMon3
            // 
            this.cmbMon3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMon3.SelectedIndexChanged += new System.EventHandler(this.Lesson_Changed);
            this.cmbMon3.Location = new System.Drawing.Point(130, 210);
            this.cmbMon3.Name = "cmbMon3";
            this.cmbMon3.Size = new System.Drawing.Size(152, 25);
            this.cmbMon3.TabIndex = 24;
            // 
            // cmbTue3
            // 
            this.cmbTue3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTue3.SelectedIndexChanged += new System.EventHandler(this.Lesson_Changed);
            this.cmbTue3.Location = new System.Drawing.Point(292, 210);
            this.cmbTue3.Name = "cmbTue3";
            this.cmbTue3.Size = new System.Drawing.Size(152, 25);
            this.cmbTue3.TabIndex = 25;
            // 
            // cmbWed3
            // 
            this.cmbWed3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbWed3.SelectedIndexChanged += new System.EventHandler(this.Lesson_Changed);
            this.cmbWed3.Location = new System.Drawing.Point(454, 210);
            this.cmbWed3.Name = "cmbWed3";
            this.cmbWed3.Size = new System.Drawing.Size(152, 25);
            this.cmbWed3.TabIndex = 26;
            // 
            // cmbThu3
            // 
            this.cmbThu3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbThu3.SelectedIndexChanged += new System.EventHandler(this.Lesson_Changed);
            this.cmbThu3.Location = new System.Drawing.Point(616, 210);
            this.cmbThu3.Name = "cmbThu3";
            this.cmbThu3.Size = new System.Drawing.Size(152, 25);
            this.cmbThu3.TabIndex = 27;
            // 
            // cmbFri3
            // 
            this.cmbFri3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFri3.SelectedIndexChanged += new System.EventHandler(this.Lesson_Changed);
            this.cmbFri3.Location = new System.Drawing.Point(778, 210);
            this.cmbFri3.Name = "cmbFri3";
            this.cmbFri3.Size = new System.Drawing.Size(152, 25);
            this.cmbFri3.TabIndex = 28;
            // 
            // lblTime5
            // 
            this.lblTime5.Text = "12 - 1 PM";
            this.lblTime5.Location = new System.Drawing.Point(20, 253);
            this.lblTime5.Name = "lblTime5";
            this.lblTime5.Size = new System.Drawing.Size(106, 20);
            this.lblTime5.TabIndex = 29;
            // 
            // cmbMon4
            // 
            this.cmbMon4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMon4.SelectedIndexChanged += new System.EventHandler(this.Lesson_Changed);
            this.cmbMon4.Location = new System.Drawing.Point(130, 250);
            this.cmbMon4.Name = "cmbMon4";
            this.cmbMon4.Size = new System.Drawing.Size(152, 25);
            this.cmbMon4.TabIndex = 30;
            // 
            // cmbTue4
            // 
            this.cmbTue4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTue4.SelectedIndexChanged += new System.EventHandler(this.Lesson_Changed);
            this.cmbTue4.Location = new System.Drawing.Point(292, 250);
            this.cmbTue4.Name = "cmbTue4";
            this.cmbTue4.Size = new System.Drawing.Size(152, 25);
            this.cmbTue4.TabIndex = 31;
            // 
            // cmbWed4
            // 
            this.cmbWed4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbWed4.SelectedIndexChanged += new System.EventHandler(this.Lesson_Changed);
            this.cmbWed4.Location = new System.Drawing.Point(454, 250);
            this.cmbWed4.Name = "cmbWed4";
            this.cmbWed4.Size = new System.Drawing.Size(152, 25);
            this.cmbWed4.TabIndex = 32;
            // 
            // cmbThu4
            // 
            this.cmbThu4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbThu4.SelectedIndexChanged += new System.EventHandler(this.Lesson_Changed);
            this.cmbThu4.Location = new System.Drawing.Point(616, 250);
            this.cmbThu4.Name = "cmbThu4";
            this.cmbThu4.Size = new System.Drawing.Size(152, 25);
            this.cmbThu4.TabIndex = 33;
            // 
            // cmbFri4
            // 
            this.cmbFri4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFri4.SelectedIndexChanged += new System.EventHandler(this.Lesson_Changed);
            this.cmbFri4.Location = new System.Drawing.Point(778, 250);
            this.cmbFri4.Name = "cmbFri4";
            this.cmbFri4.Size = new System.Drawing.Size(152, 25);
            this.cmbFri4.TabIndex = 34;
            // 
            // lblTime6
            // 
            this.lblTime6.Text = "1 PM";
            this.lblTime6.Location = new System.Drawing.Point(20, 293);
            this.lblTime6.Name = "lblTime6";
            this.lblTime6.Size = new System.Drawing.Size(106, 20);
            this.lblTime6.TabIndex = 35;
            // 
            // lblPause6
            // 
            this.lblPause6.Text = "Home time";
            this.lblPause6.Location = new System.Drawing.Point(130, 293);
            this.lblPause6.Name = "lblPause6";
            this.lblPause6.Size = new System.Drawing.Size(800, 20);
            this.lblPause6.TabIndex = 36;
            // 
            // btnSave
            // 
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnSave.Location = new System.Drawing.Point(20, 344);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 34);
            this.btnSave.TabIndex = 37;
            // 
            // btnSubjects
            // 
            this.btnSubjects.Text = "Subjects";
            this.btnSubjects.UseVisualStyleBackColor = true;
            this.btnSubjects.Click += new System.EventHandler(this.btnSubjects_Click);
            this.btnSubjects.Location = new System.Drawing.Point(138, 344);
            this.btnSubjects.Name = "btnSubjects";
            this.btnSubjects.Size = new System.Drawing.Size(110, 34);
            this.btnSubjects.TabIndex = 38;
            // 
            // btnPrint
            // 
            this.btnPrint.Text = "Print";
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            this.btnPrint.Location = new System.Drawing.Point(256, 344);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(90, 34);
            this.btnPrint.TabIndex = 39;
            // 
            // btnDelete
            // 
            this.btnDelete.Text = "Delete timetable";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.btnDelete.Location = new System.Drawing.Point(354, 344);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(150, 34);
            this.btnDelete.TabIndex = 40;
            // 
            // btnCancel
            // 
            this.btnCancel.Text = "Close";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(820, 344);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 34);
            this.btnCancel.TabIndex = 41;
            // 
            // TimetableForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(950, 396);
            this.Controls.Add(this.lblClass);
            this.Controls.Add(this.cmbClass);
            this.Controls.Add(this.lblTeacher);
            this.Controls.Add(this.cmbTeacher);
            this.Controls.Add(this.lblMon);
            this.Controls.Add(this.lblTue);
            this.Controls.Add(this.lblWed);
            this.Controls.Add(this.lblThu);
            this.Controls.Add(this.lblFri);
            this.Controls.Add(this.lblTime1);
            this.Controls.Add(this.cmbMon1);
            this.Controls.Add(this.cmbTue1);
            this.Controls.Add(this.cmbWed1);
            this.Controls.Add(this.cmbThu1);
            this.Controls.Add(this.cmbFri1);
            this.Controls.Add(this.lblTime2);
            this.Controls.Add(this.cmbMon2);
            this.Controls.Add(this.cmbTue2);
            this.Controls.Add(this.cmbWed2);
            this.Controls.Add(this.cmbThu2);
            this.Controls.Add(this.cmbFri2);
            this.Controls.Add(this.lblTime3);
            this.Controls.Add(this.lblPause3);
            this.Controls.Add(this.lblTime4);
            this.Controls.Add(this.cmbMon3);
            this.Controls.Add(this.cmbTue3);
            this.Controls.Add(this.cmbWed3);
            this.Controls.Add(this.cmbThu3);
            this.Controls.Add(this.cmbFri3);
            this.Controls.Add(this.lblTime5);
            this.Controls.Add(this.cmbMon4);
            this.Controls.Add(this.cmbTue4);
            this.Controls.Add(this.cmbWed4);
            this.Controls.Add(this.cmbThu4);
            this.Controls.Add(this.cmbFri4);
            this.Controls.Add(this.lblTime6);
            this.Controls.Add(this.lblPause6);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnSubjects);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnCancel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "TimetableForm";
            this.Text = "Preschool timetable";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.ComboBox cmbClass;
        private System.Windows.Forms.Label lblTeacher;
        private System.Windows.Forms.ComboBox cmbTeacher;
        private System.Windows.Forms.Label lblMon;
        private System.Windows.Forms.Label lblTue;
        private System.Windows.Forms.Label lblWed;
        private System.Windows.Forms.Label lblThu;
        private System.Windows.Forms.Label lblFri;
        private System.Windows.Forms.Label lblTime1;
        private System.Windows.Forms.ComboBox cmbMon1;
        private System.Windows.Forms.ComboBox cmbTue1;
        private System.Windows.Forms.ComboBox cmbWed1;
        private System.Windows.Forms.ComboBox cmbThu1;
        private System.Windows.Forms.ComboBox cmbFri1;
        private System.Windows.Forms.Label lblTime2;
        private System.Windows.Forms.ComboBox cmbMon2;
        private System.Windows.Forms.ComboBox cmbTue2;
        private System.Windows.Forms.ComboBox cmbWed2;
        private System.Windows.Forms.ComboBox cmbThu2;
        private System.Windows.Forms.ComboBox cmbFri2;
        private System.Windows.Forms.Label lblTime3;
        private System.Windows.Forms.Label lblPause3;
        private System.Windows.Forms.Label lblTime4;
        private System.Windows.Forms.ComboBox cmbMon3;
        private System.Windows.Forms.ComboBox cmbTue3;
        private System.Windows.Forms.ComboBox cmbWed3;
        private System.Windows.Forms.ComboBox cmbThu3;
        private System.Windows.Forms.ComboBox cmbFri3;
        private System.Windows.Forms.Label lblTime5;
        private System.Windows.Forms.ComboBox cmbMon4;
        private System.Windows.Forms.ComboBox cmbTue4;
        private System.Windows.Forms.ComboBox cmbWed4;
        private System.Windows.Forms.ComboBox cmbThu4;
        private System.Windows.Forms.ComboBox cmbFri4;
        private System.Windows.Forms.Label lblTime6;
        private System.Windows.Forms.Label lblPause6;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnSubjects;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnCancel;
    }
}
