namespace Church_Management_System.Pre_School
{
    partial class PreschoolTeacherForm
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
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblNameHint = new System.Windows.Forms.Label();
            this.lblGender = new System.Windows.Forms.Label();
            this.rbMale = new System.Windows.Forms.RadioButton();
            this.rbFemale = new System.Windows.Forms.RadioButton();
            this.lblBirth = new System.Windows.Forms.Label();
            this.dtpBirth = new System.Windows.Forms.DateTimePicker();
            this.lblNational = new System.Windows.Forms.Label();
            this.txtNational = new System.Windows.Forms.TextBox();
            this.lblMobile = new System.Windows.Forms.Label();
            this.txtMobile = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblSubjects = new System.Windows.Forms.Label();
            this.txtSubjects = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblName
            // 
            this.lblName.Text = "Full name *";
            this.lblName.Location = new System.Drawing.Point(20, 23);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(140, 20);
            this.lblName.TabIndex = 0;
            // 
            // txtName
            // 
            this.txtName.MaxLength = 80;
            this.txtName.Location = new System.Drawing.Point(170, 20);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(310, 25);
            this.txtName.TabIndex = 1;
            // 
            // lblNameHint
            // 
            this.lblNameHint.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblNameHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblNameHint.Text = "The name stays, because classes and timetables use it.";
            this.lblNameHint.Visible = false;
            this.lblNameHint.Location = new System.Drawing.Point(167, 47);
            this.lblNameHint.Name = "lblNameHint";
            this.lblNameHint.Size = new System.Drawing.Size(330, 18);
            this.lblNameHint.TabIndex = 2;
            // 
            // lblGender
            // 
            this.lblGender.Text = "Gender *";
            this.lblGender.Location = new System.Drawing.Point(20, 73);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(140, 20);
            this.lblGender.TabIndex = 3;
            // 
            // rbMale
            // 
            this.rbMale.Text = "Male";
            this.rbMale.Location = new System.Drawing.Point(170, 71);
            this.rbMale.Name = "rbMale";
            this.rbMale.Size = new System.Drawing.Size(80, 24);
            this.rbMale.TabIndex = 4;
            // 
            // rbFemale
            // 
            this.rbFemale.Text = "Female";
            this.rbFemale.Location = new System.Drawing.Point(260, 71);
            this.rbFemale.Name = "rbFemale";
            this.rbFemale.Size = new System.Drawing.Size(90, 24);
            this.rbFemale.TabIndex = 5;
            // 
            // lblBirth
            // 
            this.lblBirth.Text = "Date of birth";
            this.lblBirth.Location = new System.Drawing.Point(20, 111);
            this.lblBirth.Name = "lblBirth";
            this.lblBirth.Size = new System.Drawing.Size(140, 20);
            this.lblBirth.TabIndex = 6;
            // 
            // dtpBirth
            // 
            this.dtpBirth.CustomFormat = "yyyy-MM-dd";
            this.dtpBirth.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBirth.ShowCheckBox = true;
            this.dtpBirth.Location = new System.Drawing.Point(170, 108);
            this.dtpBirth.Name = "dtpBirth";
            this.dtpBirth.Size = new System.Drawing.Size(170, 25);
            this.dtpBirth.TabIndex = 7;
            // 
            // lblNational
            // 
            this.lblNational.Text = "National ID *";
            this.lblNational.Location = new System.Drawing.Point(20, 149);
            this.lblNational.Name = "lblNational";
            this.lblNational.Size = new System.Drawing.Size(140, 20);
            this.lblNational.TabIndex = 8;
            // 
            // txtNational
            // 
            this.txtNational.MaxLength = 20;
            this.txtNational.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.National_KeyPress);
            this.txtNational.Location = new System.Drawing.Point(170, 146);
            this.txtNational.Name = "txtNational";
            this.txtNational.Size = new System.Drawing.Size(310, 25);
            this.txtNational.TabIndex = 9;
            // 
            // lblMobile
            // 
            this.lblMobile.Text = "Mobile number *";
            this.lblMobile.Location = new System.Drawing.Point(20, 187);
            this.lblMobile.Name = "lblMobile";
            this.lblMobile.Size = new System.Drawing.Size(140, 20);
            this.lblMobile.TabIndex = 10;
            // 
            // txtMobile
            // 
            this.txtMobile.MaxLength = 20;
            this.txtMobile.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Phone_KeyPress);
            this.txtMobile.Location = new System.Drawing.Point(170, 184);
            this.txtMobile.Name = "txtMobile";
            this.txtMobile.Size = new System.Drawing.Size(310, 25);
            this.txtMobile.TabIndex = 11;
            // 
            // lblEmail
            // 
            this.lblEmail.Text = "Email";
            this.lblEmail.Location = new System.Drawing.Point(20, 225);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(140, 20);
            this.lblEmail.TabIndex = 12;
            // 
            // txtEmail
            // 
            this.txtEmail.MaxLength = 250;
            this.txtEmail.Location = new System.Drawing.Point(170, 222);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(310, 25);
            this.txtEmail.TabIndex = 13;
            // 
            // lblSubjects
            // 
            this.lblSubjects.Text = "Subjects *";
            this.lblSubjects.Location = new System.Drawing.Point(20, 263);
            this.lblSubjects.Name = "lblSubjects";
            this.lblSubjects.Size = new System.Drawing.Size(140, 20);
            this.lblSubjects.TabIndex = 14;
            // 
            // txtSubjects
            // 
            this.txtSubjects.MaxLength = 250;
            this.txtSubjects.Location = new System.Drawing.Point(170, 260);
            this.txtSubjects.Name = "txtSubjects";
            this.txtSubjects.Size = new System.Drawing.Size(310, 25);
            this.txtSubjects.TabIndex = 15;
            // 
            // lblAddress
            // 
            this.lblAddress.Text = "Address *";
            this.lblAddress.Location = new System.Drawing.Point(20, 301);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(140, 20);
            this.lblAddress.TabIndex = 16;
            // 
            // txtAddress
            // 
            this.txtAddress.Multiline = true;
            this.txtAddress.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAddress.MaxLength = 300;
            this.txtAddress.Location = new System.Drawing.Point(170, 298);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(310, 60);
            this.txtAddress.TabIndex = 17;
            // 
            // btnSave
            // 
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnSave.Location = new System.Drawing.Point(250, 380);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 34);
            this.btnSave.TabIndex = 18;
            // 
            // btnCancel
            // 
            this.btnCancel.Text = "Close";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(370, 380);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 34);
            this.btnCancel.TabIndex = 19;
            // 
            // PreschoolTeacherForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(500, 430);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblNameHint);
            this.Controls.Add(this.lblGender);
            this.Controls.Add(this.rbMale);
            this.Controls.Add(this.rbFemale);
            this.Controls.Add(this.lblBirth);
            this.Controls.Add(this.dtpBirth);
            this.Controls.Add(this.lblNational);
            this.Controls.Add(this.txtNational);
            this.Controls.Add(this.lblMobile);
            this.Controls.Add(this.txtMobile);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblSubjects);
            this.Controls.Add(this.txtSubjects);
            this.Controls.Add(this.lblAddress);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "PreschoolTeacherForm";
            this.ShowIcon = false;
            this.Text = "Add preschool teacher";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblNameHint;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.RadioButton rbMale;
        private System.Windows.Forms.RadioButton rbFemale;
        private System.Windows.Forms.Label lblBirth;
        private System.Windows.Forms.DateTimePicker dtpBirth;
        private System.Windows.Forms.Label lblNational;
        private System.Windows.Forms.TextBox txtNational;
        private System.Windows.Forms.Label lblMobile;
        private System.Windows.Forms.TextBox txtMobile;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblSubjects;
        private System.Windows.Forms.TextBox txtSubjects;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
