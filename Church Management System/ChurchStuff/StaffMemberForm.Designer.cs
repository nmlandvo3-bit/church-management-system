namespace Church_Management_System.ChurchStuff
{
    partial class StaffMemberForm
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
            this.lblMobile = new System.Windows.Forms.Label();
            this.txtMobile = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.btnMember = new System.Windows.Forms.Button();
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
            this.txtName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtName.MaxLength = 250;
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
            this.lblGender.Text = "Gender *";
            this.lblGender.Location = new System.Drawing.Point(20, 103);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(165, 20);
            this.lblGender.TabIndex = 4;
            // 
            // rbMale
            // 
            this.rbMale.Text = "Male";
            this.rbMale.Location = new System.Drawing.Point(190, 101);
            this.rbMale.Name = "rbMale";
            this.rbMale.Size = new System.Drawing.Size(80, 24);
            this.rbMale.TabIndex = 5;
            // 
            // rbFemale
            // 
            this.rbFemale.Text = "Female";
            this.rbFemale.Location = new System.Drawing.Point(280, 101);
            this.rbFemale.Name = "rbFemale";
            this.rbFemale.Size = new System.Drawing.Size(90, 24);
            this.rbFemale.TabIndex = 6;
            // 
            // lblBirth
            // 
            this.lblBirth.Text = "Date of birth";
            this.lblBirth.Location = new System.Drawing.Point(20, 141);
            this.lblBirth.Name = "lblBirth";
            this.lblBirth.Size = new System.Drawing.Size(165, 20);
            this.lblBirth.TabIndex = 7;
            // 
            // dtpBirth
            // 
            this.dtpBirth.CustomFormat = "yyyy-MM-dd";
            this.dtpBirth.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBirth.ShowCheckBox = true;
            this.dtpBirth.Location = new System.Drawing.Point(190, 138);
            this.dtpBirth.Name = "dtpBirth";
            this.dtpBirth.Size = new System.Drawing.Size(170, 25);
            this.dtpBirth.TabIndex = 8;
            // 
            // lblMobile
            // 
            this.lblMobile.Text = "Mobile *";
            this.lblMobile.Location = new System.Drawing.Point(20, 179);
            this.lblMobile.Name = "lblMobile";
            this.lblMobile.Size = new System.Drawing.Size(165, 20);
            this.lblMobile.TabIndex = 11;
            // 
            // txtMobile
            // 
            this.txtMobile.MaxLength = 20;
            this.txtMobile.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMobile_KeyPress);
            this.txtMobile.Location = new System.Drawing.Point(190, 176);
            this.txtMobile.Name = "txtMobile";
            this.txtMobile.Size = new System.Drawing.Size(300, 25);
            this.txtMobile.TabIndex = 12;
            // 
            // lblEmail
            // 
            this.lblEmail.Text = "Email";
            this.lblEmail.Location = new System.Drawing.Point(20, 217);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(165, 20);
            this.lblEmail.TabIndex = 13;
            // 
            // txtEmail
            // 
            this.txtEmail.MaxLength = 250;
            this.txtEmail.Location = new System.Drawing.Point(190, 214);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(300, 25);
            this.txtEmail.TabIndex = 14;
            // 
            // lblRole
            // 
            this.lblRole.Text = "Role *";
            this.lblRole.Location = new System.Drawing.Point(20, 255);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(165, 20);
            this.lblRole.TabIndex = 15;
            // 
            // cmbRole
            // 
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.Location = new System.Drawing.Point(190, 252);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(300, 25);
            this.cmbRole.TabIndex = 16;
            // 
            // lblAddress
            // 
            this.lblAddress.Text = "Address *";
            this.lblAddress.Location = new System.Drawing.Point(20, 293);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(165, 20);
            this.lblAddress.TabIndex = 19;
            // 
            // txtAddress
            // 
            this.txtAddress.MaxLength = 300;
            this.txtAddress.Multiline = true;
            this.txtAddress.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAddress.Location = new System.Drawing.Point(190, 290);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(300, 64);
            this.txtAddress.TabIndex = 20;
            // 
            // btnMember
            // 
            this.btnMember.Text = "Use the member's details";
            this.btnMember.UseVisualStyleBackColor = true;
            this.btnMember.Click += new System.EventHandler(this.btnMember_Click);
            this.btnMember.Location = new System.Drawing.Point(190, 56);
            this.btnMember.Name = "btnMember";
            this.btnMember.Size = new System.Drawing.Size(300, 32);
            this.btnMember.TabIndex = 3;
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
            this.btnSave.Location = new System.Drawing.Point(470, 378);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 34);
            this.btnSave.TabIndex = 22;
            // 
            // btnCancel
            // 
            this.btnCancel.Text = "Close";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(590, 378);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 34);
            this.btnCancel.TabIndex = 23;
            // 
            // StaffMemberForm
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(720, 432);
            this.Controls.Add(this.picPhoto);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblNameHint);
            this.Controls.Add(this.lblGender);
            this.Controls.Add(this.rbMale);
            this.Controls.Add(this.rbFemale);
            this.Controls.Add(this.lblBirth);
            this.Controls.Add(this.dtpBirth);
            this.Controls.Add(this.lblMobile);
            this.Controls.Add(this.txtMobile);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblRole);
            this.Controls.Add(this.cmbRole);
            this.Controls.Add(this.lblAddress);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.btnMember);
            this.Controls.Add(this.btnPhoto);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "StaffMemberForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add staff member";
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
        private System.Windows.Forms.Label lblMobile;
        private System.Windows.Forms.TextBox txtMobile;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Button btnMember;
        private System.Windows.Forms.Button btnPhoto;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
