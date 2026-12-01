namespace InventorySystem.Forms.Staff {
    partial class StaffDashboardControl {
        private TableLayoutPanel pageLayout;
        private Panel pnlPageHeader;
        private Label StaffPageTitle;
        private Label lblPageDescription;
        private TableLayoutPanel metricsLayout;
        private Panel pnlMetric1;
        private Label lblProductsTitle;
        private Label lblTotalProducts;
        private Panel pnlMetric2;
        private Label lblLowStockTitle;
        private Label lblLowStock;
        private Panel pnlMetric3;
        private Label lblMovementsTitle;
        private Label lblTransactions;
        private Panel pnlFilters;
        private TableLayoutPanel filterLayout;
        private Label lblSearch;
        private TextBox txtSearch;
        private FlowLayoutPanel filterActions;
        private Button btnRefresh;
        private Button btnSearch;
        private DataGridView dgvTransactions;
        private DataGridViewTextBoxColumn ProductID;
        private DataGridViewTextBoxColumn MovementType;
        private DataGridViewTextBoxColumn Quantity;
        private DataGridViewTextBoxColumn StorageLocation;
        private DataGridViewTextBoxColumn ReferenceNo;
        private DataGridViewTextBoxColumn CreatedBy;
        private Panel pnlTransactions;
        private Panel pnlTransactionsHeader;
        private Label lblTransactionsHeader;

        private void InitializeComponent()
        {
            pageLayout = new TableLayoutPanel();
            pnlPageHeader = new Panel();
            StaffPageTitle = new Label();
            lblPageDescription = new Label();
            metricsLayout = new TableLayoutPanel();
            pnlMetric1 = new Panel();
            lblProductsTitle = new Label();
            lblTotalProducts = new Label();
            pnlMetric2 = new Panel();
            lblLowStockTitle = new Label();
            lblLowStock = new Label();
            pnlMetric3 = new Panel();
            lblMovementsTitle = new Label();
            lblTransactions = new Label();
            pnlFilters = new Panel();
            filterLayout = new TableLayoutPanel();
            lblSearch = new Label();
            txtSearch = new TextBox();
            filterActions = new FlowLayoutPanel();
            btnRefresh = new Button();
            btnSearch = new Button();
            dgvTransactions = new DataGridView();
            ProductID = new DataGridViewTextBoxColumn();
            MovementType = new DataGridViewTextBoxColumn();
            Quantity = new DataGridViewTextBoxColumn();
            StorageLocation = new DataGridViewTextBoxColumn();
            ReferenceNo = new DataGridViewTextBoxColumn();
            CreatedBy = new DataGridViewTextBoxColumn();
            pnlTransactions = new Panel();
            pnlTransactionsHeader = new Panel();
            lblTransactionsHeader = new Label();

            SuspendLayout();
            pageLayout.SuspendLayout();
            pnlPageHeader.SuspendLayout();
            metricsLayout.SuspendLayout();
            pnlMetric1.SuspendLayout();
            pnlMetric2.SuspendLayout();
            pnlMetric3.SuspendLayout();
            pnlFilters.SuspendLayout();
            filterLayout.SuspendLayout();
            filterActions.SuspendLayout();
            pnlTransactions.SuspendLayout();
            pnlTransactionsHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize) dgvTransactions).BeginInit();

            pageLayout.Name = "pageLayout";
            pageLayout.ColumnCount = 1;
            pageLayout.RowCount = 4;
            pageLayout.Margin = new Padding(0);
            pageLayout.Dock = DockStyle.Fill;

            pnlPageHeader.Name = "pnlPageHeader";
            pnlPageHeader.Dock = DockStyle.Fill;
            pnlPageHeader.Margin = new Padding(0, 0, 0, 14);
            pnlPageHeader.BackColor = Color.FromArgb(255, 248, 246);

            StaffPageTitle.Name = "StaffPageTitle";
            StaffPageTitle.Text = "Dashboard";
            StaffPageTitle.AutoSize = true;
            StaffPageTitle.ForeColor = Color.FromArgb(111, 20, 33);
            StaffPageTitle.Location = new Point(10, 10);
            StaffPageTitle.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);

            lblPageDescription.Name = "lblPageDescription";
            lblPageDescription.Text = "Review stock levels and recent movements.";
            lblPageDescription.AutoSize = true;
            lblPageDescription.ForeColor = Color.FromArgb(86, 48, 44);
            lblPageDescription.Location = new Point(11, 48);
            lblPageDescription.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            metricsLayout.Name = "metricsLayout";
            metricsLayout.ColumnCount = 3;
            metricsLayout.RowCount = 1;
            metricsLayout.Margin = new Padding(0, 0, 0, 14);
            metricsLayout.Dock = DockStyle.Fill;

            pnlMetric1.Name = "pnlMetric1";
            pnlMetric1.Dock = DockStyle.Fill;
            pnlMetric1.Margin = new Padding(0, 0, 12, 0);
            pnlMetric1.BackColor = Color.FromArgb(243, 182, 182);
            pnlMetric1.BorderStyle = BorderStyle.FixedSingle;

            lblProductsTitle.Name = "lblProductsTitle";
            lblProductsTitle.Text = "Total Products";
            lblProductsTitle.AutoSize = true;
            lblProductsTitle.ForeColor = Color.FromArgb(111, 20, 33);
            lblProductsTitle.Location = new Point(14, 10);
            lblProductsTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            lblTotalProducts.Name = "lblTotalProducts";
            lblTotalProducts.Text = "0";
            lblTotalProducts.AutoSize = true;
            lblTotalProducts.ForeColor = Color.FromArgb(111, 20, 33);
            lblTotalProducts.Location = new Point(13, 32);
            lblTotalProducts.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);

            pnlMetric2.Name = "pnlMetric2";
            pnlMetric2.Dock = DockStyle.Fill;
            pnlMetric2.Margin = new Padding(0, 0, 12, 0);
            pnlMetric2.BackColor = Color.FromArgb(243, 182, 182);
            pnlMetric2.BorderStyle = BorderStyle.FixedSingle;

            lblLowStockTitle.Name = "lblLowStockTitle";
            lblLowStockTitle.Text = "Low Stock";
            lblLowStockTitle.AutoSize = true;
            lblLowStockTitle.ForeColor = Color.FromArgb(111, 20, 33);
            lblLowStockTitle.Location = new Point(14, 10);
            lblLowStockTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            lblLowStock.Name = "lblLowStock";
            lblLowStock.Text = "0";
            lblLowStock.AutoSize = true;
            lblLowStock.ForeColor = Color.FromArgb(111, 20, 33);
            lblLowStock.Location = new Point(13, 32);
            lblLowStock.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);

            pnlMetric3.Name = "pnlMetric3";
            pnlMetric3.Dock = DockStyle.Fill;
            pnlMetric3.Margin = new Padding(0, 0, 0, 0);
            pnlMetric3.BackColor = Color.FromArgb(243, 182, 182);
            pnlMetric3.BorderStyle = BorderStyle.FixedSingle;

            lblMovementsTitle.Name = "lblMovementsTitle";
            lblMovementsTitle.Text = "Transactions Today";
            lblMovementsTitle.AutoSize = true;
            lblMovementsTitle.ForeColor = Color.FromArgb(111, 20, 33);
            lblMovementsTitle.Location = new Point(14, 10);
            lblMovementsTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            lblTransactions.Name = "lblTransactions";
            lblTransactions.Text = "0";
            lblTransactions.AutoSize = true;
            lblTransactions.ForeColor = Color.FromArgb(111, 20, 33);
            lblTransactions.Location = new Point(13, 32);
            lblTransactions.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);

            pnlFilters.Name = "pnlFilters";
            pnlFilters.Dock = DockStyle.Fill;
            pnlFilters.Margin = new Padding(0, 0, 0, 14);
            pnlFilters.Padding = new Padding(12, 7, 12, 7);
            pnlFilters.BorderStyle = BorderStyle.FixedSingle;
            pnlFilters.BackColor = Color.FromArgb(243, 182, 182);

            filterLayout.Name = "filterLayout";
            filterLayout.ColumnCount = 2;
            filterLayout.RowCount = 2;
            filterLayout.Margin = new Padding(0);
            filterLayout.Dock = DockStyle.Fill;

            lblSearch.Name = "lblSearch";
            lblSearch.Text = "Search movements";
            lblSearch.AutoSize = true;
            lblSearch.ForeColor = Color.FromArgb(52, 30, 31);
            lblSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSearch.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            lblSearch.Margin = new Padding(3, 0, 0, 1);

            txtSearch.Name = "txtSearch";
            txtSearch.ForeColor = Color.FromArgb(52, 30, 31);
            txtSearch.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtSearch.Margin = new Padding(4, 3, 10, 2);
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.PlaceholderText = "Reference or remarks";

            filterActions.Name = "filterActions";
            filterActions.Dock = DockStyle.Fill;
            filterActions.Margin = new Padding(0);
            filterActions.FlowDirection = FlowDirection.RightToLeft;
            filterActions.WrapContents = false;
            filterActions.Padding = new Padding(0, 1, 0, 0);

            btnRefresh.Name = "btnRefresh";
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.FlatAppearance.BorderSize = 1;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(221, 171, 161);
            btnRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 224, 220);
            btnRefresh.BackColor = Color.White;
            btnRefresh.ForeColor = Color.FromArgb(142, 21, 35);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnRefresh.Size = new Size(110, 31);
            btnRefresh.Margin = new Padding(8, 2, 0, 2);

            btnSearch.Name = "btnSearch";
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatAppearance.BorderColor = Color.FromArgb(142, 21, 35);
            btnSearch.FlatAppearance.MouseOverBackColor = Color.FromArgb(166, 55, 37);
            btnSearch.BackColor = Color.FromArgb(142, 21, 35);
            btnSearch.ForeColor = Color.White;
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnSearch.Size = new Size(105, 31);
            btnSearch.Margin = new Padding(8, 2, 0, 2);

            dgvTransactions.Name = "dgvTransactions";
            dgvTransactions.AllowUserToAddRows = false;
            dgvTransactions.AllowUserToDeleteRows = false;
            dgvTransactions.AllowUserToResizeRows = false;
            dgvTransactions.AutoGenerateColumns = false;
            dgvTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTransactions.BackgroundColor = Color.White;
            dgvTransactions.GridColor = Color.FromArgb(221, 171, 161);
            dgvTransactions.BorderStyle = BorderStyle.None;
            dgvTransactions.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvTransactions.ColumnHeadersHeight = 36;
            dgvTransactions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTransactions.EnableHeadersVisualStyles = false;
            dgvTransactions.MultiSelect = false;
            dgvTransactions.ReadOnly = true;
            dgvTransactions.RowHeadersVisible = false;
            dgvTransactions.RowTemplate.Height = 30;
            dgvTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTransactions.Dock = DockStyle.Fill;
            dgvTransactions.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(250, 224, 220);
            dgvTransactions.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(52, 30, 31);
            dgvTransactions.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 224, 220);
            dgvTransactions.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(52, 30, 31);
            dgvTransactions.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvTransactions.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvTransactions.DefaultCellStyle.ForeColor = Color.FromArgb(52, 30, 31);
            dgvTransactions.DefaultCellStyle.BackColor = Color.White;
            dgvTransactions.DefaultCellStyle.SelectionBackColor = Color.FromArgb(142, 21, 35);
            dgvTransactions.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvTransactions.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 248, 246);
            dgvTransactions.DefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular);

            ProductID.Name = "ProductID";
            ProductID.HeaderText = "Product ID";
            ProductID.FillWeight = 88F;
            ProductID.MinimumWidth = 54;
            ProductID.ReadOnly = true;

            MovementType.Name = "MovementType";
            MovementType.HeaderText = "Type";
            MovementType.FillWeight = 95F;
            MovementType.MinimumWidth = 54;
            MovementType.ReadOnly = true;

            Quantity.Name = "Quantity";
            Quantity.HeaderText = "Quantity";
            Quantity.FillWeight = 88F;
            Quantity.MinimumWidth = 54;
            Quantity.ReadOnly = true;
            Quantity.DefaultCellStyle.Format = "0.###";
            Quantity.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            StorageLocation.Name = "StorageLocation";
            StorageLocation.HeaderText = "Location";
            StorageLocation.FillWeight = 130F;
            StorageLocation.MinimumWidth = 54;
            StorageLocation.ReadOnly = true;

            ReferenceNo.Name = "ReferenceNo";
            ReferenceNo.HeaderText = "Reference";
            ReferenceNo.FillWeight = 145F;
            ReferenceNo.MinimumWidth = 54;
            ReferenceNo.ReadOnly = true;

            CreatedBy.Name = "CreatedBy";
            CreatedBy.HeaderText = "Creator ID";
            CreatedBy.FillWeight = 94F;
            CreatedBy.MinimumWidth = 54;
            CreatedBy.ReadOnly = true;

            pnlTransactions.Name = "pnlTransactions";
            pnlTransactions.Dock = DockStyle.Fill;
            pnlTransactions.Margin = new Padding(0);
            pnlTransactions.BackColor = Color.White;
            pnlTransactions.BorderStyle = BorderStyle.FixedSingle;

            pnlTransactionsHeader.Name = "pnlTransactionsHeader";
            pnlTransactionsHeader.Dock = DockStyle.Top;
            pnlTransactionsHeader.Height = 40;
            pnlTransactionsHeader.BackColor = Color.FromArgb(142, 21, 35);

            lblTransactionsHeader.Name = "lblTransactionsHeader";
            lblTransactionsHeader.Text = "Recent Transactions";
            lblTransactionsHeader.AutoSize = true;
            lblTransactionsHeader.ForeColor = Color.White;
            lblTransactionsHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTransactionsHeader.Location = new Point(12, 8);

            pageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 89F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 101F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 81F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlPageHeader.Controls.Add(StaffPageTitle);
            pnlPageHeader.Controls.Add(lblPageDescription);
            pageLayout.Controls.Add(pnlPageHeader, 0, 0);
            Controls.Add(pageLayout);
            metricsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333333333333336F));
            metricsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333333333333336F));
            metricsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333333333333336F));
            metricsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlMetric1.Controls.Add(lblProductsTitle);
            pnlMetric1.Controls.Add(lblTotalProducts);
            metricsLayout.Controls.Add(pnlMetric1, 0, 0);
            pnlMetric2.Controls.Add(lblLowStockTitle);
            pnlMetric2.Controls.Add(lblLowStock);
            metricsLayout.Controls.Add(pnlMetric2, 1, 0);
            pnlMetric3.Controls.Add(lblMovementsTitle);
            pnlMetric3.Controls.Add(lblTransactions);
            metricsLayout.Controls.Add(pnlMetric3, 2, 0);
            pageLayout.Controls.Add(metricsLayout, 0, 1);
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 236F));
            filterLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 19F));
            filterLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            pnlFilters.Controls.Add(filterLayout);
            filterLayout.Controls.Add(lblSearch, 0, 0);
            filterLayout.Controls.Add(txtSearch, 0, 1);
            btnRefresh.Click += btnRefresh_Click;
            filterActions.Controls.Add(btnRefresh);
            btnSearch.Click += btnSearch_Click;
            filterActions.Controls.Add(btnSearch);
            filterLayout.Controls.Add(filterActions, 1, 1);
            pageLayout.Controls.Add(pnlFilters, 0, 2);
            dgvTransactions.Columns.AddRange(new DataGridViewColumn[] { ProductID, MovementType, Quantity, StorageLocation, ReferenceNo, CreatedBy });
            pnlTransactionsHeader.Controls.Add(lblTransactionsHeader);
            pnlTransactions.Controls.Add(dgvTransactions);
            pnlTransactions.Controls.Add(pnlTransactionsHeader);
            pageLayout.Controls.Add(pnlTransactions, 0, 3);

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 246);
            Dock = DockStyle.Fill;
            Padding = new Padding(12, 14, 12, 12);
            MinimumSize = new Size(820, 555);
            Size = new Size(1004, 636);
            Name = "StaffDashboardControl";
            Load += DashboardControl_Load;
            ((System.ComponentModel.ISupportInitialize) dgvTransactions).EndInit();
            pnlTransactionsHeader.ResumeLayout(false);
            pnlTransactions.ResumeLayout(false);
            filterActions.ResumeLayout(false);
            filterLayout.ResumeLayout(false);
            pnlFilters.ResumeLayout(false);
            pnlMetric3.ResumeLayout(false);
            pnlMetric2.ResumeLayout(false);
            pnlMetric1.ResumeLayout(false);
            metricsLayout.ResumeLayout(false);
            pnlPageHeader.ResumeLayout(false);
            pageLayout.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
