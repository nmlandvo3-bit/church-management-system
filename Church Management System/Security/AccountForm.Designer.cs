namespace Church_Management_System.Security
{
    partial class AccountForm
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
            this.lblUser = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblNewTitle = new System.Windows.Forms.Label();
            this.lblNew = new System.Windows.Forms.Label();
            this.txtNew = new System.Windows.Forms.TextBox();
            this.lblRepeat = new System.Windows.Forms.Label();
            this.txtRepeat = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblNameTitle = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.btnRename = new System.Windows.Forms.Button();
            this.btnCode = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblUser
            // 
            this.lblUser.Text = "Signed in";
            this.lblUser.Location = new System.Drawing.Point(20, 20);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(480, 20);
            this.lblUser.TabIndex = 0;
            // 
            // lblPassword
            // 
            this.lblPassword.Text = "Current password";
            this.lblPassword.Location = new System.Drawing.Point(20, 59);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(150, 20);
            this.lblPassword.TabIndex = 1;
            // 
            // txtPassword
            // 
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.Location = new System.Drawing.Point(180, 56);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(320, 25);
            this.txtPassword.TabIndex = 2;
            // 
            // lblNewTitle
            // 
            this.lblNewTitle.Text = "Change your password";
            this.lblNewTitle.Location = new System.Drawing.Point(20, 104);
            this.lblNewTitle.Name = "lblNewTitle";
            this.lblNewTitle.Size = new System.Drawing.Size(480, 24);
            this.lblNewTitle.TabIndex = 3;
            // 
            // lblNew
            // 
            this.lblNew.Text = "New password";
            this.lblNew.Location = new System.Drawing.Point(20, 139);
            this.lblNew.Name = "lblNew";
            this.lblNew.Size = new System.Drawing.Size(150, 20);
            this.lblNew.TabIndex = 4;
            // 
            // txtNew
            // 
            this.txtNew.UseSystemPasswordChar = true;
            this.txtNew.Location = new System.Drawing.Point(180, 136);
            this.txtNew.Name = "txtNew";
            this.txtNew.Size = new System.Drawing.Size(320, 25);
            this.txtNew.TabIndex = 5;
            // 
            // lblRepeat
            // 
            this.lblRepeat.Text = "Type it again";
            this.lblRepeat.Location = new System.Drawing.Point(20, 173);
            this.lblRepeat.Name = "lblRepeat";
            this.lblRepeat.Size = new System.Drawing.Size(150, 20);
            this.lblRepeat.TabIndex = 6;
            // 
            // txtRepeat
            // 
            this.txtRepeat.UseSystemPasswordChar = true;
            this.txtRepeat.Location = new System.Drawing.Point(180, 170);
            this.txtRepeat.Name = "txtRepeat";
            this.txtRepeat.Size = new System.Drawing.Size(320, 25);
            this.txtRepeat.TabIndex = 7;
            // 
            // btnSave
            // 
            this.btnSave.Text = "Change password";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnSave.Location = new System.Drawing.Point(180, 206);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(190, 34);
            this.btnSave.TabIndex = 8;
            // 
            // lblNameTitle
            // 
            this.lblNameTitle.Text = "Change your user name";
            this.lblNameTitle.Location = new System.Drawing.Point(20, 262);
            this.lblNameTitle.Name = "lblNameTitle";
            this.lblNameTitle.Size = new System.Drawing.Size(480, 24);
            this.lblNameTitle.TabIndex = 9;
            // 
            // lblName
            // 
            this.lblName.Text = "New user name";
            this.lblName.Location = new System.Drawing.Point(20, 297);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(150, 20);
            this.lblName.TabIndex = 10;
            // 
            // txtName
            // 
            this.txtName.MaxLength = 50;
            this.txtName.Location = new System.Drawing.Point(180, 294);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(320, 25);
            this.txtName.TabIndex = 11;
            // 
            // btnRename
            // 
            this.btnRename.Text = "Change user name";
            this.btnRename.UseVisualStyleBackColor = true;
            this.btnRename.Click += new System.EventHandler(this.btnRename_Click);
            this.btnRename.Location = new System.Drawing.Point(180, 330);
            this.btnRename.Name = "btnRename";
            this.btnRename.Size = new System.Drawing.Size(190, 34);
            this.btnRename.TabIndex = 12;
            // 
            // btnCode
            // 
            this.btnCode.Text = "Make a new recovery code";
            this.btnCode.UseVisualStyleBackColor = true;
            this.btnCode.Click += new System.EventHandler(this.btnCode_Click);
            this.btnCode.Location = new System.Drawing.Point(20, 416);
            this.btnCode.Name = "btnCode";
            this.btnCode.Size = new System.Drawing.Size(220, 34);
            this.btnCode.TabIndex = 13;
            // 
            // btnCancel
            // 
            this.btnCancel.Text = "Close";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(390, 416);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 34);
            this.btnCancel.TabIndex = 14;
            // 
            // AccountForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(520, 470);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblNewTitle);
            this.Controls.Add(this.lblNew);
            this.Controls.Add(this.txtNew);
            this.Controls.Add(this.lblRepeat);
            this.Controls.Add(this.txtRepeat);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblNameTitle);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.btnRename);
            this.Controls.Add(this.btnCode);
            this.Controls.Add(this.btnCancel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "AccountForm";
            this.ShowIcon = false;
            this.Text = "My account";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblNewTitle;
        private System.Windows.Forms.Label lblNew;
        private System.Windows.Forms.TextBox txtNew;
        private System.Windows.Forms.Label lblRepeat;
        private System.Windows.Forms.TextBox txtRepeat;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label lblNameTitle;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Button btnRename;
        private System.Windows.Forms.Button btnCode;
        private System.Windows.Forms.Button btnCancel;
    }
}
