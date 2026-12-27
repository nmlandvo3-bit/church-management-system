namespace Church_Management_System.ChurchMemberFiles.ManageAssets
{
    partial class AssetsForm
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
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnPrint = new System.Windows.Forms.Button();
            this.tabs = new System.Windows.Forms.TabControl();
            this.tabItems = new System.Windows.Forms.TabPage();
            this.tabLoans = new System.Windows.Forms.TabPage();
            this.tabReturns = new System.Windows.Forms.TabPage();
            this.tabDamage = new System.Windows.Forms.TabPage();
            this.tabHistory = new System.Windows.Forms.TabPage();
            this.grid = new System.Windows.Forms.DataGridView();
            this.lblTotals = new System.Windows.Forms.Label();
            this.pnlButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnStock = new System.Windows.Forms.Button();
            this.btnLend = new System.Windows.Forms.Button();
            this.btnReturn = new System.Windows.Forms.Button();
            this.btnDamage = new System.Windows.Forms.Button();
            this.btnRemoveStock = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnDeleteAll = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            // 
            // lblCategory
            // 
            this.lblCategory.Text = "Category";
            this.lblCategory.Location = new System.Drawing.Point(20, 20);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(75, 20);
            this.lblCategory.TabIndex = 0;
            // 
            // cmbCategory
            // 
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            this.cmbCategory.Location = new System.Drawing.Point(100, 17);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(170, 25);
            this.cmbCategory.TabIndex = 1;
            // 
            // lblSearch
            // 
            this.lblSearch.Text = "Search name, code or date";
            this.lblSearch.Location = new System.Drawing.Point(290, 20);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(195, 20);
            this.lblSearch.TabIndex = 2;
            // 
            // txtSearch
            // 
            this.txtSearch.TextChanged += new System.EventHandler(this.Filter_Changed);
            this.txtSearch.Location = new System.Drawing.Point(490, 17);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(250, 25);
            this.txtSearch.TabIndex = 3;
            // 
            // btnPrint
            // 
            this.btnPrint.Text = "Print";
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            this.btnPrint.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnPrint.Location = new System.Drawing.Point(960, 13);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(120, 34);
            this.btnPrint.TabIndex = 4;
            // 
            // tabs
            // 
            this.tabs.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.tabs.Controls.Add(this.tabItems);
            this.tabs.Controls.Add(this.tabLoans);
            this.tabs.Controls.Add(this.tabReturns);
            this.tabs.Controls.Add(this.tabDamage);
            this.tabs.Controls.Add(this.tabHistory);
            this.tabs.SelectedIndex = 0;
            this.tabs.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            this.tabs.Location = new System.Drawing.Point(20, 60);
            this.tabs.Name = "tabs";
            this.tabs.Size = new System.Drawing.Size(1060, 30);
            this.tabs.TabIndex = 5;
            // 
            // tabItems
            // 
            this.tabItems.Text = "Items and stock";
            this.tabItems.Name = "tabItems";
            this.tabItems.TabIndex = 6;
            // 
            // tabLoans
            // 
            this.tabLoans.Text = "On loan";
            this.tabLoans.Name = "tabLoans";
            this.tabLoans.TabIndex = 7;
            // 
            // tabReturns
            // 
            this.tabReturns.Text = "Returned";
            this.tabReturns.Name = "tabReturns";
            this.tabReturns.TabIndex = 8;
            // 
            // tabDamage
            // 
            this.tabDamage.Text = "Damaged";
            this.tabDamage.Name = "tabDamage";
            this.tabDamage.TabIndex = 9;
            // 
            // tabHistory
            // 
            this.tabHistory.Text = "Loan history";
            this.tabHistory.Name = "tabHistory";
            this.tabHistory.TabIndex = 10;
            // 
            // grid
            // 
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.BackgroundColor = System.Drawing.Color.White;
            this.grid.MultiSelect = false;
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Location = new System.Drawing.Point(20, 90);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(1060, 430);
            this.grid.TabIndex = 11;
            // 
            // lblTotals
            // 
            this.lblTotals.Text = "";
            this.lblTotals.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblTotals.Location = new System.Drawing.Point(20, 530);
            this.lblTotals.Name = "lblTotals";
            this.lblTotals.Size = new System.Drawing.Size(1060, 22);
            this.lblTotals.TabIndex = 12;
            // 
            // pnlButtons
            // 
            this.pnlButtons.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.pnlButtons.Controls.Add(this.btnNew);
            this.pnlButtons.Controls.Add(this.btnStock);
            this.pnlButtons.Controls.Add(this.btnLend);
            this.pnlButtons.Controls.Add(this.btnReturn);
            this.pnlButtons.Controls.Add(this.btnDamage);
            this.pnlButtons.Controls.Add(this.btnRemoveStock);
            this.pnlButtons.Controls.Add(this.btnDelete);
            this.pnlButtons.Controls.Add(this.btnDeleteAll);
            this.pnlButtons.Location = new System.Drawing.Point(17, 558);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(1066, 76);
            this.pnlButtons.TabIndex = 13;
            // 
            // btnNew
            // 
            this.btnNew.Text = "New item";
            this.btnNew.UseVisualStyleBackColor = true;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            this.btnNew.Location = new System.Drawing.Point(0, 0);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(110, 34);
            this.btnNew.TabIndex = 14;
            // 
            // btnStock
            // 
            this.btnStock.Text = "Add stock";
            this.btnStock.UseVisualStyleBackColor = true;
            this.btnStock.Click += new System.EventHandler(this.btnStock_Click);
            this.btnStock.Location = new System.Drawing.Point(0, 0);
            this.btnStock.Name = "btnStock";
            this.btnStock.Size = new System.Drawing.Size(110, 34);
            this.btnStock.TabIndex = 15;
            // 
            // btnLend
            // 
            this.btnLend.Text = "Lend";
            this.btnLend.UseVisualStyleBackColor = true;
            this.btnLend.Click += new System.EventHandler(this.btnLend_Click);
            this.btnLend.Location = new System.Drawing.Point(0, 0);
            this.btnLend.Name = "btnLend";
            this.btnLend.Size = new System.Drawing.Size(110, 34);
            this.btnLend.TabIndex = 16;
            // 
            // btnReturn
            // 
            this.btnReturn.Text = "Record return";
            this.btnReturn.UseVisualStyleBackColor = true;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            this.btnReturn.Location = new System.Drawing.Point(0, 0);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(130, 34);
            this.btnReturn.TabIndex = 17;
            // 
            // btnDamage
            // 
            this.btnDamage.Text = "Record damage";
            this.btnDamage.UseVisualStyleBackColor = true;
            this.btnDamage.Click += new System.EventHandler(this.btnDamage_Click);
            this.btnDamage.Location = new System.Drawing.Point(0, 0);
            this.btnDamage.Name = "btnDamage";
            this.btnDamage.Size = new System.Drawing.Size(130, 34);
            this.btnDamage.TabIndex = 18;
            // 
            // btnRemoveStock
            // 
            this.btnRemoveStock.Text = "Remove stock";
            this.btnRemoveStock.UseVisualStyleBackColor = true;
            this.btnRemoveStock.Click += new System.EventHandler(this.btnRemoveStock_Click);
            this.btnRemoveStock.Location = new System.Drawing.Point(0, 0);
            this.btnRemoveStock.Name = "btnRemoveStock";
            this.btnRemoveStock.Size = new System.Drawing.Size(130, 34);
            this.btnRemoveStock.TabIndex = 19;
            // 
            // btnDelete
            // 
            this.btnDelete.Text = "Delete item";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.btnDelete.Location = new System.Drawing.Point(0, 0);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(120, 34);
            this.btnDelete.TabIndex = 20;
            // 
            // btnDeleteAll
            // 
            this.btnDeleteAll.Text = "Delete all";
            this.btnDeleteAll.UseVisualStyleBackColor = true;
            this.btnDeleteAll.Click += new System.EventHandler(this.btnDeleteAll_Click);
            this.btnDeleteAll.Location = new System.Drawing.Point(0, 0);
            this.btnDeleteAll.Name = "btnDeleteAll";
            this.btnDeleteAll.Size = new System.Drawing.Size(140, 34);
            this.btnDeleteAll.TabIndex = 21;
            // 
            // AssetsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.cmbCategory);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.tabs);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.lblTotals);
            this.Controls.Add(this.pnlButtons);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(900, 480);
            this.Name = "AssetsForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Church assets";
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tabItems;
        private System.Windows.Forms.TabPage tabLoans;
        private System.Windows.Forms.TabPage tabReturns;
        private System.Windows.Forms.TabPage tabDamage;
        private System.Windows.Forms.TabPage tabHistory;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Label lblTotals;
        private System.Windows.Forms.FlowLayoutPanel pnlButtons;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnStock;
        private System.Windows.Forms.Button btnLend;
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.Button btnDamage;
        private System.Windows.Forms.Button btnRemoveStock;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnDeleteAll;
    }
}
