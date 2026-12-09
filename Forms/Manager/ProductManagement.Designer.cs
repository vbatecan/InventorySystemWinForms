namespace InventorySystem.Forms.Manager {
    partial class ProductManagement {
        private TableLayoutPanel pageLayout;
        private Panel pnlPageHeader;
        private PictureBox picProductsOverview;
        private PictureBox picSelectedProduct;
        private Label lblProductManagement;
        private Label lblSubtitle;
        private Panel pnlFilters;
        private TableLayoutPanel filterLayout;
        private Label lblSearch;
        private TextBox txtProductSearch;
        private FlowLayoutPanel filterActions;
        private Button btnAdd;
        private Button btnSearch;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn Column8;
        private DataGridViewTextBoxColumn Column9;
        private DataGridViewTextBoxColumn Column10;
        private FlowLayoutPanel listActions;
        private Button btnDeactivate;
        private Button btnEdit;
        private Panel pnlProductList;
        private Panel pnlSubProduct;
        private Label lblProductList;
        private TableLayoutPanel detailsLayout;
        private Label lblTxtSku;
        private TextBox txtSku;
        private Label lblTxtProductName;
        private TextBox txtProductName;
        private Label lblCmbCategory;
        private ComboBox cmbCategory;
        private Label lblCmbUnit;
        private ComboBox cmbUnit;
        private Label lblCmbSupplier;
        private ComboBox cmbSupplier;
        private Label lblDetail1;
        private TextBox txtDescription;
        private Label lblDetail2;
        private TextBox txtCostPrice;
        private Label lblDetail3;
        private TextBox txtSellingPrice;
        private Label lblDetail4;
        private TextBox txtReorderLevel;
        private Label lblDetail5;
        private CheckBox chkIsActive;
        private Panel pnlProductDetails;
        private Panel pnlProductDetailsHeader;
        private Label lblProductDetails;

        private void InitializeComponent() {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            pageLayout = new TableLayoutPanel();
            pnlPageHeader = new Panel();
            lblProductManagement = new Label();
            lblSubtitle = new Label();
            picProductsOverview = new PictureBox();
            pnlFilters = new Panel();
            filterLayout = new TableLayoutPanel();
            lblSearch = new Label();
            txtProductSearch = new TextBox();
            filterActions = new FlowLayoutPanel();
            btnAdd = new Button();
            btnSearch = new Button();
            pnlProductList = new Panel();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            Column8 = new DataGridViewTextBoxColumn();
            Column9 = new DataGridViewTextBoxColumn();
            Column10 = new DataGridViewTextBoxColumn();
            pnlSubProduct = new Panel();
            lblProductList = new Label();
            listActions = new FlowLayoutPanel();
            btnDeactivate = new Button();
            btnEdit = new Button();
            pnlProductDetails = new Panel();
            detailsLayout = new TableLayoutPanel();
            lblTxtSku = new Label();
            txtSku = new TextBox();
            lblTxtProductName = new Label();
            txtProductName = new TextBox();
            lblCmbCategory = new Label();
            cmbCategory = new ComboBox();
            lblCmbUnit = new Label();
            cmbUnit = new ComboBox();
            lblCmbSupplier = new Label();
            cmbSupplier = new ComboBox();
            lblDetail1 = new Label();
            txtDescription = new TextBox();
            lblDetail2 = new Label();
            txtCostPrice = new TextBox();
            lblDetail3 = new Label();
            txtSellingPrice = new TextBox();
            lblDetail4 = new Label();
            txtReorderLevel = new TextBox();
            lblDetail5 = new Label();
            chkIsActive = new CheckBox();
            pnlProductDetailsHeader = new Panel();
            lblProductDetails = new Label();
            picSelectedProduct = new PictureBox();
            pageLayout.SuspendLayout();
            pnlPageHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picProductsOverview).BeginInit();
            pnlFilters.SuspendLayout();
            filterLayout.SuspendLayout();
            filterActions.SuspendLayout();
            pnlProductList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            pnlSubProduct.SuspendLayout();
            listActions.SuspendLayout();
            pnlProductDetails.SuspendLayout();
            detailsLayout.SuspendLayout();
            pnlProductDetailsHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picSelectedProduct).BeginInit();
            SuspendLayout();
            // 
            // pageLayout
            // 
            pageLayout.ColumnCount = 1;
            pageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pageLayout.Controls.Add(pnlPageHeader, 0, 0);
            pageLayout.Controls.Add(pnlFilters, 0, 1);
            pageLayout.Controls.Add(pnlProductList, 0, 2);
            pageLayout.Controls.Add(pnlProductDetails, 0, 3);
            pageLayout.Dock = DockStyle.Fill;
            pageLayout.Location = new Point(12, 14);
            pageLayout.Margin = new Padding(0);
            pageLayout.Name = "pageLayout";
            pageLayout.RowCount = 4;
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 89F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 81F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 188F));
            pageLayout.Size = new Size(1132, 933);
            pageLayout.TabIndex = 0;
            // 
            // pnlPageHeader
            // 
            pnlPageHeader.BackColor = Color.FromArgb(255, 248, 246);
            pnlPageHeader.Controls.Add(lblProductManagement);
            pnlPageHeader.Controls.Add(lblSubtitle);
            pnlPageHeader.Controls.Add(picProductsOverview);
            pnlPageHeader.Dock = DockStyle.Fill;
            pnlPageHeader.Location = new Point(0, 0);
            pnlPageHeader.Margin = new Padding(0, 0, 0, 14);
            pnlPageHeader.Name = "pnlPageHeader";
            pnlPageHeader.Size = new Size(1132, 75);
            pnlPageHeader.TabIndex = 0;
            // 
            // lblProductManagement
            // 
            lblProductManagement.AutoSize = true;
            lblProductManagement.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);
            lblProductManagement.ForeColor = Color.FromArgb(111, 20, 33);
            lblProductManagement.Location = new Point(10, 10);
            lblProductManagement.Name = "lblProductManagement";
            lblProductManagement.Size = new Size(297, 37);
            lblProductManagement.TabIndex = 0;
            lblProductManagement.Text = "Product Management";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(86, 48, 44);
            lblSubtitle.Location = new Point(11, 48);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(266, 19);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Search, add, edit, and deactivate products.";
            // 
            // picProductsOverview
            // 
            picProductsOverview.Dock = DockStyle.Right;
            picProductsOverview.Image = Properties.Resources.prodmage;
            picProductsOverview.Location = new Point(1045, 0);
            picProductsOverview.Name = "picProductsOverview";
            picProductsOverview.Padding = new Padding(0, 3, 12, 6);
            picProductsOverview.Size = new Size(87, 75);
            picProductsOverview.SizeMode = PictureBoxSizeMode.Zoom;
            picProductsOverview.TabIndex = 2;
            picProductsOverview.TabStop = false;
            // 
            // pnlFilters
            // 
            pnlFilters.BackColor = Color.FromArgb(243, 182, 182);
            pnlFilters.BorderStyle = BorderStyle.FixedSingle;
            pnlFilters.Controls.Add(filterLayout);
            pnlFilters.Dock = DockStyle.Fill;
            pnlFilters.Location = new Point(0, 89);
            pnlFilters.Margin = new Padding(0, 0, 0, 14);
            pnlFilters.Name = "pnlFilters";
            pnlFilters.Padding = new Padding(12, 7, 12, 7);
            pnlFilters.Size = new Size(1132, 67);
            pnlFilters.TabIndex = 1;
            // 
            // filterLayout
            // 
            filterLayout.ColumnCount = 2;
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 269F));
            filterLayout.Controls.Add(lblSearch, 0, 0);
            filterLayout.Controls.Add(txtProductSearch, 0, 1);
            filterLayout.Controls.Add(filterActions, 1, 1);
            filterLayout.Dock = DockStyle.Fill;
            filterLayout.Location = new Point(12, 7);
            filterLayout.Margin = new Padding(0);
            filterLayout.Name = "filterLayout";
            filterLayout.RowCount = 2;
            filterLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 19F));
            filterLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            filterLayout.Size = new Size(1106, 51);
            filterLayout.TabIndex = 0;
            // 
            // lblSearch
            // 
            lblSearch.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSearch.ForeColor = Color.FromArgb(52, 30, 31);
            lblSearch.Location = new Point(3, 3);
            lblSearch.Margin = new Padding(3, 0, 0, 1);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(97, 15);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Search products";
            // 
            // txtProductSearch
            // 
            txtProductSearch.Dock = DockStyle.Fill;
            txtProductSearch.Font = new Font("Segoe UI", 10F);
            txtProductSearch.ForeColor = Color.FromArgb(52, 30, 31);
            txtProductSearch.Location = new Point(4, 22);
            txtProductSearch.Margin = new Padding(4, 3, 10, 2);
            txtProductSearch.Name = "txtProductSearch";
            txtProductSearch.PlaceholderText = "SKU or product name";
            txtProductSearch.Size = new Size(823, 25);
            txtProductSearch.TabIndex = 1;
            // 
            // filterActions
            // 
            filterActions.Controls.Add(btnAdd);
            filterActions.Controls.Add(btnSearch);
            filterActions.Dock = DockStyle.Fill;
            filterActions.FlowDirection = FlowDirection.RightToLeft;
            filterActions.Location = new Point(837, 19);
            filterActions.Margin = new Padding(0);
            filterActions.Name = "filterActions";
            filterActions.Padding = new Padding(0, 1, 0, 0);
            filterActions.Size = new Size(269, 32);
            filterActions.TabIndex = 2;
            filterActions.WrapContents = false;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(142, 21, 35);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderColor = Color.FromArgb(142, 21, 35);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatAppearance.MouseOverBackColor = Color.FromArgb(166, 55, 37);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(139, 3);
            btnAdd.Margin = new Padding(8, 2, 0, 2);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(130, 31);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Add Product";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.White;
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderColor = Color.FromArgb(221, 171, 161);
            btnSearch.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 224, 220);
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnSearch.ForeColor = Color.FromArgb(142, 21, 35);
            btnSearch.Location = new Point(25, 3);
            btnSearch.Margin = new Padding(8, 2, 0, 2);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(106, 31);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // pnlProductList
            // 
            pnlProductList.BackColor = Color.White;
            pnlProductList.BorderStyle = BorderStyle.FixedSingle;
            pnlProductList.Controls.Add(dataGridView1);
            pnlProductList.Controls.Add(pnlSubProduct);
            pnlProductList.Dock = DockStyle.Fill;
            pnlProductList.Location = new Point(0, 170);
            pnlProductList.Margin = new Padding(0);
            pnlProductList.Name = "pnlProductList";
            pnlProductList.Size = new Size(1132, 575);
            pnlProductList.TabIndex = 2;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(255, 248, 246);
            dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(250, 224, 220);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(52, 30, 31);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(250, 224, 220);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(52, 30, 31);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.ColumnHeadersHeight = 36;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6, Column7, Column8, Column9, Column10 });
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9.75F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(52, 30, 31);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(142, 21, 35);
            dataGridViewCellStyle6.SelectionForeColor = Color.White;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle6;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(221, 171, 161);
            dataGridView1.Location = new Point(0, 40);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowTemplate.Height = 30;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1130, 533);
            dataGridView1.TabIndex = 0;
            dataGridView1.SelectionChanged += grid_SelectionChanged;
            // 
            // Column1
            // 
            Column1.FillWeight = 78F;
            Column1.HeaderText = "SKU";
            Column1.MinimumWidth = 54;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.FillWeight = 140F;
            Column2.HeaderText = "Product Name";
            Column2.MinimumWidth = 54;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // Column3
            // 
            Column3.FillWeight = 135F;
            Column3.HeaderText = "Description";
            Column3.MinimumWidth = 54;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            // 
            // Column4
            // 
            Column4.FillWeight = 85F;
            Column4.HeaderText = "Category";
            Column4.MinimumWidth = 54;
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            // 
            // Column5
            // 
            Column5.FillWeight = 58F;
            Column5.HeaderText = "Unit";
            Column5.MinimumWidth = 54;
            Column5.Name = "Column5";
            Column5.ReadOnly = true;
            // 
            // Column6
            // 
            Column6.FillWeight = 95F;
            Column6.HeaderText = "Supplier";
            Column6.MinimumWidth = 54;
            Column6.Name = "Column6";
            Column6.ReadOnly = true;
            // 
            // Column7
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "N2";
            Column7.DefaultCellStyle = dataGridViewCellStyle3;
            Column7.FillWeight = 76F;
            Column7.HeaderText = "Cost Price";
            Column7.MinimumWidth = 54;
            Column7.Name = "Column7";
            Column7.ReadOnly = true;
            // 
            // Column8
            // 
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "N2";
            Column8.DefaultCellStyle = dataGridViewCellStyle4;
            Column8.FillWeight = 76F;
            Column8.HeaderText = "Selling Price";
            Column8.MinimumWidth = 54;
            Column8.Name = "Column8";
            Column8.ReadOnly = true;
            // 
            // Column9
            // 
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Format = "0.###";
            Column9.DefaultCellStyle = dataGridViewCellStyle5;
            Column9.FillWeight = 76F;
            Column9.HeaderText = "Reorder Level";
            Column9.MinimumWidth = 54;
            Column9.Name = "Column9";
            Column9.ReadOnly = true;
            // 
            // Column10
            // 
            Column10.FillWeight = 72F;
            Column10.HeaderText = "Status";
            Column10.MinimumWidth = 54;
            Column10.Name = "Column10";
            Column10.ReadOnly = true;
            // 
            // pnlSubProduct
            // 
            pnlSubProduct.BackColor = Color.FromArgb(142, 21, 35);
            pnlSubProduct.Controls.Add(lblProductList);
            pnlSubProduct.Controls.Add(listActions);
            pnlSubProduct.Dock = DockStyle.Top;
            pnlSubProduct.Location = new Point(0, 0);
            pnlSubProduct.Name = "pnlSubProduct";
            pnlSubProduct.Size = new Size(1130, 40);
            pnlSubProduct.TabIndex = 1;
            // 
            // lblProductList
            // 
            lblProductList.AutoSize = true;
            lblProductList.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblProductList.ForeColor = Color.White;
            lblProductList.Location = new Point(12, 8);
            lblProductList.Name = "lblProductList";
            lblProductList.Size = new Size(107, 21);
            lblProductList.TabIndex = 0;
            lblProductList.Text = "Products List";
            // 
            // listActions
            // 
            listActions.Controls.Add(btnDeactivate);
            listActions.Controls.Add(btnEdit);
            listActions.Dock = DockStyle.Right;
            listActions.FlowDirection = FlowDirection.RightToLeft;
            listActions.Location = new Point(915, 0);
            listActions.Margin = new Padding(0);
            listActions.Name = "listActions";
            listActions.Padding = new Padding(0, 2, 9, 0);
            listActions.Size = new Size(215, 40);
            listActions.TabIndex = 1;
            listActions.WrapContents = false;
            // 
            // btnDeactivate
            // 
            btnDeactivate.BackColor = Color.White;
            btnDeactivate.Cursor = Cursors.Hand;
            btnDeactivate.Enabled = false;
            btnDeactivate.FlatAppearance.BorderColor = Color.FromArgb(221, 171, 161);
            btnDeactivate.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 224, 220);
            btnDeactivate.FlatStyle = FlatStyle.Flat;
            btnDeactivate.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnDeactivate.ForeColor = Color.FromArgb(142, 21, 35);
            btnDeactivate.Location = new Point(100, 4);
            btnDeactivate.Margin = new Padding(8, 2, 0, 2);
            btnDeactivate.Name = "btnDeactivate";
            btnDeactivate.Size = new Size(106, 31);
            btnDeactivate.TabIndex = 0;
            btnDeactivate.Text = "Deactivate";
            btnDeactivate.UseVisualStyleBackColor = false;
            btnDeactivate.Click += btnDeactivate_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.White;
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.Enabled = false;
            btnEdit.FlatAppearance.BorderColor = Color.FromArgb(221, 171, 161);
            btnEdit.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 224, 220);
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnEdit.ForeColor = Color.FromArgb(142, 21, 35);
            btnEdit.Location = new Point(9, 4);
            btnEdit.Margin = new Padding(8, 2, 0, 2);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(83, 31);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // pnlProductDetails
            // 
            pnlProductDetails.BackColor = Color.White;
            pnlProductDetails.BorderStyle = BorderStyle.FixedSingle;
            pnlProductDetails.Controls.Add(detailsLayout);
            pnlProductDetails.Controls.Add(pnlProductDetailsHeader);
            pnlProductDetails.Dock = DockStyle.Fill;
            pnlProductDetails.Location = new Point(0, 759);
            pnlProductDetails.Margin = new Padding(0, 14, 0, 0);
            pnlProductDetails.Name = "pnlProductDetails";
            pnlProductDetails.Size = new Size(1132, 174);
            pnlProductDetails.TabIndex = 3;
            // 
            // detailsLayout
            // 
            detailsLayout.ColumnCount = 5;
            detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
            detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17F));
            detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17F));
            detailsLayout.Controls.Add(lblTxtSku, 0, 0);
            detailsLayout.Controls.Add(txtSku, 0, 1);
            detailsLayout.Controls.Add(lblTxtProductName, 1, 0);
            detailsLayout.Controls.Add(txtProductName, 1, 1);
            detailsLayout.Controls.Add(lblCmbCategory, 2, 0);
            detailsLayout.Controls.Add(cmbCategory, 2, 1);
            detailsLayout.Controls.Add(lblCmbUnit, 3, 0);
            detailsLayout.Controls.Add(cmbUnit, 3, 1);
            detailsLayout.Controls.Add(lblCmbSupplier, 4, 0);
            detailsLayout.Controls.Add(cmbSupplier, 4, 1);
            detailsLayout.Controls.Add(lblDetail1, 0, 2);
            detailsLayout.Controls.Add(txtDescription, 0, 3);
            detailsLayout.Controls.Add(lblDetail2, 1, 2);
            detailsLayout.Controls.Add(txtCostPrice, 1, 3);
            detailsLayout.Controls.Add(lblDetail3, 2, 2);
            detailsLayout.Controls.Add(txtSellingPrice, 2, 3);
            detailsLayout.Controls.Add(lblDetail4, 3, 2);
            detailsLayout.Controls.Add(txtReorderLevel, 3, 3);
            detailsLayout.Controls.Add(lblDetail5, 4, 2);
            detailsLayout.Controls.Add(chkIsActive, 4, 3);
            detailsLayout.Dock = DockStyle.Fill;
            detailsLayout.Location = new Point(0, 40);
            detailsLayout.Margin = new Padding(0);
            detailsLayout.Name = "detailsLayout";
            detailsLayout.Padding = new Padding(10, 5, 10, 5);
            detailsLayout.RowCount = 4;
            detailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
            detailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            detailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 19F));
            detailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            detailsLayout.Size = new Size(1130, 132);
            detailsLayout.TabIndex = 0;
            // 
            // lblTxtSku
            // 
            lblTxtSku.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTxtSku.AutoSize = true;
            lblTxtSku.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTxtSku.ForeColor = Color.FromArgb(52, 30, 31);
            lblTxtSku.Location = new Point(13, 7);
            lblTxtSku.Margin = new Padding(3, 0, 0, 1);
            lblTxtSku.Name = "lblTxtSku";
            lblTxtSku.Size = new Size(31, 15);
            lblTxtSku.TabIndex = 0;
            lblTxtSku.Text = "SKU";
            // 
            // txtSku
            // 
            txtSku.Dock = DockStyle.Fill;
            txtSku.Font = new Font("Segoe UI", 10F);
            txtSku.ForeColor = Color.FromArgb(52, 30, 31);
            txtSku.Location = new Point(14, 26);
            txtSku.Margin = new Padding(4, 3, 10, 2);
            txtSku.Name = "txtSku";
            txtSku.ReadOnly = true;
            txtSku.Size = new Size(163, 25);
            txtSku.TabIndex = 1;
            // 
            // lblTxtProductName
            // 
            lblTxtProductName.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTxtProductName.AutoSize = true;
            lblTxtProductName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTxtProductName.ForeColor = Color.FromArgb(52, 30, 31);
            lblTxtProductName.Location = new Point(190, 7);
            lblTxtProductName.Margin = new Padding(3, 0, 0, 1);
            lblTxtProductName.Name = "lblTxtProductName";
            lblTxtProductName.Size = new Size(85, 15);
            lblTxtProductName.TabIndex = 2;
            lblTxtProductName.Text = "Product name";
            // 
            // txtProductName
            // 
            txtProductName.Dock = DockStyle.Fill;
            txtProductName.Font = new Font("Segoe UI", 10F);
            txtProductName.ForeColor = Color.FromArgb(52, 30, 31);
            txtProductName.Location = new Point(191, 26);
            txtProductName.Margin = new Padding(4, 3, 10, 2);
            txtProductName.Name = "txtProductName";
            txtProductName.ReadOnly = true;
            txtProductName.Size = new Size(296, 25);
            txtProductName.TabIndex = 3;
            // 
            // lblCmbCategory
            // 
            lblCmbCategory.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblCmbCategory.AutoSize = true;
            lblCmbCategory.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCmbCategory.ForeColor = Color.FromArgb(52, 30, 31);
            lblCmbCategory.Location = new Point(500, 7);
            lblCmbCategory.Margin = new Padding(3, 0, 0, 1);
            lblCmbCategory.Name = "lblCmbCategory";
            lblCmbCategory.Size = new Size(57, 15);
            lblCmbCategory.TabIndex = 4;
            lblCmbCategory.Text = "Category";
            // 
            // cmbCategory
            // 
            cmbCategory.Dock = DockStyle.Fill;
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Enabled = false;
            cmbCategory.Font = new Font("Segoe UI", 10F);
            cmbCategory.ForeColor = Color.FromArgb(52, 30, 31);
            cmbCategory.Location = new Point(501, 26);
            cmbCategory.Margin = new Padding(4, 3, 10, 2);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(230, 25);
            cmbCategory.TabIndex = 5;
            // 
            // lblCmbUnit
            // 
            lblCmbUnit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblCmbUnit.AutoSize = true;
            lblCmbUnit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCmbUnit.ForeColor = Color.FromArgb(52, 30, 31);
            lblCmbUnit.Location = new Point(744, 7);
            lblCmbUnit.Margin = new Padding(3, 0, 0, 1);
            lblCmbUnit.Name = "lblCmbUnit";
            lblCmbUnit.Size = new Size(31, 15);
            lblCmbUnit.TabIndex = 6;
            lblCmbUnit.Text = "Unit";
            // 
            // cmbUnit
            // 
            cmbUnit.Dock = DockStyle.Fill;
            cmbUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUnit.Enabled = false;
            cmbUnit.Font = new Font("Segoe UI", 10F);
            cmbUnit.ForeColor = Color.FromArgb(52, 30, 31);
            cmbUnit.Location = new Point(745, 26);
            cmbUnit.Margin = new Padding(4, 3, 10, 2);
            cmbUnit.Name = "cmbUnit";
            cmbUnit.Size = new Size(174, 25);
            cmbUnit.TabIndex = 7;
            // 
            // lblCmbSupplier
            // 
            lblCmbSupplier.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblCmbSupplier.AutoSize = true;
            lblCmbSupplier.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCmbSupplier.ForeColor = Color.FromArgb(52, 30, 31);
            lblCmbSupplier.Location = new Point(932, 7);
            lblCmbSupplier.Margin = new Padding(3, 0, 0, 1);
            lblCmbSupplier.Name = "lblCmbSupplier";
            lblCmbSupplier.Size = new Size(53, 15);
            lblCmbSupplier.TabIndex = 8;
            lblCmbSupplier.Text = "Supplier";
            // 
            // cmbSupplier
            // 
            cmbSupplier.Dock = DockStyle.Fill;
            cmbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSupplier.Enabled = false;
            cmbSupplier.Font = new Font("Segoe UI", 10F);
            cmbSupplier.ForeColor = Color.FromArgb(52, 30, 31);
            cmbSupplier.Location = new Point(933, 26);
            cmbSupplier.Margin = new Padding(4, 3, 10, 2);
            cmbSupplier.Name = "cmbSupplier";
            cmbSupplier.Size = new Size(177, 25);
            cmbSupplier.TabIndex = 9;
            // 
            // lblDetail1
            // 
            lblDetail1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblDetail1.AutoSize = true;
            lblDetail1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetail1.ForeColor = Color.FromArgb(52, 30, 31);
            lblDetail1.Location = new Point(13, 61);
            lblDetail1.Name = "lblDetail1";
            lblDetail1.Size = new Size(71, 15);
            lblDetail1.TabIndex = 10;
            lblDetail1.Text = "Description";
            // 
            // txtDescription
            // 
            txtDescription.Dock = DockStyle.Fill;
            txtDescription.Font = new Font("Segoe UI", 10F);
            txtDescription.ForeColor = Color.FromArgb(52, 30, 31);
            txtDescription.Location = new Point(14, 79);
            txtDescription.Margin = new Padding(4, 3, 10, 3);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ReadOnly = true;
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(163, 45);
            txtDescription.TabIndex = 11;
            // 
            // lblDetail2
            // 
            lblDetail2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblDetail2.AutoSize = true;
            lblDetail2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetail2.ForeColor = Color.FromArgb(52, 30, 31);
            lblDetail2.Location = new Point(190, 61);
            lblDetail2.Name = "lblDetail2";
            lblDetail2.Size = new Size(62, 15);
            lblDetail2.TabIndex = 12;
            lblDetail2.Text = "Cost price";
            // 
            // txtCostPrice
            // 
            txtCostPrice.Dock = DockStyle.Fill;
            txtCostPrice.Font = new Font("Segoe UI", 10F);
            txtCostPrice.ForeColor = Color.FromArgb(52, 30, 31);
            txtCostPrice.Location = new Point(191, 79);
            txtCostPrice.Margin = new Padding(4, 3, 10, 3);
            txtCostPrice.Name = "txtCostPrice";
            txtCostPrice.ReadOnly = true;
            txtCostPrice.Size = new Size(296, 25);
            txtCostPrice.TabIndex = 13;
            // 
            // lblDetail3
            // 
            lblDetail3.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblDetail3.AutoSize = true;
            lblDetail3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetail3.ForeColor = Color.FromArgb(52, 30, 31);
            lblDetail3.Location = new Point(500, 61);
            lblDetail3.Name = "lblDetail3";
            lblDetail3.Size = new Size(75, 15);
            lblDetail3.TabIndex = 14;
            lblDetail3.Text = "Selling price";
            // 
            // txtSellingPrice
            // 
            txtSellingPrice.Dock = DockStyle.Fill;
            txtSellingPrice.Font = new Font("Segoe UI", 10F);
            txtSellingPrice.ForeColor = Color.FromArgb(52, 30, 31);
            txtSellingPrice.Location = new Point(501, 79);
            txtSellingPrice.Margin = new Padding(4, 3, 10, 3);
            txtSellingPrice.Name = "txtSellingPrice";
            txtSellingPrice.ReadOnly = true;
            txtSellingPrice.Size = new Size(230, 25);
            txtSellingPrice.TabIndex = 15;
            // 
            // lblDetail4
            // 
            lblDetail4.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblDetail4.AutoSize = true;
            lblDetail4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetail4.ForeColor = Color.FromArgb(52, 30, 31);
            lblDetail4.Location = new Point(744, 61);
            lblDetail4.Name = "lblDetail4";
            lblDetail4.Size = new Size(83, 15);
            lblDetail4.TabIndex = 16;
            lblDetail4.Text = "Reorder level";
            // 
            // txtReorderLevel
            // 
            txtReorderLevel.Dock = DockStyle.Fill;
            txtReorderLevel.Font = new Font("Segoe UI", 10F);
            txtReorderLevel.ForeColor = Color.FromArgb(52, 30, 31);
            txtReorderLevel.Location = new Point(745, 79);
            txtReorderLevel.Margin = new Padding(4, 3, 10, 3);
            txtReorderLevel.Name = "txtReorderLevel";
            txtReorderLevel.ReadOnly = true;
            txtReorderLevel.Size = new Size(174, 25);
            txtReorderLevel.TabIndex = 17;
            // 
            // lblDetail5
            // 
            lblDetail5.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblDetail5.AutoSize = true;
            lblDetail5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetail5.ForeColor = Color.FromArgb(52, 30, 31);
            lblDetail5.Location = new Point(932, 61);
            lblDetail5.Name = "lblDetail5";
            lblDetail5.Size = new Size(42, 15);
            lblDetail5.TabIndex = 18;
            lblDetail5.Text = "Status";
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Dock = DockStyle.Fill;
            chkIsActive.Enabled = false;
            chkIsActive.Font = new Font("Segoe UI", 10F);
            chkIsActive.ForeColor = Color.FromArgb(52, 30, 31);
            chkIsActive.Location = new Point(933, 79);
            chkIsActive.Margin = new Padding(4, 3, 10, 3);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(177, 45);
            chkIsActive.TabIndex = 19;
            chkIsActive.Text = "Active";
            // 
            // pnlProductDetailsHeader
            // 
            pnlProductDetailsHeader.BackColor = Color.FromArgb(142, 21, 35);
            pnlProductDetailsHeader.Controls.Add(lblProductDetails);
            pnlProductDetailsHeader.Controls.Add(picSelectedProduct);
            pnlProductDetailsHeader.Dock = DockStyle.Top;
            pnlProductDetailsHeader.Location = new Point(0, 0);
            pnlProductDetailsHeader.Name = "pnlProductDetailsHeader";
            pnlProductDetailsHeader.Size = new Size(1130, 40);
            pnlProductDetailsHeader.TabIndex = 1;
            // 
            // lblProductDetails
            // 
            lblProductDetails.AutoSize = true;
            lblProductDetails.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblProductDetails.ForeColor = Color.White;
            lblProductDetails.Location = new Point(12, 8);
            lblProductDetails.Name = "lblProductDetails";
            lblProductDetails.Size = new Size(139, 21);
            lblProductDetails.TabIndex = 0;
            lblProductDetails.Text = "Selected Product";
            // 
            // picSelectedProduct
            // 
            picSelectedProduct.Dock = DockStyle.Right;
            picSelectedProduct.Image = Properties.Resources.image_removebg_preview;
            picSelectedProduct.Location = new Point(1074, 0);
            picSelectedProduct.Name = "picSelectedProduct";
            picSelectedProduct.Padding = new Padding(0, 4, 12, 4);
            picSelectedProduct.Size = new Size(56, 40);
            picSelectedProduct.SizeMode = PictureBoxSizeMode.Zoom;
            picSelectedProduct.TabIndex = 1;
            picSelectedProduct.TabStop = false;
            // 
            // ProductManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 246);
            Controls.Add(pageLayout);
            MinimumSize = new Size(820, 635);
            Name = "ProductManagement";
            Padding = new Padding(12, 14, 12, 12);
            Size = new Size(1156, 959);
            pageLayout.ResumeLayout(false);
            pnlPageHeader.ResumeLayout(false);
            pnlPageHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picProductsOverview).EndInit();
            pnlFilters.ResumeLayout(false);
            filterLayout.ResumeLayout(false);
            filterLayout.PerformLayout();
            filterActions.ResumeLayout(false);
            pnlProductList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            pnlSubProduct.ResumeLayout(false);
            pnlSubProduct.PerformLayout();
            listActions.ResumeLayout(false);
            pnlProductDetails.ResumeLayout(false);
            detailsLayout.ResumeLayout(false);
            detailsLayout.PerformLayout();
            pnlProductDetailsHeader.ResumeLayout(false);
            pnlProductDetailsHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picSelectedProduct).EndInit();
            ResumeLayout(false);
        }
    }
}
