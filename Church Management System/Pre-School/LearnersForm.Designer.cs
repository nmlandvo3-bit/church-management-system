namespace Church_Management_System.Pre_School
{
    partial class LearnersForm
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
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblGender = new System.Windows.Forms.Label();
            this.cmbGender = new System.Windows.Forms.ComboBox();
            this.grid = new System.Windows.Forms.DataGridView();
            this.details = new Church_Management_System.Look.DetailsCard();
            this.lblCount = new System.Windows.Forms.Label();
            this.pnlButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnPrintList = new System.Windows.Forms.Button();
            this.btnPrintOne = new System.Windows.Forms.Button();
            this.btnReport = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnDeleteAll = new System.Windows.Forms.Button();
            this.rbChild = new System.Windows.Forms.RadioButton();
            this.rbFamily = new System.Windows.Forms.RadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSearch
            // 
            this.lblSearch.Text = "Search";
            this.lblSearch.Location = new System.Drawing.Point(20, 20);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(60, 20);
            this.lblSearch.TabIndex = 0;
            // 
            // txtSearch
            // 
            this.txtSearch.TextChanged += new System.EventHandler(this.Filter_Changed);
            this.txtSearch.Location = new System.Drawing.Point(82, 17);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(250, 25);
            this.txtSearch.TabIndex = 1;
            // 
            // lblGender
            // 
            this.lblGender.Text = "Gender";
            this.lblGender.Location = new System.Drawing.Point(352, 20);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(58, 20);
            this.lblGender.TabIndex = 4;
            // 
            // cmbGender
            // 
            this.cmbGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGender.Items.AddRange(new object[] {"Both", "Male", "Female"});
            this.cmbGender.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            this.cmbGender.Location = new System.Drawing.Point(412, 17);
            this.cmbGender.Name = "cmbGender";
            this.cmbGender.Size = new System.Drawing.Size(110, 25);
            this.cmbGender.TabIndex = 5;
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
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.SelectionChanged += new System.EventHandler(this.grid_SelectionChanged);
            this.grid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_CellDoubleClick);
            this.grid.Location = new System.Drawing.Point(20, 60);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(790, 540);
            this.grid.TabIndex = 6;
            // 
            // details
            // 
            this.details.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
            this.details.Location = new System.Drawing.Point(830, 98);
            this.details.Name = "details";
            this.details.Size = new System.Drawing.Size(310, 502);
            this.details.TabIndex = 7;
            // 
            // lblCount
            // 
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lblCount.Location = new System.Drawing.Point(1000, 20);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(140, 20);
            this.lblCount.TabIndex = 8;
            // 
            // pnlButtons
            // 
            this.pnlButtons.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.pnlButtons.Controls.Add(this.btnAdd);
            this.pnlButtons.Controls.Add(this.btnEdit);
            this.pnlButtons.Controls.Add(this.btnPrintList);
            this.pnlButtons.Controls.Add(this.btnPrintOne);
            this.pnlButtons.Controls.Add(this.btnReport);
            this.pnlButtons.Controls.Add(this.btnDelete);
            this.pnlButtons.Controls.Add(this.btnDeleteAll);
            this.pnlButtons.Location = new System.Drawing.Point(17, 614);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(1126, 48);
            this.pnlButtons.TabIndex = 9;
            // 
            // btnAdd
            // 
            this.btnAdd.Text = "New admission";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.btnAdd.Location = new System.Drawing.Point(0, 0);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(130, 34);
            this.btnAdd.TabIndex = 10;
            // 
            // btnEdit
            // 
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            this.btnEdit.Location = new System.Drawing.Point(0, 0);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(90, 34);
            this.btnEdit.TabIndex = 11;
            // 
            // btnPrintList
            // 
            this.btnPrintList.Text = "Print list";
            this.btnPrintList.UseVisualStyleBackColor = true;
            this.btnPrintList.Click += new System.EventHandler(this.btnPrintList_Click);
            this.btnPrintList.Location = new System.Drawing.Point(0, 0);
            this.btnPrintList.Name = "btnPrintList";
            this.btnPrintList.Size = new System.Drawing.Size(110, 34);
            this.btnPrintList.TabIndex = 12;
            // 
            // btnPrintOne
            // 
            this.btnPrintOne.Text = "Print details";
            this.btnPrintOne.UseVisualStyleBackColor = true;
            this.btnPrintOne.Click += new System.EventHandler(this.btnPrintOne_Click);
            this.btnPrintOne.Location = new System.Drawing.Point(0, 0);
            this.btnPrintOne.Name = "btnPrintOne";
            this.btnPrintOne.Size = new System.Drawing.Size(120, 34);
            this.btnPrintOne.TabIndex = 13;
            // 
            // btnDelete
            // 
            this.btnDelete.Text = "Delete learner";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.btnDelete.Location = new System.Drawing.Point(0, 0);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(130, 34);
            this.btnDelete.TabIndex = 15;
            // 
            // btnReport
            // 
            this.btnReport.Text = "School report";
            this.btnReport.UseVisualStyleBackColor = true;
            this.btnReport.Click += new System.EventHandler(this.btnReport_Click);
            this.btnReport.Location = new System.Drawing.Point(0, 0);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(130, 34);
            this.btnReport.TabIndex = 14;
            // 
            // btnDeleteAll
            // 
            this.btnDeleteAll.Text = "Delete all";
            this.btnDeleteAll.UseVisualStyleBackColor = true;
            this.btnDeleteAll.Click += new System.EventHandler(this.btnDeleteAll_Click);
            this.btnDeleteAll.Location = new System.Drawing.Point(0, 0);
            this.btnDeleteAll.Name = "btnDeleteAll";
            this.btnDeleteAll.Size = new System.Drawing.Size(100, 34);
            this.btnDeleteAll.TabIndex = 16;
            // 
            // rbChild
            // 
            this.rbChild.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.rbChild.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbChild.Checked = true;
            this.rbChild.TabStop = true;
            this.rbChild.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbChild.Text = "Child";
            this.rbChild.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbChild.CheckedChanged += new System.EventHandler(this.View_Changed);
            this.rbChild.Location = new System.Drawing.Point(830, 60);
            this.rbChild.Name = "rbChild";
            this.rbChild.Size = new System.Drawing.Size(100, 32);
            this.rbChild.TabIndex = 6;
            // 
            // rbFamily
            // 
            this.rbFamily.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.rbFamily.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbFamily.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbFamily.Text = "Parents and guardians";
            this.rbFamily.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbFamily.CheckedChanged += new System.EventHandler(this.View_Changed);
            this.rbFamily.Location = new System.Drawing.Point(936, 60);
            this.rbFamily.Name = "rbFamily";
            this.rbFamily.Size = new System.Drawing.Size(204, 32);
            this.rbFamily.TabIndex = 6;
            // 
            // LearnersForm
            // 
            this.AcceptButton = this.btnAdd;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1160, 680);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblGender);
            this.Controls.Add(this.cmbGender);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.rbChild);
            this.Controls.Add(this.rbFamily);
            this.Controls.Add(this.details);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.pnlButtons);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(960, 560);
            this.Name = "LearnersForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Preschool learners";
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.ComboBox cmbGender;
        private System.Windows.Forms.DataGridView grid;
        private Church_Management_System.Look.DetailsCard details;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.FlowLayoutPanel pnlButtons;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnPrintList;
        private System.Windows.Forms.Button btnPrintOne;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnDeleteAll;
        private System.Windows.Forms.RadioButton rbChild;
        private System.Windows.Forms.RadioButton rbFamily;
    }
}
