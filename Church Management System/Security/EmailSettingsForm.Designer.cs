namespace Church_Management_System.Security
{
    partial class EmailSettingsForm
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
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblKeep = new System.Windows.Forms.Label();
            this.lblServer = new System.Windows.Forms.Label();
            this.txtServer = new System.Windows.Forms.TextBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.lblGmailTitle = new System.Windows.Forms.Label();
            this.lblGmail = new System.Windows.Forms.Label();
            this.lblNote = new System.Windows.Forms.Label();
            this.lnkGoogle = new System.Windows.Forms.LinkLabel();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnTest = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblStatus
            // 
            this.lblStatus.Text = "";
            this.lblStatus.Location = new System.Drawing.Point(20, 18);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(520, 20);
            this.lblStatus.TabIndex = 0;
            // 
            // lblEmail
            // 
            this.lblEmail.Text = "Email address";
            this.lblEmail.Location = new System.Drawing.Point(20, 55);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(130, 20);
            this.lblEmail.TabIndex = 1;
            // 
            // txtEmail
            // 
            this.txtEmail.MaxLength = 250;
            this.txtEmail.Location = new System.Drawing.Point(160, 52);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(380, 25);
            this.txtEmail.TabIndex = 2;
            // 
            // lblPassword
            // 
            this.lblPassword.Text = "Password";
            this.lblPassword.Location = new System.Drawing.Point(20, 93);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(130, 20);
            this.lblPassword.TabIndex = 3;
            // 
            // txtPassword
            // 
            this.txtPassword.MaxLength = 200;
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.Location = new System.Drawing.Point(160, 90);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(380, 25);
            this.txtPassword.TabIndex = 4;
            // 
            // lblKeep
            // 
            this.lblKeep.Text = "";
            this.lblKeep.Location = new System.Drawing.Point(160, 118);
            this.lblKeep.Name = "lblKeep";
            this.lblKeep.Size = new System.Drawing.Size(380, 20);
            this.lblKeep.TabIndex = 5;
            // 
            // lblServer
            // 
            this.lblServer.Text = "Mail server";
            this.lblServer.Location = new System.Drawing.Point(20, 151);
            this.lblServer.Name = "lblServer";
            this.lblServer.Size = new System.Drawing.Size(130, 20);
            this.lblServer.TabIndex = 6;
            // 
            // txtServer
            // 
            this.txtServer.MaxLength = 200;
            this.txtServer.Location = new System.Drawing.Point(160, 148);
            this.txtServer.Name = "txtServer";
            this.txtServer.Size = new System.Drawing.Size(240, 25);
            this.txtServer.TabIndex = 7;
            // 
            // lblPort
            // 
            this.lblPort.Text = "Port";
            this.lblPort.Location = new System.Drawing.Point(412, 151);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(40, 20);
            this.lblPort.TabIndex = 8;
            // 
            // txtPort
            // 
            this.txtPort.MaxLength = 5;
            this.txtPort.Location = new System.Drawing.Point(460, 148);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(80, 25);
            this.txtPort.TabIndex = 9;
            // 
            // lblGmailTitle
            // 
            this.lblGmailTitle.Text = "If you use Gmail";
            this.lblGmailTitle.Location = new System.Drawing.Point(20, 196);
            this.lblGmailTitle.Name = "lblGmailTitle";
            this.lblGmailTitle.Size = new System.Drawing.Size(520, 24);
            this.lblGmailTitle.TabIndex = 10;
            // 
            // lblGmail
            // 
            this.lblGmail.Text = "Your normal Gmail password does not work here. Google needs an app password:\r\n1.  Switch on 2-Step Verification in your Google account.\r\n2.  Open the app passwords page and make a password for this program.\r\n3.  Type its 16 letters in the password box above.";
            this.lblGmail.Location = new System.Drawing.Point(20, 222);
            this.lblGmail.Name = "lblGmail";
            this.lblGmail.Size = new System.Drawing.Size(520, 84);
            this.lblGmail.TabIndex = 11;
            // 
            // lblNote
            // 
            this.lblNote.Text = "Saved only for this Windows account on this computer, and encrypted.";
            this.lblNote.Location = new System.Drawing.Point(20, 344);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(520, 22);
            this.lblNote.TabIndex = 12;
            // 
            // lnkGoogle
            // 
            this.lnkGoogle.Text = "Open the app passwords page of Google";
            this.lnkGoogle.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkGoogle_LinkClicked);
            this.lnkGoogle.Location = new System.Drawing.Point(20, 310);
            this.lnkGoogle.Name = "lnkGoogle";
            this.lnkGoogle.Size = new System.Drawing.Size(520, 22);
            this.lnkGoogle.TabIndex = 13;
            // 
            // btnRemove
            // 
            this.btnRemove.Text = "Remove";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            this.btnRemove.Location = new System.Drawing.Point(20, 392);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(130, 34);
            this.btnRemove.TabIndex = 14;
            // 
            // btnTest
            // 
            this.btnTest.Text = "Send a test email";
            this.btnTest.UseVisualStyleBackColor = true;
            this.btnTest.Click += new System.EventHandler(this.btnTest_Click);
            this.btnTest.Location = new System.Drawing.Point(158, 392);
            this.btnTest.Name = "btnTest";
            this.btnTest.Size = new System.Drawing.Size(150, 34);
            this.btnTest.TabIndex = 15;
            // 
            // btnSave
            // 
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnSave.Location = new System.Drawing.Point(316, 392);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 34);
            this.btnSave.TabIndex = 16;
            // 
            // btnCancel
            // 
            this.btnCancel.Text = "Close";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(434, 392);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(106, 34);
            this.btnCancel.TabIndex = 17;
            // 
            // EmailSettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(560, 442);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblKeep);
            this.Controls.Add(this.lblServer);
            this.Controls.Add(this.txtServer);
            this.Controls.Add(this.lblPort);
            this.Controls.Add(this.txtPort);
            this.Controls.Add(this.lblGmailTitle);
            this.Controls.Add(this.lblGmail);
            this.Controls.Add(this.lblNote);
            this.Controls.Add(this.lnkGoogle);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnTest);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "EmailSettingsForm";
            this.ShowIcon = false;
            this.Text = "Email settings";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblKeep;
        private System.Windows.Forms.Label lblServer;
        private System.Windows.Forms.TextBox txtServer;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Label lblGmailTitle;
        private System.Windows.Forms.Label lblGmail;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.LinkLabel lnkGoogle;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnTest;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
