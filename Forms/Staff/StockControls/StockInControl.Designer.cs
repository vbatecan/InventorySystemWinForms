namespace InventorySystem.Forms.Staff {
    partial class StockInControl {
        private TableLayoutPanel pageLayout;
        private Panel pnlPageHeader;
        private Label StaffPageTitle;
        private Label lblPageDescription;
        private Panel pnlEntryBody;
        private TableLayoutPanel entryLayout;
        private Label lblProduct;
        private ComboBox cmbProducts;
        private Label lblQuantity;
        private NumericUpDown NumQuantity;
        private Label lblLocation;
        private TextBox txtLocation;
        private Label lblReference;
        private TextBox txtRefNo;
        private Label lblRemarks;
        private RichTextBox rtxtRemarks;
        private FlowLayoutPanel entryActions;
        private Button btnSaveStock;
        private Button btnClear;
        private Panel pnlEntry;
        private Panel pnlEntryHeader;
        private Label lblEntryHeader;
        private DataGridView dgvStockInLog;
        private DataGridViewTextBoxColumn MovementID;
        private DataGridViewTextBoxColumn ProductID;
        private DataGridViewTextBoxColumn MovementType;
        private DataGridViewTextBoxColumn Quantity;
        private DataGridViewTextBoxColumn StorageLocation;
        private DataGridViewTextBoxColumn Reference;
        private DataGridViewTextBoxColumn Remarks;
        private Panel pnlLog;
        private Panel pnlLogHeader;
        private Label lblLogHeader;

        private void InitializeComponent()
        {
            pageLayout = new TableLayoutPanel();
            pnlPageHeader = new Panel();
            StaffPageTitle = new Label();
            lblPageDescription = new Label();
            pnlEntryBody = new Panel();
            entryLayout = new TableLayoutPanel();
            lblProduct = new Label();
            cmbProducts = new ComboBox();
            lblQuantity = new Label();
            NumQuantity = new NumericUpDown();
            lblLocation = new Label();
            txtLocation = new TextBox();
            lblReference = new Label();
            txtRefNo = new TextBox();
            lblRemarks = new Label();
            rtxtRemarks = new RichTextBox();
            entryActions = new FlowLayoutPanel();
            btnSaveStock = new Button();
            btnClear = new Button();
            pnlEntry = new Panel();
            pnlEntryHeader = new Panel();
            lblEntryHeader = new Label();
            dgvStockInLog = new DataGridView();
            MovementID = new DataGridViewTextBoxColumn();
            ProductID = new DataGridViewTextBoxColumn();
            MovementType = new DataGridViewTextBoxColumn();
            Quantity = new DataGridViewTextBoxColumn();
            StorageLocation = new DataGridViewTextBoxColumn();
            Reference = new DataGridViewTextBoxColumn();
            Remarks = new DataGridViewTextBoxColumn();
            pnlLog = new Panel();
            pnlLogHeader = new Panel();
            lblLogHeader = new Label();

            SuspendLayout();
            pageLayout.SuspendLayout();
            pnlPageHeader.SuspendLayout();
            pnlEntryBody.SuspendLayout();
            entryLayout.SuspendLayout();
            entryActions.SuspendLayout();
            pnlEntry.SuspendLayout();
            pnlEntryHeader.SuspendLayout();
            pnlLog.SuspendLayout();
            pnlLogHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize) dgvStockInLog).BeginInit();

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
            StaffPageTitle.Text = "Stock In";
            StaffPageTitle.AutoSize = true;
            StaffPageTitle.ForeColor = Color.FromArgb(111, 20, 33);
            StaffPageTitle.Location = new Point(10, 10);
            StaffPageTitle.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);

            lblPageDescription.Name = "lblPageDescription";
            lblPageDescription.Text = "Record stock received into inventory.";
            lblPageDescription.AutoSize = true;
            lblPageDescription.ForeColor = Color.FromArgb(86, 48, 44);
            lblPageDescription.Location = new Point(11, 48);
            lblPageDescription.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            pnlEntryBody.Name = "pnlEntryBody";
            pnlEntryBody.Dock = DockStyle.Fill;
            pnlEntryBody.Margin = new Padding(0);
            pnlEntryBody.BackColor = Color.White;
            pnlEntryBody.Padding = new Padding(12, 7, 12, 8);

            entryLayout.Name = "entryLayout";
            entryLayout.ColumnCount = 4;
            entryLayout.RowCount = 5;
            entryLayout.Margin = new Padding(0);
            entryLayout.Dock = DockStyle.Fill;

            lblProduct.Name = "lblProduct";
            lblProduct.Text = "Product";
            lblProduct.AutoSize = true;
            lblProduct.ForeColor = Color.FromArgb(52, 30, 31);
            lblProduct.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblProduct.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            lblProduct.Margin = new Padding(3, 0, 0, 1);

            cmbProducts.Name = "cmbProducts";
            cmbProducts.ForeColor = Color.FromArgb(52, 30, 31);
            cmbProducts.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            cmbProducts.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProducts.FlatStyle = FlatStyle.Standard;
            cmbProducts.Margin = new Padding(4, 3, 10, 2);
            cmbProducts.Dock = DockStyle.Fill;
            cmbProducts.DisplayMember = "ProductName";
            cmbProducts.ValueMember = "ProductId";

            lblQuantity.Name = "lblQuantity";
            lblQuantity.Text = "Quantity";
            lblQuantity.AutoSize = true;
            lblQuantity.ForeColor = Color.FromArgb(52, 30, 31);
            lblQuantity.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblQuantity.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            lblQuantity.Margin = new Padding(3, 0, 0, 1);

            NumQuantity.Name = "NumQuantity";
            NumQuantity.ForeColor = Color.FromArgb(52, 30, 31);
            NumQuantity.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            NumQuantity.Margin = new Padding(4, 3, 10, 2);
            NumQuantity.Dock = DockStyle.Fill;
            NumQuantity.Increment = 1M;
            NumQuantity.Value = 1M;

            lblLocation.Name = "lblLocation";
            lblLocation.Text = "Location";
            lblLocation.AutoSize = true;
            lblLocation.ForeColor = Color.FromArgb(52, 30, 31);
            lblLocation.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLocation.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            lblLocation.Margin = new Padding(3, 0, 0, 1);

            txtLocation.Name = "txtLocation";
            txtLocation.ForeColor = Color.FromArgb(52, 30, 31);
            txtLocation.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtLocation.Margin = new Padding(4, 3, 10, 2);
            txtLocation.Dock = DockStyle.Fill;
            txtLocation.MaxLength = 60;

            lblReference.Name = "lblReference";
            lblReference.Text = "Reference";
            lblReference.AutoSize = true;
            lblReference.ForeColor = Color.FromArgb(52, 30, 31);
            lblReference.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblReference.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            lblReference.Margin = new Padding(3, 0, 0, 1);

            txtRefNo.Name = "txtRefNo";
            txtRefNo.ForeColor = Color.FromArgb(52, 30, 31);
            txtRefNo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtRefNo.Margin = new Padding(4, 3, 10, 2);
            txtRefNo.Dock = DockStyle.Fill;
            txtRefNo.MaxLength = 60;

            lblRemarks.Name = "lblRemarks";
            lblRemarks.Text = "Remarks";
            lblRemarks.AutoSize = true;
            lblRemarks.ForeColor = Color.FromArgb(52, 30, 31);
            lblRemarks.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRemarks.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;

            rtxtRemarks.Name = "rtxtRemarks";
            rtxtRemarks.ForeColor = Color.FromArgb(52, 30, 31);
            rtxtRemarks.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            rtxtRemarks.Dock = DockStyle.Fill;
            rtxtRemarks.Margin = new Padding(3, 2, 10, 5);
            rtxtRemarks.MaxLength = 255;

            entryActions.Name = "entryActions";
            entryActions.Dock = DockStyle.Fill;
            entryActions.Margin = new Padding(0);
            entryActions.FlowDirection = FlowDirection.RightToLeft;
            entryActions.WrapContents = false;
            entryActions.Padding = new Padding(0, 1, 0, 0);

            btnSaveStock.Name = "btnSaveStock";
            btnSaveStock.Text = "Save Stock In";
            btnSaveStock.UseVisualStyleBackColor = false;
            btnSaveStock.FlatStyle = FlatStyle.Flat;
            btnSaveStock.FlatAppearance.BorderSize = 0;
            btnSaveStock.FlatAppearance.BorderColor = Color.FromArgb(142, 21, 35);
            btnSaveStock.FlatAppearance.MouseOverBackColor = Color.FromArgb(166, 55, 37);
            btnSaveStock.BackColor = Color.FromArgb(142, 21, 35);
            btnSaveStock.ForeColor = Color.White;
            btnSaveStock.Cursor = Cursors.Hand;
            btnSaveStock.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnSaveStock.Size = new Size(126, 31);
            btnSaveStock.Margin = new Padding(8, 2, 0, 2);

            btnClear.Name = "btnClear";
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.FlatAppearance.BorderSize = 1;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(221, 171, 161);
            btnClear.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 224, 220);
            btnClear.BackColor = Color.White;
            btnClear.ForeColor = Color.FromArgb(142, 21, 35);
            btnClear.Cursor = Cursors.Hand;
            btnClear.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnClear.Size = new Size(96, 31);
            btnClear.Margin = new Padding(8, 2, 0, 2);

            pnlEntry.Name = "pnlEntry";
            pnlEntry.Dock = DockStyle.Fill;
            pnlEntry.Margin = new Padding(0, 0, 0, 14);
            pnlEntry.BackColor = Color.White;
            pnlEntry.BorderStyle = BorderStyle.FixedSingle;

            pnlEntryHeader.Name = "pnlEntryHeader";
            pnlEntryHeader.Dock = DockStyle.Top;
            pnlEntryHeader.Height = 40;
            pnlEntryHeader.BackColor = Color.FromArgb(142, 21, 35);

            lblEntryHeader.Name = "lblEntryHeader";
            lblEntryHeader.Text = "Stock Receipt Details";
            lblEntryHeader.AutoSize = true;
            lblEntryHeader.ForeColor = Color.White;
            lblEntryHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEntryHeader.Location = new Point(12, 8);

            dgvStockInLog.Name = "dgvStockInLog";
            dgvStockInLog.AllowUserToAddRows = false;
            dgvStockInLog.AllowUserToDeleteRows = false;
            dgvStockInLog.AllowUserToResizeRows = false;
            dgvStockInLog.AutoGenerateColumns = false;
            dgvStockInLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStockInLog.BackgroundColor = Color.White;
            dgvStockInLog.GridColor = Color.FromArgb(221, 171, 161);
            dgvStockInLog.BorderStyle = BorderStyle.None;
            dgvStockInLog.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvStockInLog.ColumnHeadersHeight = 36;
            dgvStockInLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvStockInLog.EnableHeadersVisualStyles = false;
            dgvStockInLog.MultiSelect = false;
            dgvStockInLog.ReadOnly = true;
            dgvStockInLog.RowHeadersVisible = false;
            dgvStockInLog.RowTemplate.Height = 30;
            dgvStockInLog.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStockInLog.Dock = DockStyle.Fill;
            dgvStockInLog.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(250, 224, 220);
            dgvStockInLog.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(52, 30, 31);
            dgvStockInLog.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 224, 220);
            dgvStockInLog.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(52, 30, 31);
            dgvStockInLog.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvStockInLog.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvStockInLog.DefaultCellStyle.ForeColor = Color.FromArgb(52, 30, 31);
            dgvStockInLog.DefaultCellStyle.BackColor = Color.White;
            dgvStockInLog.DefaultCellStyle.SelectionBackColor = Color.FromArgb(142, 21, 35);
            dgvStockInLog.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvStockInLog.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 248, 246);
            dgvStockInLog.DefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular);

            MovementID.Name = "MovementID";
            MovementID.HeaderText = "ID";
            MovementID.FillWeight = 58F;
            MovementID.MinimumWidth = 54;
            MovementID.ReadOnly = true;

            ProductID.Name = "ProductID";
            ProductID.HeaderText = "Product ID";
            ProductID.FillWeight = 86F;
            ProductID.MinimumWidth = 54;
            ProductID.ReadOnly = true;

            MovementType.Name = "MovementType";
            MovementType.HeaderText = "Type";
            MovementType.FillWeight = 77F;
            MovementType.MinimumWidth = 54;
            MovementType.ReadOnly = true;

            Quantity.Name = "Quantity";
            Quantity.HeaderText = "Quantity";
            Quantity.FillWeight = 100F;
            Quantity.MinimumWidth = 54;
            Quantity.ReadOnly = true;
            Quantity.DefaultCellStyle.Format = "0.###";
            Quantity.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            StorageLocation.Name = "StorageLocation";
            StorageLocation.HeaderText = "Location";
            StorageLocation.FillWeight = 145F;
            StorageLocation.MinimumWidth = 54;
            StorageLocation.ReadOnly = true;

            Reference.Name = "Reference";
            Reference.HeaderText = "Reference";
            Reference.FillWeight = 155F;
            Reference.MinimumWidth = 54;
            Reference.ReadOnly = true;

            Remarks.Name = "Remarks";
            Remarks.HeaderText = "Remarks";
            Remarks.FillWeight = 165F;
            Remarks.MinimumWidth = 54;
            Remarks.ReadOnly = true;

            pnlLog.Name = "pnlLog";
            pnlLog.Dock = DockStyle.Fill;
            pnlLog.Margin = new Padding(0);
            pnlLog.BackColor = Color.White;
            pnlLog.BorderStyle = BorderStyle.FixedSingle;

            pnlLogHeader.Name = "pnlLogHeader";
            pnlLogHeader.Dock = DockStyle.Top;
            pnlLogHeader.Height = 40;
            pnlLogHeader.BackColor = Color.FromArgb(142, 21, 35);

            lblLogHeader.Name = "lblLogHeader";
            lblLogHeader.Text = "Stock In Log";
            lblLogHeader.AutoSize = true;
            lblLogHeader.ForeColor = Color.White;
            lblLogHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblLogHeader.Location = new Point(12, 8);

            pageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 89F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 225F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlPageHeader.Controls.Add(StaffPageTitle);
            pnlPageHeader.Controls.Add(lblPageDescription);
            pageLayout.Controls.Add(pnlPageHeader, 0, 0);
            Controls.Add(pageLayout);
            entryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            entryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
            entryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            entryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            entryLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 19F));
            entryLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 31F));
            entryLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 19F));
            entryLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            entryLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 39F));
            entryLayout.Controls.Add(lblProduct, 0, 0);
            entryLayout.Controls.Add(cmbProducts, 0, 1);
            entryLayout.Controls.Add(lblQuantity, 1, 0);
            entryLayout.Controls.Add(NumQuantity, 1, 1);
            entryLayout.Controls.Add(lblLocation, 2, 0);
            entryLayout.Controls.Add(txtLocation, 2, 1);
            entryLayout.Controls.Add(lblReference, 3, 0);
            entryLayout.Controls.Add(txtRefNo, 3, 1);
            entryLayout.Controls.Add(lblRemarks, 0, 2);
            entryLayout.SetColumnSpan(lblRemarks, 4);
            entryLayout.Controls.Add(rtxtRemarks, 0, 3);
            entryLayout.SetColumnSpan(rtxtRemarks, 4);
            btnSaveStock.Click += btnSaveStock_Click;
            entryActions.Controls.Add(btnSaveStock);
            btnClear.Click += btnClear_Click;
            entryActions.Controls.Add(btnClear);
            entryLayout.Controls.Add(entryActions, 0, 4);
            entryLayout.SetColumnSpan(entryActions, 4);
            pnlEntryBody.Controls.Add(entryLayout);
            pnlEntryHeader.Controls.Add(lblEntryHeader);
            pnlEntry.Controls.Add(pnlEntryBody);
            pnlEntry.Controls.Add(pnlEntryHeader);
            pageLayout.Controls.Add(pnlEntry, 0, 1);
            dgvStockInLog.Columns.AddRange(new DataGridViewColumn[] { MovementID, ProductID, MovementType, Quantity, StorageLocation, Reference, Remarks });
            pnlLogHeader.Controls.Add(lblLogHeader);
            pnlLog.Controls.Add(dgvStockInLog);
            pnlLog.Controls.Add(pnlLogHeader);
            pageLayout.Controls.Add(pnlLog, 0, 2);

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 246);
            Dock = DockStyle.Fill;
            Padding = new Padding(12, 14, 12, 12);
            MinimumSize = new Size(820, 595);
            Size = new Size(1004, 636);
            Name = "StockInControl";
            Load += StockInControl_Load;
            ((System.ComponentModel.ISupportInitialize) dgvStockInLog).EndInit();
            pnlLogHeader.ResumeLayout(false);
            pnlLog.ResumeLayout(false);
            pnlEntryHeader.ResumeLayout(false);
            pnlEntry.ResumeLayout(false);
            entryActions.ResumeLayout(false);
            entryLayout.ResumeLayout(false);
            pnlEntryBody.ResumeLayout(false);
            pnlPageHeader.ResumeLayout(false);
            pageLayout.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
