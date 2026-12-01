using System.Windows.Forms.DataVisualization.Charting;

namespace InventorySystem.Forms.Manager {
    partial class ManagerDashboard {
        private TableLayoutPanel pageLayout;
        private Panel pnlPageHeader;
        private PictureBox picDashboardOverview;
        private PictureBox picProductCount;
        private PictureBox picStockTotal;
        private PictureBox picLowStock;
        private PictureBox picStockMovements;
        private PictureBox picAddProduct;
        private PictureBox picEditProduct;
        private PictureBox picSearchInventory;
        private PictureBox picViewReports;
        private Label lblTitle;
        private Label lblSubTitle;
        private TableLayoutPanel metricsLayout;
        private Panel pnlMetric1;
        private Label lblTotalProducts;
        private Label lblNumProduct;
        private Panel pnlMetric2;
        private Label lblTotalStock;
        private Label lblNumStocks;
        private Panel pnlMetric3;
        private Label lblLowStock;
        private Label lblNumLowStock;
        private Panel pnlMetric4;
        private Label lblTotalMovement;
        private Label lblNumMovement;
        private TableLayoutPanel overviewLayout;
        private Chart chartInventory;
        private ChartArea chartInventoryArea;
        private Series stockSeries;
        private Panel pnlInventoryOverview;
        private Panel pnlInventoryOverviewSub;
        private Label lblInventoryOverview;
        private TableLayoutPanel quickActionsLayout;
        private Button btnAddProduct;
        private Button btnEditProduct;
        private Button btnSearchInventory;
        private Button btnViewReports;
        private Panel pnlQuickActions;
        private Panel pnlQuickActionsSub;
        private Label lblQuickActions;
        private DataGridView dgvRecentActivity;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colAction;
        private DataGridViewTextBoxColumn colDetails;
        private DataGridViewTextBoxColumn colCreator;
        private FlowLayoutPanel activityActions;
        private Button btnViewAll;
        private Panel pnlRecentActivity;
        private Panel pnlActivityHeader;
        private Label lblRecentActivity;

        private void InitializeComponent()
        {
            pageLayout = new TableLayoutPanel();
            pnlPageHeader = new Panel();
            picDashboardOverview = new PictureBox();
            picProductCount = new PictureBox();
            picStockTotal = new PictureBox();
            picLowStock = new PictureBox();
            picStockMovements = new PictureBox();
            picAddProduct = new PictureBox();
            picEditProduct = new PictureBox();
            picSearchInventory = new PictureBox();
            picViewReports = new PictureBox();
            lblTitle = new Label();
            lblSubTitle = new Label();
            metricsLayout = new TableLayoutPanel();
            pnlMetric1 = new Panel();
            lblTotalProducts = new Label();
            lblNumProduct = new Label();
            pnlMetric2 = new Panel();
            lblTotalStock = new Label();
            lblNumStocks = new Label();
            pnlMetric3 = new Panel();
            lblLowStock = new Label();
            lblNumLowStock = new Label();
            pnlMetric4 = new Panel();
            lblTotalMovement = new Label();
            lblNumMovement = new Label();
            overviewLayout = new TableLayoutPanel();
            chartInventory = new Chart();
            chartInventoryArea = new ChartArea();
            stockSeries = new Series();
            pnlInventoryOverview = new Panel();
            pnlInventoryOverviewSub = new Panel();
            lblInventoryOverview = new Label();
            quickActionsLayout = new TableLayoutPanel();
            btnAddProduct = new Button();
            btnEditProduct = new Button();
            btnSearchInventory = new Button();
            btnViewReports = new Button();
            pnlQuickActions = new Panel();
            pnlQuickActionsSub = new Panel();
            lblQuickActions = new Label();
            dgvRecentActivity = new DataGridView();
            colDate = new DataGridViewTextBoxColumn();
            colAction = new DataGridViewTextBoxColumn();
            colDetails = new DataGridViewTextBoxColumn();
            colCreator = new DataGridViewTextBoxColumn();
            activityActions = new FlowLayoutPanel();
            btnViewAll = new Button();
            pnlRecentActivity = new Panel();
            pnlActivityHeader = new Panel();
            lblRecentActivity = new Label();

            SuspendLayout();
            pageLayout.SuspendLayout();
            pnlPageHeader.SuspendLayout();
            metricsLayout.SuspendLayout();
            pnlMetric1.SuspendLayout();
            pnlMetric2.SuspendLayout();
            pnlMetric3.SuspendLayout();
            pnlMetric4.SuspendLayout();
            overviewLayout.SuspendLayout();
            pnlInventoryOverview.SuspendLayout();
            pnlInventoryOverviewSub.SuspendLayout();
            quickActionsLayout.SuspendLayout();
            pnlQuickActions.SuspendLayout();
            pnlQuickActionsSub.SuspendLayout();
            activityActions.SuspendLayout();
            pnlRecentActivity.SuspendLayout();
            pnlActivityHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize) chartInventory).BeginInit();
            ((System.ComponentModel.ISupportInitialize) dgvRecentActivity).BeginInit();

            pageLayout.Name = "pageLayout";
            pageLayout.ColumnCount = 1;
            pageLayout.RowCount = 4;
            pageLayout.Margin = new Padding(0);
            pageLayout.Dock = DockStyle.Fill;

            pnlPageHeader.Name = "pnlPageHeader";
            pnlPageHeader.Dock = DockStyle.Fill;
            pnlPageHeader.Margin = new Padding(0, 0, 0, 14);
            pnlPageHeader.BackColor = Color.FromArgb(255, 248, 246);

            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Dashboard";
            lblTitle.AutoSize = true;
            lblTitle.ForeColor = Color.FromArgb(111, 20, 33);
            lblTitle.Location = new Point(10, 10);
            lblTitle.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);

            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Text = "Review inventory, stock levels, and recent activity.";
            lblSubTitle.AutoSize = true;
            lblSubTitle.ForeColor = Color.FromArgb(86, 48, 44);
            lblSubTitle.Location = new Point(11, 48);
            lblSubTitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            metricsLayout.Name = "metricsLayout";
            metricsLayout.ColumnCount = 4;
            metricsLayout.RowCount = 1;
            metricsLayout.Margin = new Padding(0, 0, 0, 14);
            metricsLayout.Dock = DockStyle.Fill;

            pnlMetric1.Name = "pnlMetric1";
            pnlMetric1.Dock = DockStyle.Fill;
            pnlMetric1.Margin = new Padding(0, 0, 12, 0);
            pnlMetric1.BackColor = Color.FromArgb(243, 182, 182);
            pnlMetric1.BorderStyle = BorderStyle.FixedSingle;

            lblTotalProducts.Name = "lblTotalProducts";
            lblTotalProducts.Text = "Total Products";
            lblTotalProducts.AutoSize = true;
            lblTotalProducts.ForeColor = Color.FromArgb(111, 20, 33);
            lblTotalProducts.Location = new Point(14, 10);
            lblTotalProducts.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            lblNumProduct.Name = "lblNumProduct";
            lblNumProduct.Text = "0";
            lblNumProduct.AutoSize = true;
            lblNumProduct.ForeColor = Color.FromArgb(111, 20, 33);
            lblNumProduct.Location = new Point(13, 32);
            lblNumProduct.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);

            pnlMetric2.Name = "pnlMetric2";
            pnlMetric2.Dock = DockStyle.Fill;
            pnlMetric2.Margin = new Padding(0, 0, 12, 0);
            pnlMetric2.BackColor = Color.FromArgb(243, 182, 182);
            pnlMetric2.BorderStyle = BorderStyle.FixedSingle;

            lblTotalStock.Name = "lblTotalStock";
            lblTotalStock.Text = "Total Stock";
            lblTotalStock.AutoSize = true;
            lblTotalStock.ForeColor = Color.FromArgb(111, 20, 33);
            lblTotalStock.Location = new Point(14, 10);
            lblTotalStock.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            lblNumStocks.Name = "lblNumStocks";
            lblNumStocks.Text = "0";
            lblNumStocks.AutoSize = true;
            lblNumStocks.ForeColor = Color.FromArgb(111, 20, 33);
            lblNumStocks.Location = new Point(13, 32);
            lblNumStocks.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);

            pnlMetric3.Name = "pnlMetric3";
            pnlMetric3.Dock = DockStyle.Fill;
            pnlMetric3.Margin = new Padding(0, 0, 12, 0);
            pnlMetric3.BackColor = Color.FromArgb(243, 182, 182);
            pnlMetric3.BorderStyle = BorderStyle.FixedSingle;

            lblLowStock.Name = "lblLowStock";
            lblLowStock.Text = "Below 20 Units";
            lblLowStock.AutoSize = true;
            lblLowStock.ForeColor = Color.FromArgb(111, 20, 33);
            lblLowStock.Location = new Point(14, 10);
            lblLowStock.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            lblNumLowStock.Name = "lblNumLowStock";
            lblNumLowStock.Text = "0";
            lblNumLowStock.AutoSize = true;
            lblNumLowStock.ForeColor = Color.FromArgb(111, 20, 33);
            lblNumLowStock.Location = new Point(13, 32);
            lblNumLowStock.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);

            pnlMetric4.Name = "pnlMetric4";
            pnlMetric4.Dock = DockStyle.Fill;
            pnlMetric4.Margin = new Padding(0, 0, 0, 0);
            pnlMetric4.BackColor = Color.FromArgb(243, 182, 182);
            pnlMetric4.BorderStyle = BorderStyle.FixedSingle;

            lblTotalMovement.Name = "lblTotalMovement";
            lblTotalMovement.Text = "Stock Movements";
            lblTotalMovement.AutoSize = true;
            lblTotalMovement.ForeColor = Color.FromArgb(111, 20, 33);
            lblTotalMovement.Location = new Point(14, 10);
            lblTotalMovement.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            lblNumMovement.Name = "lblNumMovement";
            lblNumMovement.Text = "0";
            lblNumMovement.AutoSize = true;
            lblNumMovement.ForeColor = Color.FromArgb(111, 20, 33);
            lblNumMovement.Location = new Point(13, 32);
            lblNumMovement.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);

            overviewLayout.Name = "overviewLayout";
            overviewLayout.ColumnCount = 2;
            overviewLayout.RowCount = 1;
            overviewLayout.Margin = new Padding(0, 0, 0, 14);
            overviewLayout.Dock = DockStyle.Fill;

            chartInventory.Name = "chartInventory";
            chartInventory.Dock = DockStyle.Fill;
            chartInventory.BackColor = Color.White;

            chartInventoryArea.Name = "chartInventoryArea";
            chartInventoryArea.BackColor = Color.White;
            chartInventoryArea.AxisX.LineColor = Color.FromArgb(221, 171, 161);
            chartInventoryArea.AxisY.LineColor = Color.FromArgb(221, 171, 161);
            chartInventoryArea.AxisY.MajorGrid.LineColor = Color.FromArgb(221, 171, 161);
            chartInventoryArea.AxisX.MajorGrid.Enabled = false;
            chartInventoryArea.AxisX.Interval = 1;
            chartInventoryArea.AxisX.LabelStyle.ForeColor = Color.FromArgb(52, 30, 31);
            chartInventoryArea.AxisY.LabelStyle.ForeColor = Color.FromArgb(52, 30, 31);
            chartInventoryArea.AxisX.LabelStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            chartInventoryArea.AxisY.LabelStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            stockSeries.Name = "stockSeries";
            stockSeries.ChartType = SeriesChartType.Column;
            stockSeries.IsXValueIndexed = true;
            stockSeries.Color = Color.FromArgb(142, 21, 35);
            stockSeries.LegendText = "Stock";
            stockSeries.BorderWidth = 1;
            stockSeries.IsValueShownAsLabel = false;

            pnlInventoryOverview.Name = "pnlInventoryOverview";
            pnlInventoryOverview.Dock = DockStyle.Fill;
            pnlInventoryOverview.Margin = new Padding(0, 0, 12, 0);
            pnlInventoryOverview.BackColor = Color.White;
            pnlInventoryOverview.BorderStyle = BorderStyle.FixedSingle;

            pnlInventoryOverviewSub.Name = "pnlInventoryOverviewSub";
            pnlInventoryOverviewSub.Dock = DockStyle.Top;
            pnlInventoryOverviewSub.Height = 40;
            pnlInventoryOverviewSub.BackColor = Color.FromArgb(142, 21, 35);

            lblInventoryOverview.Name = "lblInventoryOverview";
            lblInventoryOverview.Text = "Stock by Category";
            lblInventoryOverview.AutoSize = true;
            lblInventoryOverview.ForeColor = Color.White;
            lblInventoryOverview.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblInventoryOverview.Location = new Point(12, 8);

            quickActionsLayout.Name = "quickActionsLayout";
            quickActionsLayout.ColumnCount = 2;
            quickActionsLayout.RowCount = 4;
            quickActionsLayout.Margin = new Padding(0);
            quickActionsLayout.Dock = DockStyle.Fill;
            quickActionsLayout.Padding = new Padding(12, 6, 12, 4);
            quickActionsLayout.BackColor = Color.FromArgb(255, 248, 246);

            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Text = "Add Product";
            btnAddProduct.UseVisualStyleBackColor = false;
            btnAddProduct.FlatStyle = FlatStyle.Flat;
            btnAddProduct.FlatAppearance.BorderSize = 1;
            btnAddProduct.FlatAppearance.BorderColor = Color.FromArgb(221, 171, 161);
            btnAddProduct.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 224, 220);
            btnAddProduct.BackColor = Color.White;
            btnAddProduct.ForeColor = Color.FromArgb(142, 21, 35);
            btnAddProduct.Cursor = Cursors.Hand;
            btnAddProduct.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnAddProduct.Dock = DockStyle.Fill;
            btnAddProduct.Margin = new Padding(0, 2, 0, 6);

            btnEditProduct.Name = "btnEditProduct";
            btnEditProduct.Text = "Edit Product";
            btnEditProduct.UseVisualStyleBackColor = false;
            btnEditProduct.FlatStyle = FlatStyle.Flat;
            btnEditProduct.FlatAppearance.BorderSize = 1;
            btnEditProduct.FlatAppearance.BorderColor = Color.FromArgb(221, 171, 161);
            btnEditProduct.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 224, 220);
            btnEditProduct.BackColor = Color.White;
            btnEditProduct.ForeColor = Color.FromArgb(142, 21, 35);
            btnEditProduct.Cursor = Cursors.Hand;
            btnEditProduct.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnEditProduct.Dock = DockStyle.Fill;
            btnEditProduct.Margin = new Padding(0, 2, 0, 6);

            btnSearchInventory.Name = "btnSearchInventory";
            btnSearchInventory.Text = "Search Inventory";
            btnSearchInventory.UseVisualStyleBackColor = false;
            btnSearchInventory.FlatStyle = FlatStyle.Flat;
            btnSearchInventory.FlatAppearance.BorderSize = 1;
            btnSearchInventory.FlatAppearance.BorderColor = Color.FromArgb(221, 171, 161);
            btnSearchInventory.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 224, 220);
            btnSearchInventory.BackColor = Color.White;
            btnSearchInventory.ForeColor = Color.FromArgb(142, 21, 35);
            btnSearchInventory.Cursor = Cursors.Hand;
            btnSearchInventory.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnSearchInventory.Dock = DockStyle.Fill;
            btnSearchInventory.Margin = new Padding(0, 2, 0, 6);

            btnViewReports.Name = "btnViewReports";
            btnViewReports.Text = "View Reports";
            btnViewReports.UseVisualStyleBackColor = false;
            btnViewReports.FlatStyle = FlatStyle.Flat;
            btnViewReports.FlatAppearance.BorderSize = 1;
            btnViewReports.FlatAppearance.BorderColor = Color.FromArgb(221, 171, 161);
            btnViewReports.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 224, 220);
            btnViewReports.BackColor = Color.White;
            btnViewReports.ForeColor = Color.FromArgb(142, 21, 35);
            btnViewReports.Cursor = Cursors.Hand;
            btnViewReports.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnViewReports.Dock = DockStyle.Fill;
            btnViewReports.Margin = new Padding(0, 2, 0, 6);

            pnlQuickActions.Name = "pnlQuickActions";
            pnlQuickActions.Dock = DockStyle.Fill;
            pnlQuickActions.Margin = new Padding(0);
            pnlQuickActions.BackColor = Color.White;
            pnlQuickActions.BorderStyle = BorderStyle.FixedSingle;

            pnlQuickActionsSub.Name = "pnlQuickActionsSub";
            pnlQuickActionsSub.Dock = DockStyle.Top;
            pnlQuickActionsSub.Height = 40;
            pnlQuickActionsSub.BackColor = Color.FromArgb(142, 21, 35);

            lblQuickActions.Name = "lblQuickActions";
            lblQuickActions.Text = "Quick Actions";
            lblQuickActions.AutoSize = true;
            lblQuickActions.ForeColor = Color.White;
            lblQuickActions.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblQuickActions.Location = new Point(12, 8);

            dgvRecentActivity.Name = "dgvRecentActivity";
            dgvRecentActivity.AllowUserToAddRows = false;
            dgvRecentActivity.AllowUserToDeleteRows = false;
            dgvRecentActivity.AllowUserToResizeRows = false;
            dgvRecentActivity.AutoGenerateColumns = false;
            dgvRecentActivity.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecentActivity.BackgroundColor = Color.White;
            dgvRecentActivity.GridColor = Color.FromArgb(221, 171, 161);
            dgvRecentActivity.BorderStyle = BorderStyle.None;
            dgvRecentActivity.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRecentActivity.ColumnHeadersHeight = 36;
            dgvRecentActivity.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRecentActivity.EnableHeadersVisualStyles = false;
            dgvRecentActivity.MultiSelect = false;
            dgvRecentActivity.ReadOnly = true;
            dgvRecentActivity.RowHeadersVisible = false;
            dgvRecentActivity.RowTemplate.Height = 30;
            dgvRecentActivity.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecentActivity.Dock = DockStyle.Fill;
            dgvRecentActivity.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(250, 224, 220);
            dgvRecentActivity.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(52, 30, 31);
            dgvRecentActivity.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 224, 220);
            dgvRecentActivity.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(52, 30, 31);
            dgvRecentActivity.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvRecentActivity.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvRecentActivity.DefaultCellStyle.ForeColor = Color.FromArgb(52, 30, 31);
            dgvRecentActivity.DefaultCellStyle.BackColor = Color.White;
            dgvRecentActivity.DefaultCellStyle.SelectionBackColor = Color.FromArgb(142, 21, 35);
            dgvRecentActivity.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvRecentActivity.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 248, 246);
            dgvRecentActivity.DefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular);

            colDate.Name = "colDate";
            colDate.HeaderText = "Date and time";
            colDate.FillWeight = 135F;
            colDate.MinimumWidth = 54;
            colDate.ReadOnly = true;

            colAction.Name = "colAction";
            colAction.HeaderText = "Movement";
            colAction.FillWeight = 103F;
            colAction.MinimumWidth = 54;
            colAction.ReadOnly = true;

            colDetails.Name = "colDetails";
            colDetails.HeaderText = "Details";
            colDetails.FillWeight = 280F;
            colDetails.MinimumWidth = 54;
            colDetails.ReadOnly = true;

            colCreator.Name = "colCreator";
            colCreator.HeaderText = "Performed by";
            colCreator.FillWeight = 145F;
            colCreator.MinimumWidth = 54;
            colCreator.ReadOnly = true;

            activityActions.Name = "activityActions";
            activityActions.Dock = DockStyle.Right;
            activityActions.Margin = new Padding(0);
            activityActions.FlowDirection = FlowDirection.RightToLeft;
            activityActions.WrapContents = false;
            activityActions.Padding = new Padding(0, 2, 9, 0);
            activityActions.Width = 112;

            btnViewAll.Name = "btnViewAll";
            btnViewAll.Text = "View All";
            btnViewAll.UseVisualStyleBackColor = false;
            btnViewAll.FlatStyle = FlatStyle.Flat;
            btnViewAll.FlatAppearance.BorderSize = 1;
            btnViewAll.FlatAppearance.BorderColor = Color.FromArgb(221, 171, 161);
            btnViewAll.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 224, 220);
            btnViewAll.BackColor = Color.White;
            btnViewAll.ForeColor = Color.FromArgb(142, 21, 35);
            btnViewAll.Cursor = Cursors.Hand;
            btnViewAll.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnViewAll.Size = new Size(95, 31);
            btnViewAll.Margin = new Padding(8, 2, 0, 2);

            pnlRecentActivity.Name = "pnlRecentActivity";
            pnlRecentActivity.Dock = DockStyle.Fill;
            pnlRecentActivity.Margin = new Padding(0);
            pnlRecentActivity.BackColor = Color.White;
            pnlRecentActivity.BorderStyle = BorderStyle.FixedSingle;

            pnlActivityHeader.Name = "pnlActivityHeader";
            pnlActivityHeader.Dock = DockStyle.Top;
            pnlActivityHeader.Height = 40;
            pnlActivityHeader.BackColor = Color.FromArgb(142, 21, 35);

            lblRecentActivity.Name = "lblRecentActivity";
            lblRecentActivity.Text = "Recent Activity";
            lblRecentActivity.AutoSize = true;
            lblRecentActivity.ForeColor = Color.White;
            lblRecentActivity.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblRecentActivity.Location = new Point(12, 8);

            pageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            picDashboardOverview.Name = "picDashboardOverview";
            picDashboardOverview.Image = Properties.Resources.image_removebg_preview__1_;
            picDashboardOverview.SizeMode = PictureBoxSizeMode.Zoom;
            picDashboardOverview.Dock = DockStyle.Right;
            picDashboardOverview.TabStop = false;
            picDashboardOverview.Width = 100;
            picDashboardOverview.Padding = new Padding(0, 3, 12, 6);

            picProductCount.Name = "picProductCount";
            picProductCount.Image = Properties.Resources.O3L53QbMUaqEe6s3iy5BuqEy1L46DytZKtucqEbKXfwEVZX0QPqaW0y7wrpiMMGUbflrOYDEV8KS_QtWRByOY_Wpyhii4WTbPhg_z1a79WqUIaUlbvPCKZDjRwqiE236hvtrNhPEZ0ifvhkQZd9W5sVcMhRLwGJhW0qbEbIJoonJrIS_b5WC0ZFF0cTclPw6;
            picProductCount.SizeMode = PictureBoxSizeMode.Zoom;
            picProductCount.Dock = DockStyle.Right;
            picProductCount.TabStop = false;
            picProductCount.Width = 51;
            picProductCount.Padding = new Padding(0, 19, 11, 14);

            picStockTotal.Name = "picStockTotal";
            picStockTotal.Image = Properties.Resources.U4PBa6Apck09PUjDqghEfT4aBc2RHXycuscwvxPnjRa2eggbsXFL1ql8zc43coOOXRO__dx8SwOgexxviwPcqXx63qx9Du5UlIf6uHE9SSqFD81JWuAbkflBipRn8As2lraCYImn5__WF_W7e5teI_9iQKcQ9f48IdQ6rUL5mjz7pvzJh9lvlNYjs3oYx5pj;
            picStockTotal.SizeMode = PictureBoxSizeMode.Zoom;
            picStockTotal.Dock = DockStyle.Right;
            picStockTotal.TabStop = false;
            picStockTotal.Width = 51;
            picStockTotal.Padding = new Padding(0, 19, 11, 14);

            picLowStock.Name = "picLowStock";
            picLowStock.Image = Properties.Resources._08zsf0_j21mhTSL6wjmBEZyqmaOh0JYcRIrbfiAM854kwCeEZIMyyLApI_Kav4QIiwOR4yyrSKfpUVKB6dc2_xaeRG1zijN_4fCFf6z07Dann4MU3sXAJNHzwes9Xab_P5XhxzTgFZLpeQEIfmNlIUbEcGgIt4b_1ec2Gv1oe85vIEkI09NCOifcFQ5oBUwU;
            picLowStock.SizeMode = PictureBoxSizeMode.Zoom;
            picLowStock.Dock = DockStyle.Right;
            picLowStock.TabStop = false;
            picLowStock.Width = 51;
            picLowStock.Padding = new Padding(0, 19, 11, 14);

            picStockMovements.Name = "picStockMovements";
            picStockMovements.Image = Properties.Resources.image_removebg_preview__2_;
            picStockMovements.SizeMode = PictureBoxSizeMode.Zoom;
            picStockMovements.Dock = DockStyle.Right;
            picStockMovements.TabStop = false;
            picStockMovements.Width = 51;
            picStockMovements.Padding = new Padding(0, 19, 11, 14);

            picAddProduct.Name = "picAddProduct";
            picAddProduct.Image = Properties.Resources.image_removebg_preview__3_;
            picAddProduct.SizeMode = PictureBoxSizeMode.Zoom;
            picAddProduct.Dock = DockStyle.Fill;
            picAddProduct.TabStop = false;
            picAddProduct.Margin = new Padding(4, 6, 7, 10);

            picEditProduct.Name = "picEditProduct";
            picEditProduct.Image = Properties.Resources.image_removebg_preview__5_;
            picEditProduct.SizeMode = PictureBoxSizeMode.Zoom;
            picEditProduct.Dock = DockStyle.Fill;
            picEditProduct.TabStop = false;
            picEditProduct.Margin = new Padding(4, 6, 7, 10);

            picSearchInventory.Name = "picSearchInventory";
            picSearchInventory.Image = Properties.Resources.image_removebg_preview__4_;
            picSearchInventory.SizeMode = PictureBoxSizeMode.Zoom;
            picSearchInventory.Dock = DockStyle.Fill;
            picSearchInventory.TabStop = false;
            picSearchInventory.Margin = new Padding(4, 6, 7, 10);

            picViewReports.Name = "picViewReports";
            picViewReports.Image = Properties.Resources.image_removebg_preview__6_;
            picViewReports.SizeMode = PictureBoxSizeMode.Zoom;
            picViewReports.Dock = DockStyle.Fill;
            picViewReports.TabStop = false;
            picViewReports.Margin = new Padding(4, 6, 7, 10);
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 89F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 101F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 219F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlPageHeader.Controls.Add(lblTitle);
            pnlPageHeader.Controls.Add(lblSubTitle);
            pnlPageHeader.Controls.Add(picDashboardOverview);
            pageLayout.Controls.Add(pnlPageHeader, 0, 0);
            Controls.Add(pageLayout);
            metricsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            metricsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            metricsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            metricsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            metricsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlMetric1.Controls.Add(lblTotalProducts);
            pnlMetric1.Controls.Add(lblNumProduct);
            pnlMetric1.Controls.Add(picProductCount);
            metricsLayout.Controls.Add(pnlMetric1, 0, 0);
            pnlMetric2.Controls.Add(lblTotalStock);
            pnlMetric2.Controls.Add(lblNumStocks);
            pnlMetric2.Controls.Add(picStockTotal);
            metricsLayout.Controls.Add(pnlMetric2, 1, 0);
            pnlMetric3.Controls.Add(lblLowStock);
            pnlMetric3.Controls.Add(lblNumLowStock);
            pnlMetric3.Controls.Add(picLowStock);
            metricsLayout.Controls.Add(pnlMetric3, 2, 0);
            pnlMetric4.Controls.Add(lblTotalMovement);
            pnlMetric4.Controls.Add(lblNumMovement);
            pnlMetric4.Controls.Add(picStockMovements);
            metricsLayout.Controls.Add(pnlMetric4, 3, 0);
            pageLayout.Controls.Add(metricsLayout, 0, 1);
            overviewLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 67F));
            overviewLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            overviewLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            chartInventory.ChartAreas.Add(chartInventoryArea);
            chartInventory.Series.Add(stockSeries);
            pnlInventoryOverviewSub.Controls.Add(lblInventoryOverview);
            pnlInventoryOverview.Controls.Add(chartInventory);
            pnlInventoryOverview.Controls.Add(pnlInventoryOverviewSub);
            overviewLayout.Controls.Add(pnlInventoryOverview, 0, 0);
            quickActionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 29F));
            quickActionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            quickActionsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            quickActionsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            quickActionsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            quickActionsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            btnAddProduct.Click += btnAddProduct_Click;
            quickActionsLayout.Controls.Add(picAddProduct, 0, 0);
            quickActionsLayout.Controls.Add(btnAddProduct, 1, 0);
            btnEditProduct.Click += btnEditProduct_Click;
            quickActionsLayout.Controls.Add(picEditProduct, 0, 1);
            quickActionsLayout.Controls.Add(btnEditProduct, 1, 1);
            btnSearchInventory.Click += btnSearchInventory_Click;
            quickActionsLayout.Controls.Add(picSearchInventory, 0, 2);
            quickActionsLayout.Controls.Add(btnSearchInventory, 1, 2);
            btnViewReports.Click += btnViewReports_Click;
            quickActionsLayout.Controls.Add(picViewReports, 0, 3);
            quickActionsLayout.Controls.Add(btnViewReports, 1, 3);
            pnlQuickActionsSub.Controls.Add(lblQuickActions);
            pnlQuickActions.Controls.Add(quickActionsLayout);
            pnlQuickActions.Controls.Add(pnlQuickActionsSub);
            overviewLayout.Controls.Add(pnlQuickActions, 1, 0);
            pageLayout.Controls.Add(overviewLayout, 0, 2);
            dgvRecentActivity.Columns.AddRange(new DataGridViewColumn[] { colDate, colAction, colDetails, colCreator });
            btnViewAll.Click += btnViewAll_Click;
            activityActions.Controls.Add(btnViewAll);
            pnlActivityHeader.Controls.Add(lblRecentActivity);
            pnlActivityHeader.Controls.Add(activityActions);
            pnlRecentActivity.Controls.Add(dgvRecentActivity);
            pnlRecentActivity.Controls.Add(pnlActivityHeader);
            pageLayout.Controls.Add(pnlRecentActivity, 0, 3);

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 246);
            Dock = DockStyle.Fill;
            Padding = new Padding(12, 14, 12, 12);
            MinimumSize = new Size(820, 635);
            Size = new Size(1004, 636);
            Name = "ManagerDashboard";
            ((System.ComponentModel.ISupportInitialize) chartInventory).EndInit();
            ((System.ComponentModel.ISupportInitialize) dgvRecentActivity).EndInit();
            pnlActivityHeader.ResumeLayout(false);
            pnlRecentActivity.ResumeLayout(false);
            activityActions.ResumeLayout(false);
            pnlQuickActionsSub.ResumeLayout(false);
            pnlQuickActions.ResumeLayout(false);
            quickActionsLayout.ResumeLayout(false);
            pnlInventoryOverviewSub.ResumeLayout(false);
            pnlInventoryOverview.ResumeLayout(false);
            overviewLayout.ResumeLayout(false);
            pnlMetric4.ResumeLayout(false);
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
