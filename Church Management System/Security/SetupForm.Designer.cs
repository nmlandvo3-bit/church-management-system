namespace Church_Management_System.Security
{
    partial class SetupForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblHelp = new System.Windows.Forms.Label();
            this.lblChurch = new System.Windows.Forms.Label();
            this.txtChurch = new System.Windows.Forms.TextBox();
            this.lblUser = new System.Windows.Forms.Label();
            this.txtUser = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblRepeat = new System.Windows.Forms.Label();
            this.txtRepeat = new System.Windows.Forms.TextBox();
            this.lblRule = new System.Windows.Forms.Label();
            this.chkExamples = new System.Windows.Forms.CheckBox();
            this.lblWarning = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Text = "Welcome";
            this.lblTitle.Location = new System.Drawing.Point(20, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(460, 30);
            this.lblTitle.TabIndex = 0;
            // 
            // lblHelp
            // 
            this.lblHelp.Text = "This computer has no church database yet. Fill this in once to create one. You become the first System Administrator.";
            this.lblHelp.Location = new System.Drawing.Point(20, 52);
            this.lblHelp.Name = "lblHelp";
            this.lblHelp.Size = new System.Drawing.Size(460, 42);
            this.lblHelp.TabIndex = 1;
            // 
            // lblChurch
            // 
            this.lblChurch.Text = "Name of the church";
            this.lblChurch.Location = new System.Drawing.Point(20, 109);
            this.lblChurch.Name = "lblChurch";
            this.lblChurch.Size = new System.Drawing.Size(140, 20);
            this.lblChurch.TabIndex = 2;
            // 
            // txtChurch
            // 
            this.txtChurch.MaxLength = 100;
            this.txtChurch.Location = new System.Drawing.Point(170, 106);
            this.txtChurch.Name = "txtChurch";
            this.txtChurch.Size = new System.Drawing.Size(310, 25);
            this.txtChurch.TabIndex = 3;
            // 
            // lblUser
            // 
            this.lblUser.Text = "Your user name";
            this.lblUser.Location = new System.Drawing.Point(20, 147);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(140, 20);
            this.lblUser.TabIndex = 4;
            // 
            // txtUser
            // 
            this.txtUser.MaxLength = 50;
            this.txtUser.Location = new System.Drawing.Point(170, 144);
            this.txtUser.Name = "txtUser";
            this.txtUser.Size = new System.Drawing.Size(310, 25);
            this.txtUser.TabIndex = 5;
            // 
            // lblPassword
            // 
            this.lblPassword.Text = "Password";
            this.lblPassword.Location = new System.Drawing.Point(20, 185);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(140, 20);
            this.lblPassword.TabIndex = 6;
            // 
            // txtPassword
            // 
            this.txtPassword.MaxLength = 200;
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.Location = new System.Drawing.Point(170, 182);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(310, 25);
            this.txtPassword.TabIndex = 7;
            // 
            // lblRepeat
            // 
            this.lblRepeat.Text = "Password again";
            this.lblRepeat.Location = new System.Drawing.Point(20, 223);
            this.lblRepeat.Name = "lblRepeat";
            this.lblRepeat.Size = new System.Drawing.Size(140, 20);
            this.lblRepeat.TabIndex = 8;
            // 
            // txtRepeat
            // 
            this.txtRepeat.MaxLength = 200;
            this.txtRepeat.UseSystemPasswordChar = true;
            this.txtRepeat.Location = new System.Drawing.Point(170, 220);
            this.txtRepeat.Name = "txtRepeat";
            this.txtRepeat.Size = new System.Drawing.Size(310, 25);
            this.txtRepeat.TabIndex = 9;
            // 
            // lblRule
            // 
            this.lblRule.Text = "At least 10 characters. A few unrelated words work well.";
            this.lblRule.Location = new System.Drawing.Point(170, 250);
            this.lblRule.Name = "lblRule";
            this.lblRule.Size = new System.Drawing.Size(310, 20);
            this.lblRule.TabIndex = 10;
            // 
            // chkExamples
            // 
            this.chkExamples.Text = "Add made-up example records, to try the program. Leave this empty for a real church.";
            this.chkExamples.CheckAlign = System.Drawing.ContentAlignment.TopLeft;
            this.chkExamples.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.chkExamples.UseVisualStyleBackColor = true;
            this.chkExamples.Location = new System.Drawing.Point(172, 282);
            this.chkExamples.Name = "chkExamples";
            this.chkExamples.Size = new System.Drawing.Size(308, 46);
            this.chkExamples.TabIndex = 11;
            // 
            // lblWarning
            // 
            this.lblWarning.Text = "Were there church records on this computer before? Then choose Close and ask for help first, so that you do not start with an empty database by mistake.";
            this.lblWarning.Location = new System.Drawing.Point(20, 346);
            this.lblWarning.Name = "lblWarning";
            this.lblWarning.Size = new System.Drawing.Size(460, 62);
            this.lblWarning.TabIndex = 12;
            // 
            // lblStatus
            // 
            this.lblStatus.Text = "";
            this.lblStatus.Location = new System.Drawing.Point(20, 428);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(222, 40);
            this.lblStatus.TabIndex = 13;
            // 
            // btnSave
            // 
            this.btnSave.Text = "Create";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnSave.Location = new System.Drawing.Point(250, 420);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 34);
            this.btnSave.TabIndex = 14;
            // 
            // btnCancel
            // 
            this.btnCancel.Text = "Close";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(380, 420);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 34);
            this.btnCancel.TabIndex = 15;
            // 
            // SetupForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(500, 472);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblHelp);
            this.Controls.Add(this.lblChurch);
            this.Controls.Add(this.txtChurch);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.txtUser);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblRepeat);
            this.Controls.Add(this.txtRepeat);
            this.Controls.Add(this.lblRule);
            this.Controls.Add(this.chkExamples);
            this.Controls.Add(this.lblWarning);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "SetupForm";
            this.ShowInTaskbar = true;
            this.Text = "Church Management System";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHelp;
        private System.Windows.Forms.Label lblChurch;
        private System.Windows.Forms.TextBox txtChurch;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblRepeat;
        private System.Windows.Forms.TextBox txtRepeat;
        private System.Windows.Forms.Label lblRule;
        private System.Windows.Forms.CheckBox chkExamples;
        private System.Windows.Forms.Label lblWarning;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
