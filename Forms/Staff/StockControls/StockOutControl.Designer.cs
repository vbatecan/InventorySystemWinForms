namespace InventorySystem.Forms.Staff {
    partial class StockOutControl {
        private TableLayoutPanel pageLayout;
        private Panel pnlPageHeader;
        private Label StaffPageTitle;
        private Label lblPageDescription;
        private Panel pnlEntryBody;
        private TableLayoutPanel entryLayout;
        private Label lblProduct;
        private ComboBox cmbStockOutProducts;
        private Label lblQuantity;
        private NumericUpDown NumStockOutQuantity;
        private Label lblLocation;
        private TextBox txtStockOutLocation;
        private Label lblReference;
        private TextBox txtStockOutRefNo;
        private Label lblRemarks;
        private RichTextBox rtxtStockOutRemarks;
        private FlowLayoutPanel entryActions;
        private Button btnSaveStockOut;
        private Button btnStockOutClear;
        private Panel pnlEntry;
        private Panel pnlEntryHeader;
        private Label lblEntryHeader;
        private DataGridView dgvStockOutLog;
        private DataGridViewTextBoxColumn colMovementId;
        private DataGridViewTextBoxColumn colProductId;
        private DataGridViewTextBoxColumn colMovementType;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colStorageLocation;
        private DataGridViewTextBoxColumn colReferenceNo;
        private DataGridViewTextBoxColumn colRemarks;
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
            cmbStockOutProducts = new ComboBox();
            lblQuantity = new Label();
            NumStockOutQuantity = new NumericUpDown();
            lblLocation = new Label();
            txtStockOutLocation = new TextBox();
            lblReference = new Label();
            txtStockOutRefNo = new TextBox();
            lblRemarks = new Label();
            rtxtStockOutRemarks = new RichTextBox();
            entryActions = new FlowLayoutPanel();
            btnSaveStockOut = new Button();
            btnStockOutClear = new Button();
            pnlEntry = new Panel();
            pnlEntryHeader = new Panel();
            lblEntryHeader = new Label();
            dgvStockOutLog = new DataGridView();
            colMovementId = new DataGridViewTextBoxColumn();
            colProductId = new DataGridViewTextBoxColumn();
            colMovementType = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colStorageLocation = new DataGridViewTextBoxColumn();
            colReferenceNo = new DataGridViewTextBoxColumn();
            colRemarks = new DataGridViewTextBoxColumn();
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
            ((System.ComponentModel.ISupportInitialize) dgvStockOutLog).BeginInit();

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
            StaffPageTitle.Text = "Stock Out";
            StaffPageTitle.AutoSize = true;
            StaffPageTitle.ForeColor = Color.FromArgb(111, 20, 33);
            StaffPageTitle.Location = new Point(10, 10);
            StaffPageTitle.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);

            lblPageDescription.Name = "lblPageDescription";
            lblPageDescription.Text = "Record stock issued from inventory.";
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

            cmbStockOutProducts.Name = "cmbStockOutProducts";
            cmbStockOutProducts.ForeColor = Color.FromArgb(52, 30, 31);
            cmbStockOutProducts.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            cmbStockOutProducts.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStockOutProducts.FlatStyle = FlatStyle.Standard;
            cmbStockOutProducts.Margin = new Padding(4, 3, 10, 2);
            cmbStockOutProducts.Dock = DockStyle.Fill;
            cmbStockOutProducts.DisplayMember = "ProductName";
            cmbStockOutProducts.ValueMember = "ProductId";

            lblQuantity.Name = "lblQuantity";
            lblQuantity.Text = "Quantity";
            lblQuantity.AutoSize = true;
            lblQuantity.ForeColor = Color.FromArgb(52, 30, 31);
            lblQuantity.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblQuantity.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            lblQuantity.Margin = new Padding(3, 0, 0, 1);

            NumStockOutQuantity.Name = "NumStockOutQuantity";
            NumStockOutQuantity.ForeColor = Color.FromArgb(52, 30, 31);
            NumStockOutQuantity.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            NumStockOutQuantity.Margin = new Padding(4, 3, 10, 2);
            NumStockOutQuantity.Dock = DockStyle.Fill;
            NumStockOutQuantity.DecimalPlaces = 3;
            NumStockOutQuantity.Increment = 1M;
            NumStockOutQuantity.Maximum = 999999999M;

            lblLocation.Name = "lblLocation";
            lblLocation.Text = "Location";
            lblLocation.AutoSize = true;
            lblLocation.ForeColor = Color.FromArgb(52, 30, 31);
            lblLocation.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLocation.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            lblLocation.Margin = new Padding(3, 0, 0, 1);

            txtStockOutLocation.Name = "txtStockOutLocation";
            txtStockOutLocation.ForeColor = Color.FromArgb(52, 30, 31);
            txtStockOutLocation.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtStockOutLocation.Margin = new Padding(4, 3, 10, 2);
            txtStockOutLocation.Dock = DockStyle.Fill;
            txtStockOutLocation.MaxLength = 60;

            lblReference.Name = "lblReference";
            lblReference.Text = "Reference";
            lblReference.AutoSize = true;
            lblReference.ForeColor = Color.FromArgb(52, 30, 31);
            lblReference.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblReference.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            lblReference.Margin = new Padding(3, 0, 0, 1);

            txtStockOutRefNo.Name = "txtStockOutRefNo";
            txtStockOutRefNo.ForeColor = Color.FromArgb(52, 30, 31);
            txtStockOutRefNo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtStockOutRefNo.Margin = new Padding(4, 3, 10, 2);
            txtStockOutRefNo.Dock = DockStyle.Fill;
            txtStockOutRefNo.MaxLength = 60;

            lblRemarks.Name = "lblRemarks";
            lblRemarks.Text = "Remarks";
            lblRemarks.AutoSize = true;
            lblRemarks.ForeColor = Color.FromArgb(52, 30, 31);
            lblRemarks.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRemarks.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;

            rtxtStockOutRemarks.Name = "rtxtStockOutRemarks";
            rtxtStockOutRemarks.ForeColor = Color.FromArgb(52, 30, 31);
            rtxtStockOutRemarks.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            rtxtStockOutRemarks.Dock = DockStyle.Fill;
            rtxtStockOutRemarks.Margin = new Padding(3, 2, 10, 5);
            rtxtStockOutRemarks.MaxLength = 255;

            entryActions.Name = "entryActions";
            entryActions.Dock = DockStyle.Fill;
            entryActions.Margin = new Padding(0);
            entryActions.FlowDirection = FlowDirection.RightToLeft;
            entryActions.WrapContents = false;
            entryActions.Padding = new Padding(0, 1, 0, 0);

            btnSaveStockOut.Name = "btnSaveStockOut";
            btnSaveStockOut.Text = "Save Stock Out";
            btnSaveStockOut.UseVisualStyleBackColor = false;
            btnSaveStockOut.FlatStyle = FlatStyle.Flat;
            btnSaveStockOut.FlatAppearance.BorderSize = 0;
            btnSaveStockOut.FlatAppearance.BorderColor = Color.FromArgb(142, 21, 35);
            btnSaveStockOut.FlatAppearance.MouseOverBackColor = Color.FromArgb(166, 55, 37);
            btnSaveStockOut.BackColor = Color.FromArgb(142, 21, 35);
            btnSaveStockOut.ForeColor = Color.White;
            btnSaveStockOut.Cursor = Cursors.Hand;
            btnSaveStockOut.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnSaveStockOut.Size = new Size(126, 31);
            btnSaveStockOut.Margin = new Padding(8, 2, 0, 2);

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
            btnStockOutClear.Size = new Size(96, 31);
            btnStockOutClear.Margin = new Padding(8, 2, 0, 2);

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
            lblEntryHeader.Text = "Stock Issue Details";
            lblEntryHeader.AutoSize = true;
            lblEntryHeader.ForeColor = Color.White;
            lblEntryHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEntryHeader.Location = new Point(12, 8);

            dgvStockOutLog.Name = "dgvStockOutLog";
            dgvStockOutLog.AllowUserToAddRows = false;
            dgvStockOutLog.AllowUserToDeleteRows = false;
            dgvStockOutLog.AllowUserToResizeRows = false;
            dgvStockOutLog.AutoGenerateColumns = false;
            dgvStockOutLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStockOutLog.BackgroundColor = Color.White;
            dgvStockOutLog.GridColor = Color.FromArgb(221, 171, 161);
            dgvStockOutLog.BorderStyle = BorderStyle.None;
            dgvStockOutLog.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvStockOutLog.ColumnHeadersHeight = 36;
            dgvStockOutLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvStockOutLog.EnableHeadersVisualStyles = false;
            dgvStockOutLog.MultiSelect = false;
            dgvStockOutLog.ReadOnly = true;
            dgvStockOutLog.RowHeadersVisible = false;
            dgvStockOutLog.RowTemplate.Height = 30;
            dgvStockOutLog.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStockOutLog.Dock = DockStyle.Fill;
            dgvStockOutLog.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(250, 224, 220);
            dgvStockOutLog.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(52, 30, 31);
            dgvStockOutLog.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 224, 220);
            dgvStockOutLog.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(52, 30, 31);
            dgvStockOutLog.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvStockOutLog.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvStockOutLog.DefaultCellStyle.ForeColor = Color.FromArgb(52, 30, 31);
            dgvStockOutLog.DefaultCellStyle.BackColor = Color.White;
            dgvStockOutLog.DefaultCellStyle.SelectionBackColor = Color.FromArgb(142, 21, 35);
            dgvStockOutLog.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvStockOutLog.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 248, 246);
            dgvStockOutLog.DefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular);

            colMovementId.Name = "colMovementId";
            colMovementId.HeaderText = "ID";
            colMovementId.FillWeight = 58F;
            colMovementId.MinimumWidth = 54;
            colMovementId.ReadOnly = true;

            colProductId.Name = "colProductId";
            colProductId.HeaderText = "Product ID";
            colProductId.FillWeight = 86F;
            colProductId.MinimumWidth = 54;
            colProductId.ReadOnly = true;

            colMovementType.Name = "colMovementType";
            colMovementType.HeaderText = "Type";
            colMovementType.FillWeight = 77F;
            colMovementType.MinimumWidth = 54;
            colMovementType.ReadOnly = true;

            colQuantity.Name = "colQuantity";
            colQuantity.HeaderText = "Quantity";
            colQuantity.FillWeight = 100F;
            colQuantity.MinimumWidth = 54;
            colQuantity.ReadOnly = true;
            colQuantity.DefaultCellStyle.Format = "0.###";
            colQuantity.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            colStorageLocation.Name = "colStorageLocation";
            colStorageLocation.HeaderText = "Location";
            colStorageLocation.FillWeight = 145F;
            colStorageLocation.MinimumWidth = 54;
            colStorageLocation.ReadOnly = true;

            colReferenceNo.Name = "colReferenceNo";
            colReferenceNo.HeaderText = "Reference";
            colReferenceNo.FillWeight = 155F;
            colReferenceNo.MinimumWidth = 54;
            colReferenceNo.ReadOnly = true;

            colRemarks.Name = "colRemarks";
            colRemarks.HeaderText = "Remarks";
            colRemarks.FillWeight = 165F;
            colRemarks.MinimumWidth = 54;
            colRemarks.ReadOnly = true;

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
            lblLogHeader.Text = "Stock Out Log";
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
            entryLayout.Controls.Add(cmbStockOutProducts, 0, 1);
            entryLayout.Controls.Add(lblQuantity, 1, 0);
            entryLayout.Controls.Add(NumStockOutQuantity, 1, 1);
            entryLayout.Controls.Add(lblLocation, 2, 0);
            entryLayout.Controls.Add(txtStockOutLocation, 2, 1);
            entryLayout.Controls.Add(lblReference, 3, 0);
            entryLayout.Controls.Add(txtStockOutRefNo, 3, 1);
            entryLayout.Controls.Add(lblRemarks, 0, 2);
            entryLayout.SetColumnSpan(lblRemarks, 4);
            entryLayout.Controls.Add(rtxtStockOutRemarks, 0, 3);
            entryLayout.SetColumnSpan(rtxtStockOutRemarks, 4);
            btnSaveStockOut.Click += btnSaveStockOut_Click;
            entryActions.Controls.Add(btnSaveStockOut);
            btnStockOutClear.Click += btnStockOutClear_Click;
            entryActions.Controls.Add(btnStockOutClear);
            entryLayout.Controls.Add(entryActions, 0, 4);
            entryLayout.SetColumnSpan(entryActions, 4);
            pnlEntryBody.Controls.Add(entryLayout);
            pnlEntryHeader.Controls.Add(lblEntryHeader);
            pnlEntry.Controls.Add(pnlEntryBody);
            pnlEntry.Controls.Add(pnlEntryHeader);
            pageLayout.Controls.Add(pnlEntry, 0, 1);
            dgvStockOutLog.Columns.AddRange(new DataGridViewColumn[] { colMovementId, colProductId, colMovementType, colQuantity, colStorageLocation, colReferenceNo, colRemarks });
            pnlLogHeader.Controls.Add(lblLogHeader);
            pnlLog.Controls.Add(dgvStockOutLog);
            pnlLog.Controls.Add(pnlLogHeader);
            pageLayout.Controls.Add(pnlLog, 0, 2);

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 246);
            Dock = DockStyle.Fill;
            Padding = new Padding(12, 14, 12, 12);
            MinimumSize = new Size(820, 595);
            Size = new Size(1004, 636);
            Name = "StockOutControl";
            Load += StockOutControl_Load;
            ((System.ComponentModel.ISupportInitialize) dgvStockOutLog).EndInit();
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
