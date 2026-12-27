namespace Church_Management_System.Security
{
    partial class NewPasswordForm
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
            this.lblHelp = new System.Windows.Forms.Label();
            this.lblNew = new System.Windows.Forms.Label();
            this.txtNew = new System.Windows.Forms.TextBox();
            this.lblRepeat = new System.Windows.Forms.Label();
            this.txtRepeat = new System.Windows.Forms.TextBox();
            this.btnOk = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblHelp
            // 
            this.lblHelp.Text = "Use at least 10 characters. A few unrelated words work well.";
            this.lblHelp.Location = new System.Drawing.Point(20, 15);
            this.lblHelp.Name = "lblHelp";
            this.lblHelp.Size = new System.Drawing.Size(340, 40);
            this.lblHelp.TabIndex = 0;
            // 
            // lblNew
            // 
            this.lblNew.Text = "New password";
            this.lblNew.Location = new System.Drawing.Point(20, 62);
            this.lblNew.Name = "lblNew";
            this.lblNew.Size = new System.Drawing.Size(200, 20);
            this.lblNew.TabIndex = 1;
            // 
            // txtNew
            // 
            this.txtNew.UseSystemPasswordChar = true;
            this.txtNew.Location = new System.Drawing.Point(20, 84);
            this.txtNew.Name = "txtNew";
            this.txtNew.Size = new System.Drawing.Size(340, 25);
            this.txtNew.TabIndex = 2;
            // 
            // lblRepeat
            // 
            this.lblRepeat.Text = "Type it again";
            this.lblRepeat.Location = new System.Drawing.Point(20, 120);
            this.lblRepeat.Name = "lblRepeat";
            this.lblRepeat.Size = new System.Drawing.Size(200, 20);
            this.lblRepeat.TabIndex = 3;
            // 
            // txtRepeat
            // 
            this.txtRepeat.UseSystemPasswordChar = true;
            this.txtRepeat.Location = new System.Drawing.Point(20, 142);
            this.txtRepeat.Name = "txtRepeat";
            this.txtRepeat.Size = new System.Drawing.Size(340, 25);
            this.txtRepeat.TabIndex = 4;
            // 
            // btnOk
            // 
            this.btnOk.Text = "Save";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            this.btnOk.Location = new System.Drawing.Point(230, 195);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(130, 34);
            this.btnOk.TabIndex = 5;
            // 
            // NewPasswordForm
            // 
            this.AcceptButton = this.btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(380, 250);
            this.Controls.Add(this.lblHelp);
            this.Controls.Add(this.lblNew);
            this.Controls.Add(this.txtNew);
            this.Controls.Add(this.lblRepeat);
            this.Controls.Add(this.txtRepeat);
            this.Controls.Add(this.btnOk);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "NewPasswordForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Choose a new password";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblHelp;
        private System.Windows.Forms.Label lblNew;
        private System.Windows.Forms.TextBox txtNew;
        private System.Windows.Forms.Label lblRepeat;
        private System.Windows.Forms.TextBox txtRepeat;
        private System.Windows.Forms.Button btnOk;
    }
}
