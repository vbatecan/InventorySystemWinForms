namespace InventorySystem.Forms.Manager {
    partial class ManagerForm {
        private Panel header;
        private Label title;
        private Button btnLogout;
        private TabControl tabControl1;
        private TabPage tabDashboard;
        private ManagerDashboard dashboard;
        private TabPage tabProducts;
        private ProductManagement products;
        private TabPage tabStock;
        private InventoryMonitoring monitoring;
        private TabPage tabSuppliers;
        private DataGridView dgvSuppliers;
        private TabPage tabCategories;
        private DataGridView dgvCategories;
        private TabPage tabUnits;
        private DataGridView dgvUnits;
        private TabPage tabReports;
        private InventoryReports reports;
        private DataGridViewTextBoxColumn colSupplier;
        private DataGridViewTextBoxColumn colContact;
        private DataGridViewTextBoxColumn colPhone;
        private DataGridViewTextBoxColumn colEmail;
        private DataGridViewTextBoxColumn colAddress;
        private DataGridViewCheckBoxColumn colSupplierActive;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colDescription;
        private DataGridViewCheckBoxColumn colCategoryActive;
        private DataGridViewTextBoxColumn colUnit;
        private DataGridViewTextBoxColumn colSymbol;
        private DataGridViewCheckBoxColumn colFractional;

        private void InitializeComponent()
        {
            header = new Panel();
            title = new Label();
            btnLogout = new Button();
            tabControl1 = new TabControl();
            tabDashboard = new TabPage();
            dashboard = new ManagerDashboard();
            tabProducts = new TabPage();
            products = new ProductManagement();
            tabStock = new TabPage();
            monitoring = new InventoryMonitoring();
            tabSuppliers = new TabPage();
            dgvSuppliers = new DataGridView();
            tabCategories = new TabPage();
            dgvCategories = new DataGridView();
            tabUnits = new TabPage();
            dgvUnits = new DataGridView();
            tabReports = new TabPage();
            reports = new InventoryReports();
            colSupplier = new DataGridViewTextBoxColumn();
            colContact = new DataGridViewTextBoxColumn();
            colPhone = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            colAddress = new DataGridViewTextBoxColumn();
            colSupplierActive = new DataGridViewCheckBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colDescription = new DataGridViewTextBoxColumn();
            colCategoryActive = new DataGridViewCheckBoxColumn();
            colUnit = new DataGridViewTextBoxColumn();
            colSymbol = new DataGridViewTextBoxColumn();
            colFractional = new DataGridViewCheckBoxColumn();
            SuspendLayout();

            header.BackColor = Color.MidnightBlue;
            header.Dock = DockStyle.Top;
            header.Height = 52;
            header.Controls.Add(title);
            header.Controls.Add(btnLogout);

            title.Text = "Inventory System";
            title.ForeColor = Color.White;
            title.Font = new Font("Segoe UI", 18F);
            title.Location = new Point(12, 8);
            title.AutoSize = true;

            btnLogout.Text = "Logout";
            btnLogout.BackColor = Color.DarkRed;
            btnLogout.ForeColor = Color.White;
            btnLogout.Dock = DockStyle.Right;
            btnLogout.Width = 94;
            btnLogout.Click += btnLogout_Click;

            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Font = new Font("Segoe UI", 12F);
            tabControl1.TabPages.AddRange(new TabPage[] { tabDashboard, tabProducts, tabStock, tabSuppliers, tabCategories, tabUnits, tabReports });
            tabControl1.SelectedIndex = 0;

            tabDashboard.Text = "Dashboard";
            tabDashboard.AutoScroll = true;
            tabDashboard.AutoScrollMinSize = new Size(984, 636);
            dashboard.MinimumSize = new Size(984, 636);
            tabDashboard.Controls.Add(dashboard);

            tabProducts.Text = "Products";
            tabProducts.AutoScroll = true;
            tabProducts.AutoScrollMinSize = new Size(984, 636);
            products.MinimumSize = new Size(984, 636);
            tabProducts.Controls.Add(products);

            tabStock.Text = "Inventory Monitoring";
            tabStock.AutoScroll = true;
            tabStock.AutoScrollMinSize = new Size(1387, 808);
            monitoring.MinimumSize = new Size(1387, 808);
            tabStock.Controls.Add(monitoring);

            tabSuppliers.Text = "Suppliers";
            tabSuppliers.AutoScroll = true;
            dgvSuppliers.Dock = DockStyle.Fill;
            dgvSuppliers.ReadOnly = true;
            dgvSuppliers.AllowUserToAddRows = false;
            dgvSuppliers.AllowUserToDeleteRows = false;
            dgvSuppliers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSuppliers.AutoGenerateColumns = false;
            dgvSuppliers.Name = "dgvSuppliers";
            dgvSuppliers.Columns.AddRange(new DataGridViewColumn[] { colSupplier, colContact, colPhone, colEmail, colAddress, colSupplierActive });
            tabSuppliers.Controls.Add(dgvSuppliers);

            colSupplier.Name = "colSupplier";
            colSupplier.HeaderText = "Supplier";
            colSupplier.DataPropertyName = "Supplier";
            colContact.Name = "colContact";
            colContact.HeaderText = "Contact";
            colContact.DataPropertyName = "Contact";
            colPhone.Name = "colPhone";
            colPhone.HeaderText = "Phone";
            colPhone.DataPropertyName = "Phone";
            colEmail.Name = "colEmail";
            colEmail.HeaderText = "Email";
            colEmail.DataPropertyName = "Email";
            colAddress.Name = "colAddress";
            colAddress.HeaderText = "Address";
            colAddress.DataPropertyName = "Address";
            colSupplierActive.Name = "colSupplierActive";
            colSupplierActive.HeaderText = "Active";
            colSupplierActive.DataPropertyName = "Active";

            tabCategories.Text = "Categories";
            tabCategories.AutoScroll = true;
            dgvCategories.Dock = DockStyle.Fill;
            dgvCategories.ReadOnly = true;
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AllowUserToDeleteRows = false;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.AutoGenerateColumns = false;
            dgvCategories.Name = "dgvCategories";
            dgvCategories.Columns.AddRange(new DataGridViewColumn[] { colCategory, colDescription, colCategoryActive });
            tabCategories.Controls.Add(dgvCategories);

            colCategory.Name = "colCategory";
            colCategory.HeaderText = "Category";
            colCategory.DataPropertyName = "Category";
            colDescription.Name = "colDescription";
            colDescription.HeaderText = "Description";
            colDescription.DataPropertyName = "Description";
            colCategoryActive.Name = "colCategoryActive";
            colCategoryActive.HeaderText = "Active";
            colCategoryActive.DataPropertyName = "Active";

            tabUnits.Text = "Units";
            tabUnits.AutoScroll = true;
            dgvUnits.Dock = DockStyle.Fill;
            dgvUnits.ReadOnly = true;
            dgvUnits.AllowUserToAddRows = false;
            dgvUnits.AllowUserToDeleteRows = false;
            dgvUnits.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUnits.AutoGenerateColumns = false;
            dgvUnits.Name = "dgvUnits";
            dgvUnits.Columns.AddRange(new DataGridViewColumn[] { colUnit, colSymbol, colFractional });
            tabUnits.Controls.Add(dgvUnits);

            colUnit.Name = "colUnit";
            colUnit.HeaderText = "Unit";
            colUnit.DataPropertyName = "Unit";
            colSymbol.Name = "colSymbol";
            colSymbol.HeaderText = "Symbol";
            colSymbol.DataPropertyName = "Symbol";
            colFractional.Name = "colFractional";
            colFractional.HeaderText = "Allows Fractions";
            colFractional.DataPropertyName = "Fractional";

            tabReports.Text = "Reports";
            tabReports.AutoScroll = true;
            tabReports.AutoScrollMinSize = new Size(1387, 808);
            reports.MinimumSize = new Size(1387, 808);
            tabReports.Controls.Add(reports);

            dashboard.AddProduct += dashboard_AddProduct;
            dashboard.EditProduct += dashboard_EditProduct;
            dashboard.SearchInventory += dashboard_SearchInventory;
            dashboard.ViewReports += dashboard_ViewReports;
            dashboard.ViewActivity += dashboard_ViewActivity;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 720);
            Controls.Add(tabControl1);
            Controls.Add(header);
            Name = "ManagerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Inventory System - Manager";
            WindowState = FormWindowState.Maximized;
            Shown += ManagerForm_Shown;
            FormClosed += ManagerForm_FormClosed;
            ResumeLayout(false);
        }
    }
}
