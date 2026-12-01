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

        private void InitializeComponent()
        {
            pageLayout = new TableLayoutPanel();
            pnlPageHeader = new Panel();
            picProductsOverview = new PictureBox();
            picSelectedProduct = new PictureBox();
            lblProductManagement = new Label();
            lblSubtitle = new Label();
            pnlFilters = new Panel();
            filterLayout = new TableLayoutPanel();
            lblSearch = new Label();
            txtProductSearch = new TextBox();
            filterActions = new FlowLayoutPanel();
            btnAdd = new Button();
            btnSearch = new Button();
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
            listActions = new FlowLayoutPanel();
            btnDeactivate = new Button();
            btnEdit = new Button();
            pnlProductList = new Panel();
            pnlSubProduct = new Panel();
            lblProductList = new Label();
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
            pnlProductDetails = new Panel();
            pnlProductDetailsHeader = new Panel();
            lblProductDetails = new Label();

            SuspendLayout();
            pageLayout.SuspendLayout();
            pnlPageHeader.SuspendLayout();
            pnlFilters.SuspendLayout();
            filterLayout.SuspendLayout();
            filterActions.SuspendLayout();
            listActions.SuspendLayout();
            pnlProductList.SuspendLayout();
            pnlSubProduct.SuspendLayout();
            detailsLayout.SuspendLayout();
            pnlProductDetails.SuspendLayout();
            pnlProductDetailsHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize) dataGridView1).BeginInit();

            pageLayout.Name = "pageLayout";
            pageLayout.ColumnCount = 1;
            pageLayout.RowCount = 4;
            pageLayout.Margin = new Padding(0);
            pageLayout.Dock = DockStyle.Fill;

            pnlPageHeader.Name = "pnlPageHeader";
            pnlPageHeader.Dock = DockStyle.Fill;
            pnlPageHeader.Margin = new Padding(0, 0, 0, 14);
            pnlPageHeader.BackColor = Color.FromArgb(255, 248, 246);

            lblProductManagement.Name = "lblProductManagement";
            lblProductManagement.Text = "Product Management";
            lblProductManagement.AutoSize = true;
            lblProductManagement.ForeColor = Color.FromArgb(111, 20, 33);
            lblProductManagement.Location = new Point(10, 10);
            lblProductManagement.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);

            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Search, add, edit, and deactivate products.";
            lblSubtitle.AutoSize = true;
            lblSubtitle.ForeColor = Color.FromArgb(86, 48, 44);
            lblSubtitle.Location = new Point(11, 48);
            lblSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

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
            lblSearch.Text = "Search products";
            lblSearch.AutoSize = true;
            lblSearch.ForeColor = Color.FromArgb(52, 30, 31);
            lblSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSearch.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            lblSearch.Margin = new Padding(3, 0, 0, 1);

            txtProductSearch.Name = "txtProductSearch";
            txtProductSearch.ForeColor = Color.FromArgb(52, 30, 31);
            txtProductSearch.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtProductSearch.Margin = new Padding(4, 3, 10, 2);
            txtProductSearch.Dock = DockStyle.Fill;
            txtProductSearch.PlaceholderText = "SKU or product name";

            filterActions.Name = "filterActions";
            filterActions.Dock = DockStyle.Fill;
            filterActions.Margin = new Padding(0);
            filterActions.FlowDirection = FlowDirection.RightToLeft;
            filterActions.WrapContents = false;
            filterActions.Padding = new Padding(0, 1, 0, 0);

            btnAdd.Name = "btnAdd";
            btnAdd.Text = "Add Product";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatAppearance.BorderColor = Color.FromArgb(142, 21, 35);
            btnAdd.FlatAppearance.MouseOverBackColor = Color.FromArgb(166, 55, 37);
            btnAdd.BackColor = Color.FromArgb(142, 21, 35);
            btnAdd.ForeColor = Color.White;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnAdd.Size = new Size(130, 31);
            btnAdd.Margin = new Padding(8, 2, 0, 2);

            btnSearch.Name = "btnSearch";
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.FlatAppearance.BorderSize = 1;
            btnSearch.FlatAppearance.BorderColor = Color.FromArgb(221, 171, 161);
            btnSearch.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 224, 220);
            btnSearch.BackColor = Color.White;
            btnSearch.ForeColor = Color.FromArgb(142, 21, 35);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnSearch.Size = new Size(106, 31);
            btnSearch.Margin = new Padding(8, 2, 0, 2);

            dataGridView1.Name = "dataGridView1";
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.GridColor = Color.FromArgb(221, 171, 161);
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.ColumnHeadersHeight = 36;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowTemplate.Height = 30;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(250, 224, 220);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(52, 30, 31);
            dataGridView1.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 224, 220);
            dataGridView1.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(52, 30, 31);
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridView1.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.DefaultCellStyle.ForeColor = Color.FromArgb(52, 30, 31);
            dataGridView1.DefaultCellStyle.BackColor = Color.White;
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(142, 21, 35);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 248, 246);
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular);

            Column1.Name = "Column1";
            Column1.HeaderText = "SKU";
            Column1.FillWeight = 78F;
            Column1.MinimumWidth = 54;
            Column1.ReadOnly = true;

            Column2.Name = "Column2";
            Column2.HeaderText = "Product Name";
            Column2.FillWeight = 140F;
            Column2.MinimumWidth = 54;
            Column2.ReadOnly = true;

            Column3.Name = "Column3";
            Column3.HeaderText = "Description";
            Column3.FillWeight = 135F;
            Column3.MinimumWidth = 54;
            Column3.ReadOnly = true;

            Column4.Name = "Column4";
            Column4.HeaderText = "Category";
            Column4.FillWeight = 85F;
            Column4.MinimumWidth = 54;
            Column4.ReadOnly = true;

            Column5.Name = "Column5";
            Column5.HeaderText = "Unit";
            Column5.FillWeight = 58F;
            Column5.MinimumWidth = 54;
            Column5.ReadOnly = true;

            Column6.Name = "Column6";
            Column6.HeaderText = "Supplier";
            Column6.FillWeight = 95F;
            Column6.MinimumWidth = 54;
            Column6.ReadOnly = true;

            Column7.Name = "Column7";
            Column7.HeaderText = "Cost Price";
            Column7.FillWeight = 76F;
            Column7.MinimumWidth = 54;
            Column7.ReadOnly = true;
            Column7.DefaultCellStyle.Format = "N2";
            Column7.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            Column8.Name = "Column8";
            Column8.HeaderText = "Selling Price";
            Column8.FillWeight = 76F;
            Column8.MinimumWidth = 54;
            Column8.ReadOnly = true;
            Column8.DefaultCellStyle.Format = "N2";
            Column8.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            Column9.Name = "Column9";
            Column9.HeaderText = "Reorder Level";
            Column9.FillWeight = 76F;
            Column9.MinimumWidth = 54;
            Column9.ReadOnly = true;
            Column9.DefaultCellStyle.Format = "0.###";
            Column9.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            Column10.Name = "Column10";
            Column10.HeaderText = "Status";
            Column10.FillWeight = 72F;
            Column10.MinimumWidth = 54;
            Column10.ReadOnly = true;

            listActions.Name = "listActions";
            listActions.Dock = DockStyle.Right;
            listActions.Margin = new Padding(0);
            listActions.FlowDirection = FlowDirection.RightToLeft;
            listActions.WrapContents = false;
            listActions.Padding = new Padding(0, 2, 9, 0);
            listActions.Width = 215;

            btnDeactivate.Name = "btnDeactivate";
            btnDeactivate.Text = "Deactivate";
            btnDeactivate.UseVisualStyleBackColor = false;
            btnDeactivate.FlatStyle = FlatStyle.Flat;
            btnDeactivate.FlatAppearance.BorderSize = 1;
            btnDeactivate.FlatAppearance.BorderColor = Color.FromArgb(221, 171, 161);
            btnDeactivate.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 224, 220);
            btnDeactivate.BackColor = Color.White;
            btnDeactivate.ForeColor = Color.FromArgb(142, 21, 35);
            btnDeactivate.Cursor = Cursors.Hand;
            btnDeactivate.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnDeactivate.Size = new Size(106, 31);
            btnDeactivate.Margin = new Padding(8, 2, 0, 2);
            btnDeactivate.Enabled = false;

            btnEdit.Name = "btnEdit";
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.FlatAppearance.BorderSize = 1;
            btnEdit.FlatAppearance.BorderColor = Color.FromArgb(221, 171, 161);
            btnEdit.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 224, 220);
            btnEdit.BackColor = Color.White;
            btnEdit.ForeColor = Color.FromArgb(142, 21, 35);
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnEdit.Size = new Size(83, 31);
            btnEdit.Margin = new Padding(8, 2, 0, 2);
            btnEdit.Enabled = false;

            pnlProductList.Name = "pnlProductList";
            pnlProductList.Dock = DockStyle.Fill;
            pnlProductList.Margin = new Padding(0);
            pnlProductList.BackColor = Color.White;
            pnlProductList.BorderStyle = BorderStyle.FixedSingle;

            pnlSubProduct.Name = "pnlSubProduct";
            pnlSubProduct.Dock = DockStyle.Top;
            pnlSubProduct.Height = 40;
            pnlSubProduct.BackColor = Color.FromArgb(142, 21, 35);

            lblProductList.Name = "lblProductList";
            lblProductList.Text = "Products List";
            lblProductList.AutoSize = true;
            lblProductList.ForeColor = Color.White;
            lblProductList.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblProductList.Location = new Point(12, 8);

            detailsLayout.Name = "detailsLayout";
            detailsLayout.ColumnCount = 5;
            detailsLayout.RowCount = 4;
            detailsLayout.Margin = new Padding(0);
            detailsLayout.Dock = DockStyle.Fill;
            detailsLayout.Padding = new Padding(10, 5, 10, 5);

            lblTxtSku.Name = "lblTxtSku";
            lblTxtSku.Text = "SKU";
            lblTxtSku.AutoSize = true;
            lblTxtSku.ForeColor = Color.FromArgb(52, 30, 31);
            lblTxtSku.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTxtSku.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            lblTxtSku.Margin = new Padding(3, 0, 0, 1);

            txtSku.Name = "txtSku";
            txtSku.ForeColor = Color.FromArgb(52, 30, 31);
            txtSku.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtSku.Margin = new Padding(4, 3, 10, 2);
            txtSku.Dock = DockStyle.Fill;
            txtSku.ReadOnly = true;

            lblTxtProductName.Name = "lblTxtProductName";
            lblTxtProductName.Text = "Product name";
            lblTxtProductName.AutoSize = true;
            lblTxtProductName.ForeColor = Color.FromArgb(52, 30, 31);
            lblTxtProductName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTxtProductName.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            lblTxtProductName.Margin = new Padding(3, 0, 0, 1);

            txtProductName.Name = "txtProductName";
            txtProductName.ForeColor = Color.FromArgb(52, 30, 31);
            txtProductName.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtProductName.Margin = new Padding(4, 3, 10, 2);
            txtProductName.Dock = DockStyle.Fill;
            txtProductName.ReadOnly = true;

            lblCmbCategory.Name = "lblCmbCategory";
            lblCmbCategory.Text = "Category";
            lblCmbCategory.AutoSize = true;
            lblCmbCategory.ForeColor = Color.FromArgb(52, 30, 31);
            lblCmbCategory.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCmbCategory.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            lblCmbCategory.Margin = new Padding(3, 0, 0, 1);

            cmbCategory.Name = "cmbCategory";
            cmbCategory.ForeColor = Color.FromArgb(52, 30, 31);
            cmbCategory.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FlatStyle = FlatStyle.Standard;
            cmbCategory.Margin = new Padding(4, 3, 10, 2);
            cmbCategory.Dock = DockStyle.Fill;
            cmbCategory.Enabled = false;

            lblCmbUnit.Name = "lblCmbUnit";
            lblCmbUnit.Text = "Unit";
            lblCmbUnit.AutoSize = true;
            lblCmbUnit.ForeColor = Color.FromArgb(52, 30, 31);
            lblCmbUnit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCmbUnit.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            lblCmbUnit.Margin = new Padding(3, 0, 0, 1);

            cmbUnit.Name = "cmbUnit";
            cmbUnit.ForeColor = Color.FromArgb(52, 30, 31);
            cmbUnit.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            cmbUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUnit.FlatStyle = FlatStyle.Standard;
            cmbUnit.Margin = new Padding(4, 3, 10, 2);
            cmbUnit.Dock = DockStyle.Fill;
            cmbUnit.Enabled = false;

            lblCmbSupplier.Name = "lblCmbSupplier";
            lblCmbSupplier.Text = "Supplier";
            lblCmbSupplier.AutoSize = true;
            lblCmbSupplier.ForeColor = Color.FromArgb(52, 30, 31);
            lblCmbSupplier.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCmbSupplier.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            lblCmbSupplier.Margin = new Padding(3, 0, 0, 1);

            cmbSupplier.Name = "cmbSupplier";
            cmbSupplier.ForeColor = Color.FromArgb(52, 30, 31);
            cmbSupplier.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            cmbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSupplier.FlatStyle = FlatStyle.Standard;
            cmbSupplier.Margin = new Padding(4, 3, 10, 2);
            cmbSupplier.Dock = DockStyle.Fill;
            cmbSupplier.Enabled = false;

            lblDetail1.Name = "lblDetail1";
            lblDetail1.Text = "Description";
            lblDetail1.AutoSize = true;
            lblDetail1.ForeColor = Color.FromArgb(52, 30, 31);
            lblDetail1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetail1.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;

            txtDescription.Name = "txtDescription";
            txtDescription.ForeColor = Color.FromArgb(52, 30, 31);
            txtDescription.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtDescription.Dock = DockStyle.Fill;
            txtDescription.Margin = new Padding(4, 3, 10, 3);
            txtDescription.Multiline = true;
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.ReadOnly = true;

            lblDetail2.Name = "lblDetail2";
            lblDetail2.Text = "Cost price";
            lblDetail2.AutoSize = true;
            lblDetail2.ForeColor = Color.FromArgb(52, 30, 31);
            lblDetail2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetail2.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;

            txtCostPrice.Name = "txtCostPrice";
            txtCostPrice.ForeColor = Color.FromArgb(52, 30, 31);
            txtCostPrice.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtCostPrice.Dock = DockStyle.Fill;
            txtCostPrice.Margin = new Padding(4, 3, 10, 3);
            txtCostPrice.ReadOnly = true;

            lblDetail3.Name = "lblDetail3";
            lblDetail3.Text = "Selling price";
            lblDetail3.AutoSize = true;
            lblDetail3.ForeColor = Color.FromArgb(52, 30, 31);
            lblDetail3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetail3.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;

            txtSellingPrice.Name = "txtSellingPrice";
            txtSellingPrice.ForeColor = Color.FromArgb(52, 30, 31);
            txtSellingPrice.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtSellingPrice.Dock = DockStyle.Fill;
            txtSellingPrice.Margin = new Padding(4, 3, 10, 3);
            txtSellingPrice.ReadOnly = true;

            lblDetail4.Name = "lblDetail4";
            lblDetail4.Text = "Reorder level";
            lblDetail4.AutoSize = true;
            lblDetail4.ForeColor = Color.FromArgb(52, 30, 31);
            lblDetail4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetail4.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;

            txtReorderLevel.Name = "txtReorderLevel";
            txtReorderLevel.ForeColor = Color.FromArgb(52, 30, 31);
            txtReorderLevel.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtReorderLevel.Dock = DockStyle.Fill;
            txtReorderLevel.Margin = new Padding(4, 3, 10, 3);
            txtReorderLevel.ReadOnly = true;

            lblDetail5.Name = "lblDetail5";
            lblDetail5.Text = "Status";
            lblDetail5.AutoSize = true;
            lblDetail5.ForeColor = Color.FromArgb(52, 30, 31);
            lblDetail5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetail5.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;

            chkIsActive.Name = "chkIsActive";
            chkIsActive.ForeColor = Color.FromArgb(52, 30, 31);
            chkIsActive.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            chkIsActive.Dock = DockStyle.Fill;
            chkIsActive.Margin = new Padding(4, 3, 10, 3);
            chkIsActive.Text = "Active";
            chkIsActive.Enabled = false;
            chkIsActive.AutoSize = true;

            pnlProductDetails.Name = "pnlProductDetails";
            pnlProductDetails.Dock = DockStyle.Fill;
            pnlProductDetails.Margin = new Padding(0, 14, 0, 0);
            pnlProductDetails.BackColor = Color.White;
            pnlProductDetails.BorderStyle = BorderStyle.FixedSingle;

            pnlProductDetailsHeader.Name = "pnlProductDetailsHeader";
            pnlProductDetailsHeader.Dock = DockStyle.Top;
            pnlProductDetailsHeader.Height = 40;
            pnlProductDetailsHeader.BackColor = Color.FromArgb(142, 21, 35);

            lblProductDetails.Name = "lblProductDetails";
            lblProductDetails.Text = "Selected Product";
            lblProductDetails.AutoSize = true;
            lblProductDetails.ForeColor = Color.White;
            lblProductDetails.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblProductDetails.Location = new Point(12, 8);

            pageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            picProductsOverview.Name = "picProductsOverview";
            picProductsOverview.Image = Properties.Resources.prodmage;
            picProductsOverview.SizeMode = PictureBoxSizeMode.Zoom;
            picProductsOverview.Dock = DockStyle.Right;
            picProductsOverview.TabStop = false;
            picProductsOverview.Width = 87;
            picProductsOverview.Padding = new Padding(0, 3, 12, 6);

            picSelectedProduct.Name = "picSelectedProduct";
            picSelectedProduct.Image = Properties.Resources.image_removebg_preview;
            picSelectedProduct.SizeMode = PictureBoxSizeMode.Zoom;
            picSelectedProduct.Dock = DockStyle.Right;
            picSelectedProduct.TabStop = false;
            picSelectedProduct.Width = 56;
            picSelectedProduct.Padding = new Padding(0, 4, 12, 4);
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 89F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 81F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 188F));
            pnlPageHeader.Controls.Add(lblProductManagement);
            pnlPageHeader.Controls.Add(lblSubtitle);
            pnlPageHeader.Controls.Add(picProductsOverview);
            pageLayout.Controls.Add(pnlPageHeader, 0, 0);
            Controls.Add(pageLayout);
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 269F));
            filterLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 19F));
            filterLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            pnlFilters.Controls.Add(filterLayout);
            filterLayout.Controls.Add(lblSearch, 0, 0);
            filterLayout.Controls.Add(txtProductSearch, 0, 1);
            btnAdd.Click += btnAdd_Click;
            filterActions.Controls.Add(btnAdd);
            btnSearch.Click += btnSearch_Click;
            filterActions.Controls.Add(btnSearch);
            filterLayout.Controls.Add(filterActions, 1, 1);
            pageLayout.Controls.Add(pnlFilters, 0, 1);
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6, Column7, Column8, Column9, Column10 });
            dataGridView1.SelectionChanged += grid_SelectionChanged;
            btnDeactivate.Click += btnDeactivate_Click;
            listActions.Controls.Add(btnDeactivate);
            btnEdit.Click += btnEdit_Click;
            listActions.Controls.Add(btnEdit);
            pnlSubProduct.Controls.Add(lblProductList);
            pnlSubProduct.Controls.Add(listActions);
            pnlProductList.Controls.Add(dataGridView1);
            pnlProductList.Controls.Add(pnlSubProduct);
            pageLayout.Controls.Add(pnlProductList, 0, 2);
            detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
            detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17F));
            detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17F));
            detailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
            detailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            detailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 19F));
            detailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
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
            pnlProductDetailsHeader.Controls.Add(lblProductDetails);
            pnlProductDetailsHeader.Controls.Add(picSelectedProduct);
            pnlProductDetails.Controls.Add(detailsLayout);
            pnlProductDetails.Controls.Add(pnlProductDetailsHeader);
            pageLayout.Controls.Add(pnlProductDetails, 0, 3);

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 246);
            Dock = DockStyle.Fill;
            Padding = new Padding(12, 14, 12, 12);
            MinimumSize = new Size(820, 635);
            Size = new Size(1004, 636);
            Name = "ProductManagement";
            ((System.ComponentModel.ISupportInitialize) dataGridView1).EndInit();
            pnlProductDetailsHeader.ResumeLayout(false);
            pnlProductDetails.ResumeLayout(false);
            detailsLayout.ResumeLayout(false);
            pnlSubProduct.ResumeLayout(false);
            pnlProductList.ResumeLayout(false);
            listActions.ResumeLayout(false);
            filterActions.ResumeLayout(false);
            filterLayout.ResumeLayout(false);
            pnlFilters.ResumeLayout(false);
            pnlPageHeader.ResumeLayout(false);
            pageLayout.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
