namespace Church_Management_System.ChurchMemberFiles.ManageAssets
{
    partial class AssetLoanForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblMobile = new System.Windows.Forms.Label();
            this.txtMobile = new System.Windows.Forms.TextBox();
            this.lblTelephone = new System.Windows.Forms.Label();
            this.txtTelephone = new System.Windows.Forms.TextBox();
            this.lblIdNumber = new System.Windows.Forms.Label();
            this.txtIdNumber = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblSerials = new System.Windows.Forms.Label();
            this.txtSerials = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Text = "Item";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(440, 44);
            this.lblTitle.TabIndex = 0;
            // 
            // lblName
            // 
            this.lblName.Text = "Lend to *";
            this.lblName.Location = new System.Drawing.Point(20, 78);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(165, 20);
            this.lblName.TabIndex = 1;
            // 
            // txtName
            // 
            this.txtName.MaxLength = 100;
            this.txtName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtName.Leave += new System.EventHandler(this.txtName_Leave);
            this.txtName.Location = new System.Drawing.Point(190, 75);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(270, 25);
            this.txtName.TabIndex = 2;
            // 
            // lblQuantity
            // 
            this.lblQuantity.Text = "Quantity *";
            this.lblQuantity.Location = new System.Drawing.Point(20, 116);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(165, 20);
            this.lblQuantity.TabIndex = 3;
            // 
            // numQuantity
            // 
            this.numQuantity.Maximum = new decimal(new int[] {1000000, 0, 0, 0});
            this.numQuantity.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.numQuantity.Value = new decimal(new int[] {1, 0, 0, 0});
            this.numQuantity.Location = new System.Drawing.Point(190, 113);
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.Size = new System.Drawing.Size(120, 25);
            this.numQuantity.TabIndex = 4;
            // 
            // lblDate
            // 
            this.lblDate.Text = "Date";
            this.lblDate.Location = new System.Drawing.Point(20, 154);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(165, 20);
            this.lblDate.TabIndex = 5;
            // 
            // dtpDate
            // 
            this.dtpDate.CustomFormat = "yyyy-MM-dd";
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.Location = new System.Drawing.Point(190, 151);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(150, 25);
            this.dtpDate.TabIndex = 6;
            // 
            // lblMobile
            // 
            this.lblMobile.Text = "Mobile";
            this.lblMobile.Location = new System.Drawing.Point(20, 192);
            this.lblMobile.Name = "lblMobile";
            this.lblMobile.Size = new System.Drawing.Size(165, 20);
            this.lblMobile.TabIndex = 7;
            // 
            // txtMobile
            // 
            this.txtMobile.MaxLength = 50;
            this.txtMobile.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Digits_KeyPress);
            this.txtMobile.Location = new System.Drawing.Point(190, 189);
            this.txtMobile.Name = "txtMobile";
            this.txtMobile.Size = new System.Drawing.Size(270, 25);
            this.txtMobile.TabIndex = 8;
            // 
            // lblTelephone
            // 
            this.lblTelephone.Text = "Telephone";
            this.lblTelephone.Location = new System.Drawing.Point(20, 230);
            this.lblTelephone.Name = "lblTelephone";
            this.lblTelephone.Size = new System.Drawing.Size(165, 20);
            this.lblTelephone.TabIndex = 9;
            // 
            // txtTelephone
            // 
            this.txtTelephone.MaxLength = 50;
            this.txtTelephone.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Digits_KeyPress);
            this.txtTelephone.Location = new System.Drawing.Point(190, 227);
            this.txtTelephone.Name = "txtTelephone";
            this.txtTelephone.Size = new System.Drawing.Size(270, 25);
            this.txtTelephone.TabIndex = 10;
            // 
            // lblIdNumber
            // 
            this.lblIdNumber.Text = "ID number";
            this.lblIdNumber.Location = new System.Drawing.Point(20, 268);
            this.lblIdNumber.Name = "lblIdNumber";
            this.lblIdNumber.Size = new System.Drawing.Size(165, 20);
            this.lblIdNumber.TabIndex = 11;
            // 
            // txtIdNumber
            // 
            this.txtIdNumber.MaxLength = 50;
            this.txtIdNumber.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Digits_KeyPress);
            this.txtIdNumber.Location = new System.Drawing.Point(190, 265);
            this.txtIdNumber.Name = "txtIdNumber";
            this.txtIdNumber.Size = new System.Drawing.Size(270, 25);
            this.txtIdNumber.TabIndex = 12;
            // 
            // lblAddress
            // 
            this.lblAddress.Text = "Physical address *";
            this.lblAddress.Location = new System.Drawing.Point(20, 306);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(165, 20);
            this.lblAddress.TabIndex = 13;
            // 
            // txtAddress
            // 
            this.txtAddress.MaxLength = 250;
            this.txtAddress.Location = new System.Drawing.Point(190, 303);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(270, 25);
            this.txtAddress.TabIndex = 14;
            // 
            // lblSerials
            // 
            this.lblSerials.Text = "Serial numbers *";
            this.lblSerials.Location = new System.Drawing.Point(20, 344);
            this.lblSerials.Name = "lblSerials";
            this.lblSerials.Size = new System.Drawing.Size(165, 20);
            this.lblSerials.TabIndex = 15;
            // 
            // txtSerials
            // 
            this.txtSerials.MaxLength = 300;
            this.txtSerials.Location = new System.Drawing.Point(190, 341);
            this.txtSerials.Name = "txtSerials";
            this.txtSerials.Size = new System.Drawing.Size(270, 25);
            this.txtSerials.TabIndex = 16;
            // 
            // btnSave
            // 
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnSave.Location = new System.Drawing.Point(230, 389);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 34);
            this.btnSave.TabIndex = 17;
            // 
            // btnCancel
            // 
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(350, 389);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 34);
            this.btnCancel.TabIndex = 18;
            // 
            // AssetLoanForm
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(480, 439);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.numQuantity);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.lblMobile);
            this.Controls.Add(this.txtMobile);
            this.Controls.Add(this.lblTelephone);
            this.Controls.Add(this.txtTelephone);
            this.Controls.Add(this.lblIdNumber);
            this.Controls.Add(this.txtIdNumber);
            this.Controls.Add(this.lblAddress);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.lblSerials);
            this.Controls.Add(this.txtSerials);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AssetLoanForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Lend";
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblMobile;
        private System.Windows.Forms.TextBox txtMobile;
        private System.Windows.Forms.Label lblTelephone;
        private System.Windows.Forms.TextBox txtTelephone;
        private System.Windows.Forms.Label lblIdNumber;
        private System.Windows.Forms.TextBox txtIdNumber;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblSerials;
        private System.Windows.Forms.TextBox txtSerials;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
