namespace Church_Management_System.ChurchMemberFiles
{
    partial class MemberForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.picPhoto = new System.Windows.Forms.PictureBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblNameHint = new System.Windows.Forms.Label();
            this.lblGender = new System.Windows.Forms.Label();
            this.rbMale = new System.Windows.Forms.RadioButton();
            this.rbFemale = new System.Windows.Forms.RadioButton();
            this.lblBirth = new System.Windows.Forms.Label();
            this.dtpBirth = new System.Windows.Forms.DateTimePicker();
            this.lblJoined = new System.Windows.Forms.Label();
            this.dtpJoined = new System.Windows.Forms.DateTimePicker();
            this.lblMobile = new System.Windows.Forms.Label();
            this.txtMobile = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblGroup = new System.Windows.Forms.Label();
            this.cmbGroup = new System.Windows.Forms.ComboBox();
            this.lblMarital = new System.Windows.Forms.Label();
            this.cmbMarital = new System.Windows.Forms.ComboBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.btnPhoto = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // picPhoto
            // 
            this.picPhoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPhoto.TabStop = false;
            this.picPhoto.Location = new System.Drawing.Point(530, 24);
            this.picPhoto.Name = "picPhoto";
            this.picPhoto.Size = new System.Drawing.Size(170, 200);
            this.picPhoto.TabIndex = 0;
            // 
            // lblName
            // 
            this.lblName.Text = "Full name *";
            this.lblName.Location = new System.Drawing.Point(20, 27);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(165, 20);
            this.lblName.TabIndex = 1;
            // 
            // txtName
            // 
            this.txtName.MaxLength = 50;
            this.txtName.Location = new System.Drawing.Point(190, 24);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(300, 25);
            this.txtName.TabIndex = 2;
            // 
            // lblNameHint
            // 
            this.lblNameHint.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblNameHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblNameHint.Text = "The name stays, because other records use it.";
            this.lblNameHint.Visible = false;
            this.lblNameHint.Location = new System.Drawing.Point(187, 51);
            this.lblNameHint.Name = "lblNameHint";
            this.lblNameHint.Size = new System.Drawing.Size(320, 18);
            this.lblNameHint.TabIndex = 3;
            // 
            // lblGender
            // 
            this.lblGender.Text = "Gender";
            this.lblGender.Location = new System.Drawing.Point(20, 81);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(165, 20);
            this.lblGender.TabIndex = 4;
            // 
            // rbMale
            // 
            this.rbMale.Text = "Male";
            this.rbMale.Location = new System.Drawing.Point(190, 79);
            this.rbMale.Name = "rbMale";
            this.rbMale.Size = new System.Drawing.Size(80, 24);
            this.rbMale.TabIndex = 5;
            // 
            // rbFemale
            // 
            this.rbFemale.Text = "Female";
            this.rbFemale.Location = new System.Drawing.Point(280, 79);
            this.rbFemale.Name = "rbFemale";
            this.rbFemale.Size = new System.Drawing.Size(90, 24);
            this.rbFemale.TabIndex = 6;
            // 
            // lblBirth
            // 
            this.lblBirth.Text = "Date of birth *";
            this.lblBirth.Location = new System.Drawing.Point(20, 119);
            this.lblBirth.Name = "lblBirth";
            this.lblBirth.Size = new System.Drawing.Size(165, 20);
            this.lblBirth.TabIndex = 7;
            // 
            // dtpBirth
            // 
            this.dtpBirth.CustomFormat = "yyyy-MM-dd";
            this.dtpBirth.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBirth.ShowCheckBox = true;
            this.dtpBirth.Location = new System.Drawing.Point(190, 116);
            this.dtpBirth.Name = "dtpBirth";
            this.dtpBirth.Size = new System.Drawing.Size(170, 25);
            this.dtpBirth.TabIndex = 8;
            // 
            // lblJoined
            // 
            this.lblJoined.Text = "Joined *";
            this.lblJoined.Location = new System.Drawing.Point(20, 157);
            this.lblJoined.Name = "lblJoined";
            this.lblJoined.Size = new System.Drawing.Size(165, 20);
            this.lblJoined.TabIndex = 9;
            // 
            // dtpJoined
            // 
            this.dtpJoined.CustomFormat = "yyyy-MM-dd";
            this.dtpJoined.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpJoined.ShowCheckBox = true;
            this.dtpJoined.Location = new System.Drawing.Point(190, 154);
            this.dtpJoined.Name = "dtpJoined";
            this.dtpJoined.Size = new System.Drawing.Size(170, 25);
            this.dtpJoined.TabIndex = 10;
            // 
            // lblMobile
            // 
            this.lblMobile.Text = "Mobile *";
            this.lblMobile.Location = new System.Drawing.Point(20, 195);
            this.lblMobile.Name = "lblMobile";
            this.lblMobile.Size = new System.Drawing.Size(165, 20);
            this.lblMobile.TabIndex = 11;
            // 
            // txtMobile
            // 
            this.txtMobile.MaxLength = 20;
            this.txtMobile.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMobile_KeyPress);
            this.txtMobile.Location = new System.Drawing.Point(190, 192);
            this.txtMobile.Name = "txtMobile";
            this.txtMobile.Size = new System.Drawing.Size(300, 25);
            this.txtMobile.TabIndex = 12;
            // 
            // lblEmail
            // 
            this.lblEmail.Text = "Email";
            this.lblEmail.Location = new System.Drawing.Point(20, 233);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(165, 20);
            this.lblEmail.TabIndex = 13;
            // 
            // txtEmail
            // 
            this.txtEmail.MaxLength = 50;
            this.txtEmail.Location = new System.Drawing.Point(190, 230);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(300, 25);
            this.txtEmail.TabIndex = 14;
            // 
            // lblGroup
            // 
            this.lblGroup.Text = "Group *";
            this.lblGroup.Location = new System.Drawing.Point(20, 271);
            this.lblGroup.Name = "lblGroup";
            this.lblGroup.Size = new System.Drawing.Size(165, 20);
            this.lblGroup.TabIndex = 15;
            // 
            // cmbGroup
            // 
            this.cmbGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGroup.Location = new System.Drawing.Point(190, 268);
            this.cmbGroup.Name = "cmbGroup";
            this.cmbGroup.Size = new System.Drawing.Size(300, 25);
            this.cmbGroup.TabIndex = 16;
            // 
            // lblMarital
            // 
            this.lblMarital.Text = "Marital status *";
            this.lblMarital.Location = new System.Drawing.Point(20, 309);
            this.lblMarital.Name = "lblMarital";
            this.lblMarital.Size = new System.Drawing.Size(165, 20);
            this.lblMarital.TabIndex = 17;
            // 
            // cmbMarital
            // 
            this.cmbMarital.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMarital.Items.AddRange(new object[] {"Single", "Married"});
            this.cmbMarital.Location = new System.Drawing.Point(190, 306);
            this.cmbMarital.Name = "cmbMarital";
            this.cmbMarital.Size = new System.Drawing.Size(300, 25);
            this.cmbMarital.TabIndex = 18;
            // 
            // lblAddress
            // 
            this.lblAddress.Text = "Address *";
            this.lblAddress.Location = new System.Drawing.Point(20, 347);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(165, 20);
            this.lblAddress.TabIndex = 19;
            // 
            // txtAddress
            // 
            this.txtAddress.MaxLength = 250;
            this.txtAddress.Multiline = true;
            this.txtAddress.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAddress.Location = new System.Drawing.Point(190, 344);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(300, 64);
            this.txtAddress.TabIndex = 20;
            // 
            // btnPhoto
            // 
            this.btnPhoto.Text = "Choose photo";
            this.btnPhoto.UseVisualStyleBackColor = true;
            this.btnPhoto.Click += new System.EventHandler(this.btnPhoto_Click);
            this.btnPhoto.Location = new System.Drawing.Point(530, 234);
            this.btnPhoto.Name = "btnPhoto";
            this.btnPhoto.Size = new System.Drawing.Size(170, 34);
            this.btnPhoto.TabIndex = 21;
            // 
            // btnSave
            // 
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnSave.Location = new System.Drawing.Point(470, 430);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 34);
            this.btnSave.TabIndex = 22;
            // 
            // btnCancel
            // 
            this.btnCancel.Text = "Close";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(590, 430);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 34);
            this.btnCancel.TabIndex = 23;
            // 
            // MemberForm
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(720, 484);
            this.Controls.Add(this.picPhoto);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblNameHint);
            this.Controls.Add(this.lblGender);
            this.Controls.Add(this.rbMale);
            this.Controls.Add(this.rbFemale);
            this.Controls.Add(this.lblBirth);
            this.Controls.Add(this.dtpBirth);
            this.Controls.Add(this.lblJoined);
            this.Controls.Add(this.dtpJoined);
            this.Controls.Add(this.lblMobile);
            this.Controls.Add(this.txtMobile);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblGroup);
            this.Controls.Add(this.cmbGroup);
            this.Controls.Add(this.lblMarital);
            this.Controls.Add(this.cmbMarital);
            this.Controls.Add(this.lblAddress);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.btnPhoto);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MemberForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add member";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox picPhoto;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblNameHint;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.RadioButton rbMale;
        private System.Windows.Forms.RadioButton rbFemale;
        private System.Windows.Forms.Label lblBirth;
        private System.Windows.Forms.DateTimePicker dtpBirth;
        private System.Windows.Forms.Label lblJoined;
        private System.Windows.Forms.DateTimePicker dtpJoined;
        private System.Windows.Forms.Label lblMobile;
        private System.Windows.Forms.TextBox txtMobile;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblGroup;
        private System.Windows.Forms.ComboBox cmbGroup;
        private System.Windows.Forms.Label lblMarital;
        private System.Windows.Forms.ComboBox cmbMarital;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Button btnPhoto;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
