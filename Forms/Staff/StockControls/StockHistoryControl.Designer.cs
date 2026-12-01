namespace InventorySystem.Forms.Staff {
    partial class StockHistoryControl {
        private TableLayoutPanel pageLayout;
        private Panel pnlPageHeader;
        private Label StaffPageTitle;
        private Label lblPageDescription;
        private Panel pnlFilters;
        private TableLayoutPanel filterLayout;
        private Label lblSearch;
        private TextBox ProductSearch;
        private Label lblCategory;
        private ComboBox ProdCategory;
        private Label lblMovementType;
        private ComboBox Movement;
        private Label lblCreatedBy;
        private ComboBox cbxCreatedBy;
        private FlowLayoutPanel filterActions;
        private Button btnSearch;
        private Button btnStockOutClear;
        private DataGridView dgvTransactionLedger;
        private DataGridViewTextBoxColumn colMovementId;
        private DataGridViewTextBoxColumn colCreatedAt;
        private DataGridViewTextBoxColumn colProductName;
        private DataGridViewTextBoxColumn colCategoryName;
        private DataGridViewTextBoxColumn colMovementType;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colLocation;
        private DataGridViewTextBoxColumn colReference;
        private DataGridViewTextBoxColumn colRemarks;
        private DataGridViewTextBoxColumn colCreatedBy;
        private Panel pnlLedger;
        private Panel pnlLedgerHeader;
        private Label lblLedger;

        private void InitializeComponent()
        {
            pageLayout = new TableLayoutPanel();
            pnlPageHeader = new Panel();
            StaffPageTitle = new Label();
            lblPageDescription = new Label();
            pnlFilters = new Panel();
            filterLayout = new TableLayoutPanel();
            lblSearch = new Label();
            ProductSearch = new TextBox();
            lblCategory = new Label();
            ProdCategory = new ComboBox();
            lblMovementType = new Label();
            Movement = new ComboBox();
            lblCreatedBy = new Label();
            cbxCreatedBy = new ComboBox();
            filterActions = new FlowLayoutPanel();
            btnSearch = new Button();
            btnStockOutClear = new Button();
            dgvTransactionLedger = new DataGridView();
            colMovementId = new DataGridViewTextBoxColumn();
            colCreatedAt = new DataGridViewTextBoxColumn();
            colProductName = new DataGridViewTextBoxColumn();
            colCategoryName = new DataGridViewTextBoxColumn();
            colMovementType = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colLocation = new DataGridViewTextBoxColumn();
            colReference = new DataGridViewTextBoxColumn();
            colRemarks = new DataGridViewTextBoxColumn();
            colCreatedBy = new DataGridViewTextBoxColumn();
            pnlLedger = new Panel();
            pnlLedgerHeader = new Panel();
            lblLedger = new Label();

            SuspendLayout();
            pageLayout.SuspendLayout();
            pnlPageHeader.SuspendLayout();
            pnlFilters.SuspendLayout();
            filterLayout.SuspendLayout();
            filterActions.SuspendLayout();
            pnlLedger.SuspendLayout();
            pnlLedgerHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize) dgvTransactionLedger).BeginInit();

            pageLayout.Name = "pageLayout";
            pageLayout.ColumnCount = 1;
            pageLayout.RowCount = 3;
            pageLayout.Margin = new Padding(0);
            pageLayout.Dock = DockStyle.Fill;

            pnlPageHeader.Name = "pnlPageHeader";
            pnlPageHeader.Dock = DockStyle.Fill;
            pnlPageHeader.Margin = new Padding(0, 0, 0, 14);
            pnlPageHeader.BackColor = Color.FromArgb(255, 248, 246);

            StaffPageTitle.Name = "StaffPageTitle";
            StaffPageTitle.Text = "Stock History";
            StaffPageTitle.AutoSize = true;
            StaffPageTitle.ForeColor = Color.FromArgb(111, 20, 33);
            StaffPageTitle.Location = new Point(10, 10);
            StaffPageTitle.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);

            lblPageDescription.Name = "lblPageDescription";
            lblPageDescription.Text = "Find and review stock movements.";
            lblPageDescription.AutoSize = true;
            lblPageDescription.ForeColor = Color.FromArgb(86, 48, 44);
            lblPageDescription.Location = new Point(11, 48);
            lblPageDescription.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            pnlFilters.Name = "pnlFilters";
            pnlFilters.Dock = DockStyle.Fill;
            pnlFilters.Margin = new Padding(0, 0, 0, 14);
            pnlFilters.Padding = new Padding(12, 7, 12, 7);
            pnlFilters.BorderStyle = BorderStyle.FixedSingle;
            pnlFilters.BackColor = Color.FromArgb(243, 182, 182);

            filterLayout.Name = "filterLayout";
            filterLayout.ColumnCount = 4;
            filterLayout.RowCount = 3;
            filterLayout.Margin = new Padding(0);
            filterLayout.Dock = DockStyle.Fill;

            lblSearch.Name = "lblSearch";
            lblSearch.Text = "Product or reference";
            lblSearch.AutoSize = true;
            lblSearch.ForeColor = Color.FromArgb(52, 30, 31);
            lblSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSearch.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            lblSearch.Margin = new Padding(3, 0, 0, 1);

            ProductSearch.Name = "ProductSearch";
            ProductSearch.ForeColor = Color.FromArgb(52, 30, 31);
            ProductSearch.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            ProductSearch.Margin = new Padding(4, 3, 10, 2);
            ProductSearch.Dock = DockStyle.Fill;
            ProductSearch.MaxLength = 100;
            ProductSearch.PlaceholderText = "Name, reference, or remarks";

            lblCategory.Name = "lblCategory";
            lblCategory.Text = "Category";
            lblCategory.AutoSize = true;
            lblCategory.ForeColor = Color.FromArgb(52, 30, 31);
            lblCategory.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCategory.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            lblCategory.Margin = new Padding(3, 0, 0, 1);

            ProdCategory.Name = "ProdCategory";
            ProdCategory.ForeColor = Color.FromArgb(52, 30, 31);
            ProdCategory.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            ProdCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            ProdCategory.FlatStyle = FlatStyle.Standard;
            ProdCategory.Margin = new Padding(4, 3, 10, 2);
            ProdCategory.Dock = DockStyle.Fill;

            lblMovementType.Name = "lblMovementType";
            lblMovementType.Text = "Movement type";
            lblMovementType.AutoSize = true;
            lblMovementType.ForeColor = Color.FromArgb(52, 30, 31);
            lblMovementType.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMovementType.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            lblMovementType.Margin = new Padding(3, 0, 0, 1);

            Movement.Name = "Movement";
            Movement.ForeColor = Color.FromArgb(52, 30, 31);
            Movement.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            Movement.DropDownStyle = ComboBoxStyle.DropDownList;
            Movement.FlatStyle = FlatStyle.Standard;
            Movement.Margin = new Padding(4, 3, 10, 2);
            Movement.Dock = DockStyle.Fill;

            lblCreatedBy.Name = "lblCreatedBy";
            lblCreatedBy.Text = "Created by";
            lblCreatedBy.AutoSize = true;
            lblCreatedBy.ForeColor = Color.FromArgb(52, 30, 31);
            lblCreatedBy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCreatedBy.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            lblCreatedBy.Margin = new Padding(3, 0, 0, 1);

            cbxCreatedBy.Name = "cbxCreatedBy";
            cbxCreatedBy.ForeColor = Color.FromArgb(52, 30, 31);
            cbxCreatedBy.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            cbxCreatedBy.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxCreatedBy.FlatStyle = FlatStyle.Standard;
            cbxCreatedBy.Margin = new Padding(4, 3, 10, 2);
            cbxCreatedBy.Dock = DockStyle.Fill;

            filterActions.Name = "filterActions";
            filterActions.Dock = DockStyle.Fill;
            filterActions.Margin = new Padding(0);
            filterActions.FlowDirection = FlowDirection.RightToLeft;
            filterActions.WrapContents = false;
            filterActions.Padding = new Padding(0, 1, 0, 0);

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

            btnStockOutClear.Name = "btnStockOutClear";
            btnStockOutClear.Text = "Clear";
            btnStockOutClear.UseVisualStyleBackColor = false;
            btnStockOutClear.FlatStyle = FlatStyle.Flat;
            btnStockOutClear.FlatAppearance.BorderSize = 1;
            btnStockOutClear.FlatAppearance.BorderColor = Color.FromArgb(221, 171, 161);
            btnStockOutClear.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 224, 220);
            btnStockOutClear.BackColor = Color.White;
            btnStockOutClear.ForeColor = Color.FromArgb(142, 21, 35);
            btnStockOutClear.Cursor = Cursors.Hand;
            btnStockOutClear.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnStockOutClear.Size = new Size(95, 31);
            btnStockOutClear.Margin = new Padding(8, 2, 0, 2);

            dgvTransactionLedger.Name = "dgvTransactionLedger";
            dgvTransactionLedger.AllowUserToAddRows = false;
            dgvTransactionLedger.AllowUserToDeleteRows = false;
            dgvTransactionLedger.AllowUserToResizeRows = false;
            dgvTransactionLedger.AutoGenerateColumns = false;
            dgvTransactionLedger.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTransactionLedger.BackgroundColor = Color.White;
            dgvTransactionLedger.GridColor = Color.FromArgb(221, 171, 161);
            dgvTransactionLedger.BorderStyle = BorderStyle.None;
            dgvTransactionLedger.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvTransactionLedger.ColumnHeadersHeight = 36;
            dgvTransactionLedger.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTransactionLedger.EnableHeadersVisualStyles = false;
            dgvTransactionLedger.MultiSelect = false;
            dgvTransactionLedger.ReadOnly = true;
            dgvTransactionLedger.RowHeadersVisible = false;
            dgvTransactionLedger.RowTemplate.Height = 30;
            dgvTransactionLedger.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTransactionLedger.Dock = DockStyle.Fill;
            dgvTransactionLedger.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(250, 224, 220);
            dgvTransactionLedger.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(52, 30, 31);
            dgvTransactionLedger.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 224, 220);
            dgvTransactionLedger.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(52, 30, 31);
            dgvTransactionLedger.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvTransactionLedger.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvTransactionLedger.DefaultCellStyle.ForeColor = Color.FromArgb(52, 30, 31);
            dgvTransactionLedger.DefaultCellStyle.BackColor = Color.White;
            dgvTransactionLedger.DefaultCellStyle.SelectionBackColor = Color.FromArgb(142, 21, 35);
            dgvTransactionLedger.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvTransactionLedger.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 248, 246);
            dgvTransactionLedger.DefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular);

            colMovementId.Name = "colMovementId";
            colMovementId.HeaderText = "ID";
            colMovementId.FillWeight = 50F;
            colMovementId.MinimumWidth = 54;
            colMovementId.ReadOnly = true;
            colMovementId.DataPropertyName = "MovementId";

            colCreatedAt.Name = "colCreatedAt";
            colCreatedAt.HeaderText = "Date and time";
            colCreatedAt.FillWeight = 142F;
            colCreatedAt.MinimumWidth = 54;
            colCreatedAt.ReadOnly = true;
            colCreatedAt.DataPropertyName = "CreatedAt";
            colCreatedAt.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";

            colProductName.Name = "colProductName";
            colProductName.HeaderText = "Product";
            colProductName.FillWeight = 144F;
            colProductName.MinimumWidth = 54;
            colProductName.ReadOnly = true;
            colProductName.DataPropertyName = "ProductName";

            colCategoryName.Name = "colCategoryName";
            colCategoryName.HeaderText = "Category";
            colCategoryName.FillWeight = 104F;
            colCategoryName.MinimumWidth = 54;
            colCategoryName.ReadOnly = true;
            colCategoryName.DataPropertyName = "CategoryName";

            colMovementType.Name = "colMovementType";
            colMovementType.HeaderText = "Type";
            colMovementType.FillWeight = 80F;
            colMovementType.MinimumWidth = 54;
            colMovementType.ReadOnly = true;
            colMovementType.DataPropertyName = "MovementType";

            colQuantity.Name = "colQuantity";
            colQuantity.HeaderText = "Quantity";
            colQuantity.FillWeight = 72F;
            colQuantity.MinimumWidth = 54;
            colQuantity.ReadOnly = true;
            colQuantity.DataPropertyName = "Quantity";
            colQuantity.DefaultCellStyle.Format = "0.###";
            colQuantity.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            colLocation.Name = "colLocation";
            colLocation.HeaderText = "Location";
            colLocation.FillWeight = 92F;
            colLocation.MinimumWidth = 54;
            colLocation.ReadOnly = true;
            colLocation.DataPropertyName = "StorageLocation";

            colReference.Name = "colReference";
            colReference.HeaderText = "Reference";
            colReference.FillWeight = 104F;
            colReference.MinimumWidth = 54;
            colReference.ReadOnly = true;
            colReference.DataPropertyName = "ReferenceNo";

            colRemarks.Name = "colRemarks";
            colRemarks.HeaderText = "Remarks";
            colRemarks.FillWeight = 136F;
            colRemarks.MinimumWidth = 54;
            colRemarks.ReadOnly = true;
            colRemarks.DataPropertyName = "Remarks";

            colCreatedBy.Name = "colCreatedBy";
            colCreatedBy.HeaderText = "Created by";
            colCreatedBy.FillWeight = 103F;
            colCreatedBy.MinimumWidth = 54;
            colCreatedBy.ReadOnly = true;
            colCreatedBy.DataPropertyName = "CreatedBy";

            pnlLedger.Name = "pnlLedger";
            pnlLedger.Dock = DockStyle.Fill;
            pnlLedger.Margin = new Padding(0);
            pnlLedger.BackColor = Color.White;
            pnlLedger.BorderStyle = BorderStyle.FixedSingle;

            pnlLedgerHeader.Name = "pnlLedgerHeader";
            pnlLedgerHeader.Dock = DockStyle.Top;
            pnlLedgerHeader.Height = 40;
            pnlLedgerHeader.BackColor = Color.FromArgb(142, 21, 35);

            lblLedger.Name = "lblLedger";
            lblLedger.Text = "Transaction Ledger";
            lblLedger.AutoSize = true;
            lblLedger.ForeColor = Color.White;
            lblLedger.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblLedger.Location = new Point(12, 8);

            pageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 89F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 118F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlPageHeader.Controls.Add(StaffPageTitle);
            pnlPageHeader.Controls.Add(lblPageDescription);
            pageLayout.Controls.Add(pnlPageHeader, 0, 0);
            Controls.Add(pageLayout);
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26F));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
            filterLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 19F));
            filterLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 31F));
            filterLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            pnlFilters.Controls.Add(filterLayout);
            filterLayout.Controls.Add(lblSearch, 0, 0);
            filterLayout.Controls.Add(ProductSearch, 0, 1);
            filterLayout.Controls.Add(lblCategory, 1, 0);
            filterLayout.Controls.Add(ProdCategory, 1, 1);
            filterLayout.Controls.Add(lblMovementType, 2, 0);
            filterLayout.Controls.Add(Movement, 2, 1);
            filterLayout.Controls.Add(lblCreatedBy, 3, 0);
            filterLayout.Controls.Add(cbxCreatedBy, 3, 1);
            Movement.Items.AddRange(new object[] { "All Types", "In", "Out", "AdjustIn", "AdjustOut" });
            ProductSearch.TextChanged += FilterChanged;
            ProdCategory.SelectedIndexChanged += FilterChanged;
            Movement.SelectedIndexChanged += FilterChanged;
            cbxCreatedBy.SelectedIndexChanged += FilterChanged;
            btnSearch.Click += btnSearch_Click;
            filterActions.Controls.Add(btnSearch);
            btnStockOutClear.Click += btnStockOutClear_Click;
            filterActions.Controls.Add(btnStockOutClear);
            filterLayout.Controls.Add(filterActions, 0, 2);
            filterLayout.SetColumnSpan(filterActions, 4);
            pageLayout.Controls.Add(pnlFilters, 0, 1);
            dgvTransactionLedger.Columns.AddRange(new DataGridViewColumn[] { colMovementId, colCreatedAt, colProductName, colCategoryName, colMovementType, colQuantity, colLocation, colReference, colRemarks, colCreatedBy });
            pnlLedgerHeader.Controls.Add(lblLedger);
            pnlLedger.Controls.Add(dgvTransactionLedger);
            pnlLedger.Controls.Add(pnlLedgerHeader);
            pageLayout.Controls.Add(pnlLedger, 0, 2);

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 246);
            Dock = DockStyle.Fill;
            Padding = new Padding(12, 14, 12, 12);
            MinimumSize = new Size(820, 555);
            Size = new Size(1004, 636);
            Name = "StockHistoryControl";
            Load += StockHistoryControl_Load;
            ((System.ComponentModel.ISupportInitialize) dgvTransactionLedger).EndInit();
            pnlLedgerHeader.ResumeLayout(false);
            pnlLedger.ResumeLayout(false);
            filterActions.ResumeLayout(false);
            filterLayout.ResumeLayout(false);
            pnlFilters.ResumeLayout(false);
            pnlPageHeader.ResumeLayout(false);
            pageLayout.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
