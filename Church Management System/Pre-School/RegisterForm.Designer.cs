namespace Church_Management_System.Pre_School
{
    partial class RegisterForm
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
            this.lblClass = new System.Windows.Forms.Label();
            this.cmbClass = new System.Windows.Forms.ComboBox();
            this.lblWeek = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.dtpWeek = new System.Windows.Forms.DateTimePicker();
            this.btnNext = new System.Windows.Forms.Button();
            this.lblRange = new System.Windows.Forms.Label();
            this.grid = new System.Windows.Forms.DataGridView();
            this.lblHint = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnPresent = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnDeleteWeek = new System.Windows.Forms.Button();
            this.btnDeleteAll = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            // 
            // lblClass
            // 
            this.lblClass.Text = "Class";
            this.lblClass.Location = new System.Drawing.Point(20, 20);
            this.lblClass.Name = "lblClass";
            this.lblClass.Size = new System.Drawing.Size(56, 20);
            this.lblClass.TabIndex = 0;
            // 
            // cmbClass
            // 
            this.cmbClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClass.Items.AddRange(new object[] { "A", "B" });
            this.cmbClass.SelectedIndexChanged += new System.EventHandler(this.cmbClass_Changed);
            this.cmbClass.Location = new System.Drawing.Point(78, 17);
            this.cmbClass.Name = "cmbClass";
            this.cmbClass.Size = new System.Drawing.Size(70, 25);
            this.cmbClass.TabIndex = 1;
            // 
            // lblWeek
            // 
            this.lblWeek.Text = "Week";
            this.lblWeek.Location = new System.Drawing.Point(170, 20);
            this.lblWeek.Name = "lblWeek";
            this.lblWeek.Size = new System.Drawing.Size(50, 20);
            this.lblWeek.TabIndex = 2;
            // 
            // btnBack
            // 
            this.btnBack.Text = "<";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            this.btnBack.Location = new System.Drawing.Point(222, 13);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(36, 34);
            this.btnBack.TabIndex = 3;
            // 
            // dtpWeek
            // 
            this.dtpWeek.CustomFormat = "yyyy-MM-dd";
            this.dtpWeek.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpWeek.ValueChanged += new System.EventHandler(this.dtpWeek_Changed);
            this.dtpWeek.Location = new System.Drawing.Point(264, 17);
            this.dtpWeek.Name = "dtpWeek";
            this.dtpWeek.Size = new System.Drawing.Size(130, 25);
            this.dtpWeek.TabIndex = 4;
            // 
            // btnNext
            // 
            this.btnNext.Text = ">";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            this.btnNext.Location = new System.Drawing.Point(400, 13);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(36, 34);
            this.btnNext.TabIndex = 5;
            // 
            // lblRange
            // 
            this.lblRange.Location = new System.Drawing.Point(452, 20);
            this.lblRange.Name = "lblRange";
            this.lblRange.Size = new System.Drawing.Size(380, 20);
            this.lblRange.TabIndex = 6;
            // 
            // grid
            // 
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AllowUserToResizeRows = false;
            this.grid.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.MultiSelect = false;
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_CellClick);
            this.grid.KeyDown += new System.Windows.Forms.KeyEventHandler(this.grid_KeyDown);
            this.grid.Location = new System.Drawing.Point(20, 60);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(900, 456);
            this.grid.TabIndex = 7;
            // 
            // lblHint
            // 
            this.lblHint.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblHint.Text = "Click a day, or type P for present or A for absent. Click again to change it.";
            this.lblHint.Location = new System.Drawing.Point(20, 524);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(900, 20);
            this.lblHint.TabIndex = 8;
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnSave.Location = new System.Drawing.Point(20, 556);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 34);
            this.btnSave.TabIndex = 9;
            // 
            // btnPresent
            // 
            this.btnPresent.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.btnPresent.Text = "Mark the rest present";
            this.btnPresent.UseVisualStyleBackColor = true;
            this.btnPresent.Click += new System.EventHandler(this.btnPresent_Click);
            this.btnPresent.Location = new System.Drawing.Point(138, 556);
            this.btnPresent.Name = "btnPresent";
            this.btnPresent.Size = new System.Drawing.Size(170, 34);
            this.btnPresent.TabIndex = 10;
            // 
            // btnPrint
            // 
            this.btnPrint.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.btnPrint.Text = "Print";
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            this.btnPrint.Location = new System.Drawing.Point(316, 556);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(90, 34);
            this.btnPrint.TabIndex = 11;
            // 
            // btnDeleteWeek
            // 
            this.btnDeleteWeek.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.btnDeleteWeek.Text = "Delete this week";
            this.btnDeleteWeek.UseVisualStyleBackColor = true;
            this.btnDeleteWeek.Click += new System.EventHandler(this.btnDeleteWeek_Click);
            this.btnDeleteWeek.Location = new System.Drawing.Point(414, 556);
            this.btnDeleteWeek.Name = "btnDeleteWeek";
            this.btnDeleteWeek.Size = new System.Drawing.Size(150, 34);
            this.btnDeleteWeek.TabIndex = 12;
            // 
            // btnDeleteAll
            // 
            this.btnDeleteAll.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.btnDeleteAll.Text = "Delete the register of this class";
            this.btnDeleteAll.UseVisualStyleBackColor = true;
            this.btnDeleteAll.Click += new System.EventHandler(this.btnDeleteAll_Click);
            this.btnDeleteAll.Location = new System.Drawing.Point(572, 556);
            this.btnDeleteAll.Name = "btnDeleteAll";
            this.btnDeleteAll.Size = new System.Drawing.Size(250, 34);
            this.btnDeleteAll.TabIndex = 13;
            // 
            // RegisterForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(940, 610);
            this.Controls.Add(this.lblClass);
            this.Controls.Add(this.cmbClass);
            this.Controls.Add(this.lblWeek);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.dtpWeek);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.lblRange);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnPresent);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnDeleteWeek);
            this.Controls.Add(this.btnDeleteAll);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(860, 560);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.AcceptButton = this.btnSave;
            this.Name = "RegisterForm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.RegisterForm_FormClosing);
            this.Text = "Attendance register";
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.ComboBox cmbClass;
        private System.Windows.Forms.Label lblWeek;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.DateTimePicker dtpWeek;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Label lblRange;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnPresent;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnDeleteWeek;
        private System.Windows.Forms.Button btnDeleteAll;
    }
}
