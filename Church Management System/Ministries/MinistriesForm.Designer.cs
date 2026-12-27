namespace Church_Management_System.Ministries
{
    partial class MinistriesForm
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
            this.tabs = new System.Windows.Forms.TabControl();
            this.tabServices = new System.Windows.Forms.TabPage();
            this.tabAbsences = new System.Windows.Forms.TabPage();
            this.tabBaptisms = new System.Windows.Forms.TabPage();
            this.tabConverts = new System.Windows.Forms.TabPage();
            this.tabDeaths = new System.Windows.Forms.TabPage();
            this.tabTeachers = new System.Windows.Forms.TabPage();
            this.tabSummary = new System.Windows.Forms.TabPage();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblMonth = new System.Windows.Forms.Label();
            this.dtpMonth = new System.Windows.Forms.DateTimePicker();
            this.lblClass = new System.Windows.Forms.Label();
            this.cmbClass = new System.Windows.Forms.ComboBox();
            this.lblCount = new System.Windows.Forms.Label();
            this.grid = new System.Windows.Forms.DataGridView();
            this.pnlButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnDeleteAll = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            // 
            // tabs
            // 
            this.tabs.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.tabs.Controls.Add(this.tabServices);
            this.tabs.Controls.Add(this.tabAbsences);
            this.tabs.Controls.Add(this.tabBaptisms);
            this.tabs.Controls.Add(this.tabConverts);
            this.tabs.Controls.Add(this.tabDeaths);
            this.tabs.Controls.Add(this.tabTeachers);
            this.tabs.Controls.Add(this.tabSummary);
            this.tabs.SelectedIndex = 0;
            this.tabs.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            this.tabs.Location = new System.Drawing.Point(20, 16);
            this.tabs.Name = "tabs";
            this.tabs.Size = new System.Drawing.Size(1060, 30);
            this.tabs.TabIndex = 0;
            // 
            // tabServices
            // 
            this.tabServices.Text = "Church services";
            this.tabServices.Name = "tabServices";
            this.tabServices.TabIndex = 1;
            // 
            // tabAbsences
            // 
            this.tabAbsences.Text = "Absence register";
            this.tabAbsences.Name = "tabAbsences";
            this.tabAbsences.TabIndex = 2;
            // 
            // tabBaptisms
            // 
            this.tabBaptisms.Text = "Baptisms";
            this.tabBaptisms.Name = "tabBaptisms";
            this.tabBaptisms.TabIndex = 3;
            // 
            // tabConverts
            // 
            this.tabConverts.Text = "Converts";
            this.tabConverts.Name = "tabConverts";
            this.tabConverts.TabIndex = 4;
            // 
            // tabDeaths
            // 
            this.tabDeaths.Text = "Deaths";
            this.tabDeaths.Name = "tabDeaths";
            this.tabDeaths.TabIndex = 5;
            // 
            // tabTeachers
            // 
            this.tabTeachers.Text = "Teachers";
            this.tabTeachers.Name = "tabTeachers";
            this.tabTeachers.TabIndex = 6;
            // 
            // tabSummary
            // 
            this.tabSummary.Text = "Summary";
            this.tabSummary.Name = "tabSummary";
            this.tabSummary.TabIndex = 7;
            // 
            // lblSearch
            // 
            this.lblSearch.Text = "Search";
            this.lblSearch.Location = new System.Drawing.Point(20, 64);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(60, 20);
            this.lblSearch.TabIndex = 8;
            // 
            // txtSearch
            // 
            this.txtSearch.TextChanged += new System.EventHandler(this.Filter_Changed);
            this.txtSearch.Location = new System.Drawing.Point(82, 61);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(250, 25);
            this.txtSearch.TabIndex = 9;
            // 
            // lblMonth
            // 
            this.lblMonth.Text = "Month";
            this.lblMonth.Location = new System.Drawing.Point(352, 64);
            this.lblMonth.Name = "lblMonth";
            this.lblMonth.Size = new System.Drawing.Size(55, 20);
            this.lblMonth.TabIndex = 10;
            // 
            // dtpMonth
            // 
            this.dtpMonth.Checked = false;
            this.dtpMonth.CustomFormat = "MMMM yyyy";
            this.dtpMonth.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpMonth.ShowCheckBox = true;
            this.dtpMonth.ValueChanged += new System.EventHandler(this.Filter_Changed);
            this.dtpMonth.Location = new System.Drawing.Point(409, 61);
            this.dtpMonth.Name = "dtpMonth";
            this.dtpMonth.Size = new System.Drawing.Size(190, 25);
            this.dtpMonth.TabIndex = 11;
            // 
            // lblClass
            // 
            this.lblClass.Text = "Class";
            this.lblClass.Location = new System.Drawing.Point(352, 64);
            this.lblClass.Name = "lblClass";
            this.lblClass.Size = new System.Drawing.Size(55, 20);
            this.lblClass.TabIndex = 12;
            // 
            // cmbClass
            // 
            this.cmbClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClass.Items.AddRange(new object[] {"All classes"});
            this.cmbClass.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            this.cmbClass.Location = new System.Drawing.Point(409, 61);
            this.cmbClass.Name = "cmbClass";
            this.cmbClass.Size = new System.Drawing.Size(190, 25);
            this.cmbClass.TabIndex = 13;
            // 
            // lblCount
            // 
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lblCount.Location = new System.Drawing.Point(620, 64);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(460, 20);
            this.lblCount.TabIndex = 14;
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
            this.grid.Location = new System.Drawing.Point(20, 100);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(1060, 464);
            this.grid.TabIndex = 15;
            // 
            // pnlButtons
            // 
            this.pnlButtons.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.pnlButtons.Controls.Add(this.btnAdd);
            this.pnlButtons.Controls.Add(this.btnPrint);
            this.pnlButtons.Controls.Add(this.btnDelete);
            this.pnlButtons.Controls.Add(this.btnDeleteAll);
            this.pnlButtons.Location = new System.Drawing.Point(17, 578);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(1066, 48);
            this.pnlButtons.TabIndex = 16;
            // 
            // btnAdd
            // 
            this.btnAdd.Text = "Add service";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.btnAdd.Location = new System.Drawing.Point(0, 0);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(130, 34);
            this.btnAdd.TabIndex = 17;
            // 
            // btnPrint
            // 
            this.btnPrint.Text = "Print list";
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            this.btnPrint.Location = new System.Drawing.Point(0, 0);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(110, 34);
            this.btnPrint.TabIndex = 18;
            // 
            // btnDelete
            // 
            this.btnDelete.Text = "Delete record";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.btnDelete.Location = new System.Drawing.Point(0, 0);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(130, 34);
            this.btnDelete.TabIndex = 19;
            // 
            // btnDeleteAll
            // 
            this.btnDeleteAll.Text = "Delete all";
            this.btnDeleteAll.UseVisualStyleBackColor = true;
            this.btnDeleteAll.Click += new System.EventHandler(this.btnDeleteAll_Click);
            this.btnDeleteAll.Location = new System.Drawing.Point(0, 0);
            this.btnDeleteAll.Name = "btnDeleteAll";
            this.btnDeleteAll.Size = new System.Drawing.Size(110, 34);
            this.btnDeleteAll.TabIndex = 20;
            // 
            // MinistriesForm
            // 
            this.AcceptButton = this.btnAdd;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Controls.Add(this.tabs);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblMonth);
            this.Controls.Add(this.dtpMonth);
            this.Controls.Add(this.lblClass);
            this.Controls.Add(this.cmbClass);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.pnlButtons);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(960, 560);
            this.Name = "MinistriesForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ministries";
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tabServices;
        private System.Windows.Forms.TabPage tabAbsences;
        private System.Windows.Forms.TabPage tabBaptisms;
        private System.Windows.Forms.TabPage tabConverts;
        private System.Windows.Forms.TabPage tabDeaths;
        private System.Windows.Forms.TabPage tabTeachers;
        private System.Windows.Forms.TabPage tabSummary;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblMonth;
        private System.Windows.Forms.DateTimePicker dtpMonth;
        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.ComboBox cmbClass;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.FlowLayoutPanel pnlButtons;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnDeleteAll;
    }
}
