namespace Church_Management_System.Security
{
    partial class BackupForm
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
            this.lblBackup = new System.Windows.Forms.Label();
            this.txtFolder = new System.Windows.Forms.TextBox();
            this.btnFolder = new System.Windows.Forms.Button();
            this.btnBackup = new System.Windows.Forms.Button();
            this.lblLast = new System.Windows.Forms.Label();
            this.lblRestore = new System.Windows.Forms.Label();
            this.txtFile = new System.Windows.Forms.TextBox();
            this.btnFile = new System.Windows.Forms.Button();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnRestore = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblBackup
            // 
            this.lblBackup.Text = "Make a backup in this folder. It contains private church records, so keep it safe.";
            this.lblBackup.Location = new System.Drawing.Point(20, 18);
            this.lblBackup.Name = "lblBackup";
            this.lblBackup.Size = new System.Drawing.Size(520, 24);
            this.lblBackup.TabIndex = 0;
            // 
            // txtFolder
            // 
            this.txtFolder.Location = new System.Drawing.Point(20, 48);
            this.txtFolder.Name = "txtFolder";
            this.txtFolder.Size = new System.Drawing.Size(400, 25);
            this.txtFolder.TabIndex = 1;
            // 
            // btnFolder
            // 
            this.btnFolder.Text = "Choose...";
            this.btnFolder.UseVisualStyleBackColor = true;
            this.btnFolder.Click += new System.EventHandler(this.btnFolder_Click);
            this.btnFolder.Location = new System.Drawing.Point(430, 43);
            this.btnFolder.Name = "btnFolder";
            this.btnFolder.Size = new System.Drawing.Size(110, 34);
            this.btnFolder.TabIndex = 2;
            // 
            // btnBackup
            // 
            this.btnBackup.Text = "Make a backup";
            this.btnBackup.UseVisualStyleBackColor = true;
            this.btnBackup.Click += new System.EventHandler(this.btnBackup_Click);
            this.btnBackup.Location = new System.Drawing.Point(20, 84);
            this.btnBackup.Name = "btnBackup";
            this.btnBackup.Size = new System.Drawing.Size(180, 34);
            this.btnBackup.TabIndex = 3;
            // 
            // lblLast
            // 
            this.lblLast.Location = new System.Drawing.Point(212, 92);
            this.lblLast.Name = "lblLast";
            this.lblLast.Size = new System.Drawing.Size(328, 20);
            this.lblLast.TabIndex = 20;
            // 
            // lblRestore
            // 
            this.lblRestore.Text = "Replace all current data with a backup. The file is tested on a copy first, and the current data is saved to the folder above.";
            this.lblRestore.Location = new System.Drawing.Point(20, 160);
            this.lblRestore.Name = "lblRestore";
            this.lblRestore.Size = new System.Drawing.Size(520, 44);
            this.lblRestore.TabIndex = 4;
            // 
            // txtFile
            // 
            this.txtFile.Location = new System.Drawing.Point(20, 210);
            this.txtFile.Name = "txtFile";
            this.txtFile.Size = new System.Drawing.Size(400, 25);
            this.txtFile.TabIndex = 5;
            // 
            // btnFile
            // 
            this.btnFile.Text = "Choose...";
            this.btnFile.UseVisualStyleBackColor = true;
            this.btnFile.Click += new System.EventHandler(this.btnFile_Click);
            this.btnFile.Location = new System.Drawing.Point(430, 205);
            this.btnFile.Name = "btnFile";
            this.btnFile.Size = new System.Drawing.Size(110, 34);
            this.btnFile.TabIndex = 6;
            // 
            // lblPassword
            // 
            this.lblPassword.Text = "Your password";
            this.lblPassword.Location = new System.Drawing.Point(20, 252);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(200, 20);
            this.lblPassword.TabIndex = 7;
            // 
            // txtPassword
            // 
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.Location = new System.Drawing.Point(20, 274);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(250, 25);
            this.txtPassword.TabIndex = 8;
            // 
            // btnRestore
            // 
            this.btnRestore.Text = "Restore this backup";
            this.btnRestore.UseVisualStyleBackColor = true;
            this.btnRestore.Click += new System.EventHandler(this.btnRestore_Click);
            this.btnRestore.Location = new System.Drawing.Point(20, 310);
            this.btnRestore.Name = "btnRestore";
            this.btnRestore.Size = new System.Drawing.Size(180, 34);
            this.btnRestore.TabIndex = 9;
            // 
            // BackupForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(560, 360);
            this.Controls.Add(this.lblBackup);
            this.Controls.Add(this.txtFolder);
            this.Controls.Add(this.btnFolder);
            this.Controls.Add(this.btnBackup);
            this.Controls.Add(this.lblLast);
            this.Controls.Add(this.lblRestore);
            this.Controls.Add(this.txtFile);
            this.Controls.Add(this.btnFile);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnRestore);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BackupForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Backup and restore";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblBackup;
        private System.Windows.Forms.TextBox txtFolder;
        private System.Windows.Forms.Button btnFolder;
        private System.Windows.Forms.Button btnBackup;
        private System.Windows.Forms.Label lblLast;
        private System.Windows.Forms.Label lblRestore;
        private System.Windows.Forms.TextBox txtFile;
        private System.Windows.Forms.Button btnFile;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnRestore;
    }
}
