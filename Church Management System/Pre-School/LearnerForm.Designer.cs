namespace Church_Management_System.Pre_School
{
    partial class LearnerForm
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
            this.tabs = new System.Windows.Forms.TabControl();
            this.pageChild = new System.Windows.Forms.TabPage();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblNameHint = new System.Windows.Forms.Label();
            this.lblGender = new System.Windows.Forms.Label();
            this.rbMale = new System.Windows.Forms.RadioButton();
            this.rbFemale = new System.Windows.Forms.RadioButton();
            this.lblBirth = new System.Windows.Forms.Label();
            this.dtpBirth = new System.Windows.Forms.DateTimePicker();
            this.lblNationality = new System.Windows.Forms.Label();
            this.txtNationality = new System.Windows.Forms.TextBox();
            this.lblCertificate = new System.Windows.Forms.Label();
            this.txtCertificate = new System.Windows.Forms.TextBox();
            this.lblAdmitted = new System.Windows.Forms.Label();
            this.dtpAdmitted = new System.Windows.Forms.DateTimePicker();
            this.lblTown = new System.Windows.Forms.Label();
            this.txtTown = new System.Windows.Forms.TextBox();
            this.lblMedical = new System.Windows.Forms.Label();
            this.txtMedical = new System.Windows.Forms.TextBox();
            this.picPhoto = new System.Windows.Forms.PictureBox();
            this.btnPhoto = new System.Windows.Forms.Button();
            this.pageFamily = new System.Windows.Forms.TabPage();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblMother = new System.Windows.Forms.Label();
            this.lblFather = new System.Windows.Forms.Label();
            this.lblGuardian = new System.Windows.Forms.Label();
            this.lblPersonName = new System.Windows.Forms.Label();
            this.lblPersonMobile = new System.Windows.Forms.Label();
            this.lblPersonWork = new System.Windows.Forms.Label();
            this.lblPersonAddress = new System.Windows.Forms.Label();
            this.txtMotherName = new System.Windows.Forms.TextBox();
            this.txtMotherMobile = new System.Windows.Forms.TextBox();
            this.txtMotherWork = new System.Windows.Forms.TextBox();
            this.txtMotherAddress = new System.Windows.Forms.TextBox();
            this.txtFatherName = new System.Windows.Forms.TextBox();
            this.txtFatherMobile = new System.Windows.Forms.TextBox();
            this.txtFatherWork = new System.Windows.Forms.TextBox();
            this.txtFatherAddress = new System.Windows.Forms.TextBox();
            this.txtGuardianName = new System.Windows.Forms.TextBox();
            this.txtGuardianMobile = new System.Windows.Forms.TextBox();
            this.txtGuardianWork = new System.Windows.Forms.TextBox();
            this.txtGuardianAddress = new System.Windows.Forms.TextBox();
            this.lblCollector = new System.Windows.Forms.Label();
            this.lblCollectorName = new System.Windows.Forms.Label();
            this.txtCollectorName = new System.Windows.Forms.TextBox();
            this.lblCollectorMobile = new System.Windows.Forms.Label();
            this.txtCollectorMobile = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.tabs.SuspendLayout();
            this.pageChild.SuspendLayout();
            this.pageFamily.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabs
            // 
            this.tabs.Controls.Add(this.pageChild);
            this.tabs.Controls.Add(this.pageFamily);
            this.tabs.Location = new System.Drawing.Point(12, 12);
            this.tabs.Name = "tabs";
            this.tabs.Size = new System.Drawing.Size(756, 424);
            this.tabs.TabIndex = 0;
            // 
            // pageChild
            // 
            this.pageChild.Controls.Add(this.lblName);
            this.pageChild.Controls.Add(this.txtName);
            this.pageChild.Controls.Add(this.lblNameHint);
            this.pageChild.Controls.Add(this.lblGender);
            this.pageChild.Controls.Add(this.rbMale);
            this.pageChild.Controls.Add(this.rbFemale);
            this.pageChild.Controls.Add(this.lblBirth);
            this.pageChild.Controls.Add(this.dtpBirth);
            this.pageChild.Controls.Add(this.lblNationality);
            this.pageChild.Controls.Add(this.txtNationality);
            this.pageChild.Controls.Add(this.lblCertificate);
            this.pageChild.Controls.Add(this.txtCertificate);
            this.pageChild.Controls.Add(this.lblAdmitted);
            this.pageChild.Controls.Add(this.dtpAdmitted);
            this.pageChild.Controls.Add(this.lblTown);
            this.pageChild.Controls.Add(this.txtTown);
            this.pageChild.Controls.Add(this.lblMedical);
            this.pageChild.Controls.Add(this.txtMedical);
            this.pageChild.Controls.Add(this.picPhoto);
            this.pageChild.Controls.Add(this.btnPhoto);
            this.pageChild.Text = "Child";
            this.pageChild.UseVisualStyleBackColor = true;
            this.pageChild.Location = new System.Drawing.Point(4, 26);
            this.pageChild.Name = "pageChild";
            this.pageChild.Size = new System.Drawing.Size(748, 394);
            this.pageChild.TabIndex = 1;
            // 
            // lblName
            // 
            this.lblName.Text = "Full name *";
            this.lblName.Location = new System.Drawing.Point(16, 23);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(150, 20);
            this.lblName.TabIndex = 2;
            // 
            // txtName
            // 
            this.txtName.MaxLength = 200;
            this.txtName.Location = new System.Drawing.Point(180, 20);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(310, 25);
            this.txtName.TabIndex = 3;
            // 
            // lblNameHint
            // 
            this.lblNameHint.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblNameHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblNameHint.Text = "The name stays, because class lists use it.";
            this.lblNameHint.Visible = false;
            this.lblNameHint.Location = new System.Drawing.Point(177, 47);
            this.lblNameHint.Name = "lblNameHint";
            this.lblNameHint.Size = new System.Drawing.Size(330, 18);
            this.lblNameHint.TabIndex = 4;
            // 
            // lblGender
            // 
            this.lblGender.Text = "Gender *";
            this.lblGender.Location = new System.Drawing.Point(16, 73);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(150, 20);
            this.lblGender.TabIndex = 5;
            // 
            // rbMale
            // 
            this.rbMale.Text = "Male";
            this.rbMale.Location = new System.Drawing.Point(180, 71);
            this.rbMale.Name = "rbMale";
            this.rbMale.Size = new System.Drawing.Size(80, 24);
            this.rbMale.TabIndex = 6;
            // 
            // rbFemale
            // 
            this.rbFemale.Text = "Female";
            this.rbFemale.Location = new System.Drawing.Point(270, 71);
            this.rbFemale.Name = "rbFemale";
            this.rbFemale.Size = new System.Drawing.Size(90, 24);
            this.rbFemale.TabIndex = 7;
            // 
            // lblBirth
            // 
            this.lblBirth.Text = "Date of birth *";
            this.lblBirth.Location = new System.Drawing.Point(16, 111);
            this.lblBirth.Name = "lblBirth";
            this.lblBirth.Size = new System.Drawing.Size(150, 20);
            this.lblBirth.TabIndex = 8;
            // 
            // dtpBirth
            // 
            this.dtpBirth.CustomFormat = "yyyy-MM-dd";
            this.dtpBirth.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBirth.ShowCheckBox = true;
            this.dtpBirth.Location = new System.Drawing.Point(180, 108);
            this.dtpBirth.Name = "dtpBirth";
            this.dtpBirth.Size = new System.Drawing.Size(170, 25);
            this.dtpBirth.TabIndex = 9;
            // 
            // lblNationality
            // 
            this.lblNationality.Text = "Nationality *";
            this.lblNationality.Location = new System.Drawing.Point(16, 149);
            this.lblNationality.Name = "lblNationality";
            this.lblNationality.Size = new System.Drawing.Size(150, 20);
            this.lblNationality.TabIndex = 10;
            // 
            // txtNationality
            // 
            this.txtNationality.MaxLength = 30;
            this.txtNationality.Location = new System.Drawing.Point(180, 146);
            this.txtNationality.Name = "txtNationality";
            this.txtNationality.Size = new System.Drawing.Size(310, 25);
            this.txtNationality.TabIndex = 11;
            // 
            // lblCertificate
            // 
            this.lblCertificate.Text = "Birth certificate no.";
            this.lblCertificate.Location = new System.Drawing.Point(16, 187);
            this.lblCertificate.Name = "lblCertificate";
            this.lblCertificate.Size = new System.Drawing.Size(160, 20);
            this.lblCertificate.TabIndex = 12;
            // 
            // txtCertificate
            // 
            this.txtCertificate.MaxLength = 50;
            this.txtCertificate.Location = new System.Drawing.Point(180, 184);
            this.txtCertificate.Name = "txtCertificate";
            this.txtCertificate.Size = new System.Drawing.Size(310, 25);
            this.txtCertificate.TabIndex = 13;
            // 
            // lblAdmitted
            // 
            this.lblAdmitted.Text = "Admitted *";
            this.lblAdmitted.Location = new System.Drawing.Point(16, 225);
            this.lblAdmitted.Name = "lblAdmitted";
            this.lblAdmitted.Size = new System.Drawing.Size(150, 20);
            this.lblAdmitted.TabIndex = 14;
            // 
            // dtpAdmitted
            // 
            this.dtpAdmitted.CustomFormat = "yyyy-MM-dd";
            this.dtpAdmitted.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpAdmitted.ShowCheckBox = true;
            this.dtpAdmitted.Location = new System.Drawing.Point(180, 222);
            this.dtpAdmitted.Name = "dtpAdmitted";
            this.dtpAdmitted.Size = new System.Drawing.Size(170, 25);
            this.dtpAdmitted.TabIndex = 15;
            // 
            // lblTown
            // 
            this.lblTown.Text = "Town or city *";
            this.lblTown.Location = new System.Drawing.Point(16, 263);
            this.lblTown.Name = "lblTown";
            this.lblTown.Size = new System.Drawing.Size(150, 20);
            this.lblTown.TabIndex = 16;
            // 
            // txtTown
            // 
            this.txtTown.MaxLength = 250;
            this.txtTown.Location = new System.Drawing.Point(180, 260);
            this.txtTown.Name = "txtTown";
            this.txtTown.Size = new System.Drawing.Size(310, 25);
            this.txtTown.TabIndex = 17;
            // 
            // lblMedical
            // 
            this.lblMedical.Text = "Medical information";
            this.lblMedical.Location = new System.Drawing.Point(16, 301);
            this.lblMedical.Name = "lblMedical";
            this.lblMedical.Size = new System.Drawing.Size(160, 20);
            this.lblMedical.TabIndex = 18;
            // 
            // txtMedical
            // 
            this.txtMedical.Multiline = true;
            this.txtMedical.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMedical.MaxLength = 150;
            this.txtMedical.Location = new System.Drawing.Point(180, 298);
            this.txtMedical.Name = "txtMedical";
            this.txtMedical.Size = new System.Drawing.Size(310, 76);
            this.txtMedical.TabIndex = 19;
            // 
            // picPhoto
            // 
            this.picPhoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPhoto.TabStop = false;
            this.picPhoto.Location = new System.Drawing.Point(540, 20);
            this.picPhoto.Name = "picPhoto";
            this.picPhoto.Size = new System.Drawing.Size(180, 210);
            this.picPhoto.TabIndex = 20;
            // 
            // btnPhoto
            // 
            this.btnPhoto.Text = "Choose photo";
            this.btnPhoto.UseVisualStyleBackColor = true;
            this.btnPhoto.Click += new System.EventHandler(this.btnPhoto_Click);
            this.btnPhoto.Location = new System.Drawing.Point(540, 240);
            this.btnPhoto.Name = "btnPhoto";
            this.btnPhoto.Size = new System.Drawing.Size(180, 34);
            this.btnPhoto.TabIndex = 21;
            // 
            // pageFamily
            // 
            this.pageFamily.Controls.Add(this.lblHint);
            this.pageFamily.Controls.Add(this.lblMother);
            this.pageFamily.Controls.Add(this.lblFather);
            this.pageFamily.Controls.Add(this.lblGuardian);
            this.pageFamily.Controls.Add(this.lblPersonName);
            this.pageFamily.Controls.Add(this.lblPersonMobile);
            this.pageFamily.Controls.Add(this.lblPersonWork);
            this.pageFamily.Controls.Add(this.lblPersonAddress);
            this.pageFamily.Controls.Add(this.txtMotherName);
            this.pageFamily.Controls.Add(this.txtMotherMobile);
            this.pageFamily.Controls.Add(this.txtMotherWork);
            this.pageFamily.Controls.Add(this.txtMotherAddress);
            this.pageFamily.Controls.Add(this.txtFatherName);
            this.pageFamily.Controls.Add(this.txtFatherMobile);
            this.pageFamily.Controls.Add(this.txtFatherWork);
            this.pageFamily.Controls.Add(this.txtFatherAddress);
            this.pageFamily.Controls.Add(this.txtGuardianName);
            this.pageFamily.Controls.Add(this.txtGuardianMobile);
            this.pageFamily.Controls.Add(this.txtGuardianWork);
            this.pageFamily.Controls.Add(this.txtGuardianAddress);
            this.pageFamily.Controls.Add(this.lblCollector);
            this.pageFamily.Controls.Add(this.lblCollectorName);
            this.pageFamily.Controls.Add(this.txtCollectorName);
            this.pageFamily.Controls.Add(this.lblCollectorMobile);
            this.pageFamily.Controls.Add(this.txtCollectorMobile);
            this.pageFamily.Text = "Parents and guardians";
            this.pageFamily.UseVisualStyleBackColor = true;
            this.pageFamily.Location = new System.Drawing.Point(4, 26);
            this.pageFamily.Name = "pageFamily";
            this.pageFamily.Size = new System.Drawing.Size(748, 394);
            this.pageFamily.TabIndex = 22;
            // 
            // lblHint
            // 
            this.lblHint.Text = "Fill in the name and a phone number of at least one parent or guardian.";
            this.lblHint.Location = new System.Drawing.Point(16, 14);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(710, 20);
            this.lblHint.TabIndex = 23;
            // 
            // lblMother
            // 
            this.lblMother.Text = "Mother";
            this.lblMother.Location = new System.Drawing.Point(130, 48);
            this.lblMother.Name = "lblMother";
            this.lblMother.Size = new System.Drawing.Size(190, 20);
            this.lblMother.TabIndex = 24;
            // 
            // lblFather
            // 
            this.lblFather.Text = "Father";
            this.lblFather.Location = new System.Drawing.Point(332, 48);
            this.lblFather.Name = "lblFather";
            this.lblFather.Size = new System.Drawing.Size(190, 20);
            this.lblFather.TabIndex = 25;
            // 
            // lblGuardian
            // 
            this.lblGuardian.Text = "Guardian";
            this.lblGuardian.Location = new System.Drawing.Point(534, 48);
            this.lblGuardian.Name = "lblGuardian";
            this.lblGuardian.Size = new System.Drawing.Size(190, 20);
            this.lblGuardian.TabIndex = 26;
            // 
            // lblPersonName
            // 
            this.lblPersonName.Text = "Name";
            this.lblPersonName.Location = new System.Drawing.Point(16, 75);
            this.lblPersonName.Name = "lblPersonName";
            this.lblPersonName.Size = new System.Drawing.Size(110, 20);
            this.lblPersonName.TabIndex = 27;
            // 
            // lblPersonMobile
            // 
            this.lblPersonMobile.Text = "Mobile";
            this.lblPersonMobile.Location = new System.Drawing.Point(16, 113);
            this.lblPersonMobile.Name = "lblPersonMobile";
            this.lblPersonMobile.Size = new System.Drawing.Size(110, 20);
            this.lblPersonMobile.TabIndex = 28;
            // 
            // lblPersonWork
            // 
            this.lblPersonWork.Text = "Work phone";
            this.lblPersonWork.Location = new System.Drawing.Point(16, 151);
            this.lblPersonWork.Name = "lblPersonWork";
            this.lblPersonWork.Size = new System.Drawing.Size(110, 20);
            this.lblPersonWork.TabIndex = 29;
            // 
            // lblPersonAddress
            // 
            this.lblPersonAddress.Text = "Address";
            this.lblPersonAddress.Location = new System.Drawing.Point(16, 189);
            this.lblPersonAddress.Name = "lblPersonAddress";
            this.lblPersonAddress.Size = new System.Drawing.Size(110, 20);
            this.lblPersonAddress.TabIndex = 30;
            // 
            // txtMotherName
            // 
            this.txtMotherName.MaxLength = 200;
            this.txtMotherName.Location = new System.Drawing.Point(130, 72);
            this.txtMotherName.Name = "txtMotherName";
            this.txtMotherName.Size = new System.Drawing.Size(190, 25);
            this.txtMotherName.TabIndex = 31;
            // 
            // txtMotherMobile
            // 
            this.txtMotherMobile.MaxLength = 20;
            this.txtMotherMobile.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Phone_KeyPress);
            this.txtMotherMobile.Location = new System.Drawing.Point(130, 110);
            this.txtMotherMobile.Name = "txtMotherMobile";
            this.txtMotherMobile.Size = new System.Drawing.Size(190, 25);
            this.txtMotherMobile.TabIndex = 32;
            // 
            // txtMotherWork
            // 
            this.txtMotherWork.MaxLength = 20;
            this.txtMotherWork.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Phone_KeyPress);
            this.txtMotherWork.Location = new System.Drawing.Point(130, 148);
            this.txtMotherWork.Name = "txtMotherWork";
            this.txtMotherWork.Size = new System.Drawing.Size(190, 25);
            this.txtMotherWork.TabIndex = 33;
            // 
            // txtMotherAddress
            // 
            this.txtMotherAddress.Multiline = true;
            this.txtMotherAddress.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMotherAddress.MaxLength = 250;
            this.txtMotherAddress.Location = new System.Drawing.Point(130, 186);
            this.txtMotherAddress.Name = "txtMotherAddress";
            this.txtMotherAddress.Size = new System.Drawing.Size(190, 76);
            this.txtMotherAddress.TabIndex = 34;
            // 
            // txtFatherName
            // 
            this.txtFatherName.MaxLength = 200;
            this.txtFatherName.Location = new System.Drawing.Point(332, 72);
            this.txtFatherName.Name = "txtFatherName";
            this.txtFatherName.Size = new System.Drawing.Size(190, 25);
            this.txtFatherName.TabIndex = 35;
            // 
            // txtFatherMobile
            // 
            this.txtFatherMobile.MaxLength = 20;
            this.txtFatherMobile.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Phone_KeyPress);
            this.txtFatherMobile.Location = new System.Drawing.Point(332, 110);
            this.txtFatherMobile.Name = "txtFatherMobile";
            this.txtFatherMobile.Size = new System.Drawing.Size(190, 25);
            this.txtFatherMobile.TabIndex = 36;
            // 
            // txtFatherWork
            // 
            this.txtFatherWork.MaxLength = 20;
            this.txtFatherWork.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Phone_KeyPress);
            this.txtFatherWork.Location = new System.Drawing.Point(332, 148);
            this.txtFatherWork.Name = "txtFatherWork";
            this.txtFatherWork.Size = new System.Drawing.Size(190, 25);
            this.txtFatherWork.TabIndex = 37;
            // 
            // txtFatherAddress
            // 
            this.txtFatherAddress.Multiline = true;
            this.txtFatherAddress.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtFatherAddress.MaxLength = 250;
            this.txtFatherAddress.Location = new System.Drawing.Point(332, 186);
            this.txtFatherAddress.Name = "txtFatherAddress";
            this.txtFatherAddress.Size = new System.Drawing.Size(190, 76);
            this.txtFatherAddress.TabIndex = 38;
            // 
            // txtGuardianName
            // 
            this.txtGuardianName.MaxLength = 200;
            this.txtGuardianName.Location = new System.Drawing.Point(534, 72);
            this.txtGuardianName.Name = "txtGuardianName";
            this.txtGuardianName.Size = new System.Drawing.Size(190, 25);
            this.txtGuardianName.TabIndex = 39;
            // 
            // txtGuardianMobile
            // 
            this.txtGuardianMobile.MaxLength = 20;
            this.txtGuardianMobile.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Phone_KeyPress);
            this.txtGuardianMobile.Location = new System.Drawing.Point(534, 110);
            this.txtGuardianMobile.Name = "txtGuardianMobile";
            this.txtGuardianMobile.Size = new System.Drawing.Size(190, 25);
            this.txtGuardianMobile.TabIndex = 40;
            // 
            // txtGuardianWork
            // 
            this.txtGuardianWork.MaxLength = 20;
            this.txtGuardianWork.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Phone_KeyPress);
            this.txtGuardianWork.Location = new System.Drawing.Point(534, 148);
            this.txtGuardianWork.Name = "txtGuardianWork";
            this.txtGuardianWork.Size = new System.Drawing.Size(190, 25);
            this.txtGuardianWork.TabIndex = 41;
            // 
            // txtGuardianAddress
            // 
            this.txtGuardianAddress.Multiline = true;
            this.txtGuardianAddress.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtGuardianAddress.MaxLength = 250;
            this.txtGuardianAddress.Location = new System.Drawing.Point(534, 186);
            this.txtGuardianAddress.Name = "txtGuardianAddress";
            this.txtGuardianAddress.Size = new System.Drawing.Size(190, 76);
            this.txtGuardianAddress.TabIndex = 42;
            // 
            // lblCollector
            // 
            this.lblCollector.Text = "Someone else who may collect the child";
            this.lblCollector.Location = new System.Drawing.Point(16, 292);
            this.lblCollector.Name = "lblCollector";
            this.lblCollector.Size = new System.Drawing.Size(500, 20);
            this.lblCollector.TabIndex = 43;
            // 
            // lblCollectorName
            // 
            this.lblCollectorName.Text = "Name";
            this.lblCollectorName.Location = new System.Drawing.Point(16, 323);
            this.lblCollectorName.Name = "lblCollectorName";
            this.lblCollectorName.Size = new System.Drawing.Size(110, 20);
            this.lblCollectorName.TabIndex = 44;
            // 
            // txtCollectorName
            // 
            this.txtCollectorName.MaxLength = 200;
            this.txtCollectorName.Location = new System.Drawing.Point(130, 320);
            this.txtCollectorName.Name = "txtCollectorName";
            this.txtCollectorName.Size = new System.Drawing.Size(190, 25);
            this.txtCollectorName.TabIndex = 45;
            // 
            // lblCollectorMobile
            // 
            this.lblCollectorMobile.Text = "Mobile";
            this.lblCollectorMobile.Location = new System.Drawing.Point(332, 323);
            this.lblCollectorMobile.Name = "lblCollectorMobile";
            this.lblCollectorMobile.Size = new System.Drawing.Size(60, 20);
            this.lblCollectorMobile.TabIndex = 46;
            // 
            // txtCollectorMobile
            // 
            this.txtCollectorMobile.MaxLength = 20;
            this.txtCollectorMobile.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Phone_KeyPress);
            this.txtCollectorMobile.Location = new System.Drawing.Point(394, 320);
            this.txtCollectorMobile.Name = "txtCollectorMobile";
            this.txtCollectorMobile.Size = new System.Drawing.Size(130, 25);
            this.txtCollectorMobile.TabIndex = 47;
            // 
            // btnSave
            // 
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnSave.Location = new System.Drawing.Point(538, 452);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 34);
            this.btnSave.TabIndex = 48;
            // 
            // btnCancel
            // 
            this.btnCancel.Text = "Close";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(658, 452);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 34);
            this.btnCancel.TabIndex = 49;
            // 
            // LearnerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(780, 500);
            this.Controls.Add(this.tabs);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "LearnerForm";
            this.ShowIcon = false;
            this.Text = "New admission";
            this.tabs.ResumeLayout(false);
            this.pageChild.ResumeLayout(false);
            this.pageChild.PerformLayout();
            this.pageFamily.ResumeLayout(false);
            this.pageFamily.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage pageChild;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblNameHint;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.RadioButton rbMale;
        private System.Windows.Forms.RadioButton rbFemale;
        private System.Windows.Forms.Label lblBirth;
        private System.Windows.Forms.DateTimePicker dtpBirth;
        private System.Windows.Forms.Label lblNationality;
        private System.Windows.Forms.TextBox txtNationality;
        private System.Windows.Forms.Label lblCertificate;
        private System.Windows.Forms.TextBox txtCertificate;
        private System.Windows.Forms.Label lblAdmitted;
        private System.Windows.Forms.DateTimePicker dtpAdmitted;
        private System.Windows.Forms.Label lblTown;
        private System.Windows.Forms.TextBox txtTown;
        private System.Windows.Forms.Label lblMedical;
        private System.Windows.Forms.TextBox txtMedical;
        private System.Windows.Forms.PictureBox picPhoto;
        private System.Windows.Forms.Button btnPhoto;
        private System.Windows.Forms.TabPage pageFamily;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblMother;
        private System.Windows.Forms.Label lblFather;
        private System.Windows.Forms.Label lblGuardian;
        private System.Windows.Forms.Label lblPersonName;
        private System.Windows.Forms.Label lblPersonMobile;
        private System.Windows.Forms.Label lblPersonWork;
        private System.Windows.Forms.Label lblPersonAddress;
        private System.Windows.Forms.TextBox txtMotherName;
        private System.Windows.Forms.TextBox txtMotherMobile;
        private System.Windows.Forms.TextBox txtMotherWork;
        private System.Windows.Forms.TextBox txtMotherAddress;
        private System.Windows.Forms.TextBox txtFatherName;
        private System.Windows.Forms.TextBox txtFatherMobile;
        private System.Windows.Forms.TextBox txtFatherWork;
        private System.Windows.Forms.TextBox txtFatherAddress;
        private System.Windows.Forms.TextBox txtGuardianName;
        private System.Windows.Forms.TextBox txtGuardianMobile;
        private System.Windows.Forms.TextBox txtGuardianWork;
        private System.Windows.Forms.TextBox txtGuardianAddress;
        private System.Windows.Forms.Label lblCollector;
        private System.Windows.Forms.Label lblCollectorName;
        private System.Windows.Forms.TextBox txtCollectorName;
        private System.Windows.Forms.Label lblCollectorMobile;
        private System.Windows.Forms.TextBox txtCollectorMobile;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
