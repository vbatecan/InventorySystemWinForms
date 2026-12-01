using System.Windows.Forms.DataVisualization.Charting;

namespace InventorySystem.Forms.Manager {
    partial class InventoryReports {
        private TableLayoutPanel pageLayout;
        private Panel pnlPageHeader;
        private Label lblPageTitle;
        private Label lblPageDescription;
        private Panel pnlReportFilters;
        private TableLayoutPanel filterLayout;
        private Label lblReportType;
        private ComboBox cmbReportType;
        private Label lblCategory;
        private ComboBox cmbCategory;
        private Label lblDateFrom;
        private DateTimePicker dtpDateFrom;
        private Label lblDateTo;
        private DateTimePicker dtpDateTo;
        private FlowLayoutPanel reportActions;
        private Button btnGenerateReport;
        private Button btnExportPDF;
        private Button btnExportExcel;
        private TableLayoutPanel metricsLayout;
        private Panel pnlMetric1;
        private Label lblTotalProductsTitle;
        private Label lblTotalProductsCount;
        private Panel pnlMetric2;
        private Label lblStockInTitle;
        private Label lblStockInCount;
        private Panel pnlMetric3;
        private Label lblStockOutTitle;
        private Label lblStockOutCount;
        private Panel pnlMetric4;
        private Label lblLowStockTitle;
        private Label lblLowStockCount;
        private DataGridView dgvReportDetails;
        private DataGridViewTextBoxColumn colSKU;
        private DataGridViewTextBoxColumn colProductName;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colOpeningStock;
        private DataGridViewTextBoxColumn colStockIn;
        private DataGridViewTextBoxColumn colStockOut;
        private DataGridViewTextBoxColumn colCurrentStock;
        private DataGridViewTextBoxColumn colStockStatus;
        private Panel pnlReportDetails;
        private Panel pnlReportDetailsHeader;
        private Label lblReportDetailsTitle;
        private Chart chartStockDistribution;
        private ChartArea chartStockDistributionArea;
        private Legend chartStockDistributionLegend;
        private Series distributionSeries;
        private Panel pnlStockDistribution;
        private Panel pnlDistributionHeader;
        private Label lblDistributionTitle;

        private void InitializeComponent()
        {
            pageLayout = new TableLayoutPanel();
            pnlPageHeader = new Panel();
            lblPageTitle = new Label();
            lblPageDescription = new Label();
            pnlReportFilters = new Panel();
            filterLayout = new TableLayoutPanel();
            lblReportType = new Label();
            cmbReportType = new ComboBox();
            lblCategory = new Label();
            cmbCategory = new ComboBox();
            lblDateFrom = new Label();
            dtpDateFrom = new DateTimePicker();
            lblDateTo = new Label();
            dtpDateTo = new DateTimePicker();
            reportActions = new FlowLayoutPanel();
            btnGenerateReport = new Button();
            btnExportPDF = new Button();
            btnExportExcel = new Button();
            metricsLayout = new TableLayoutPanel();
            pnlMetric1 = new Panel();
            lblTotalProductsTitle = new Label();
            lblTotalProductsCount = new Label();
            pnlMetric2 = new Panel();
            lblStockInTitle = new Label();
            lblStockInCount = new Label();
            pnlMetric3 = new Panel();
            lblStockOutTitle = new Label();
            lblStockOutCount = new Label();
            pnlMetric4 = new Panel();
            lblLowStockTitle = new Label();
            lblLowStockCount = new Label();
            dgvReportDetails = new DataGridView();
            colSKU = new DataGridViewTextBoxColumn();
            colProductName = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colOpeningStock = new DataGridViewTextBoxColumn();
            colStockIn = new DataGridViewTextBoxColumn();
            colStockOut = new DataGridViewTextBoxColumn();
            colCurrentStock = new DataGridViewTextBoxColumn();
            colStockStatus = new DataGridViewTextBoxColumn();
            pnlReportDetails = new Panel();
            pnlReportDetailsHeader = new Panel();
            lblReportDetailsTitle = new Label();
            chartStockDistribution = new Chart();
            chartStockDistributionArea = new ChartArea();
            chartStockDistributionLegend = new Legend();
            distributionSeries = new Series();
            pnlStockDistribution = new Panel();
            pnlDistributionHeader = new Panel();
            lblDistributionTitle = new Label();

            SuspendLayout();
            pageLayout.SuspendLayout();
            pnlPageHeader.SuspendLayout();
            pnlReportFilters.SuspendLayout();
            filterLayout.SuspendLayout();
            reportActions.SuspendLayout();
            metricsLayout.SuspendLayout();
            pnlMetric1.SuspendLayout();
            pnlMetric2.SuspendLayout();
            pnlMetric3.SuspendLayout();
            pnlMetric4.SuspendLayout();
            pnlReportDetails.SuspendLayout();
            pnlReportDetailsHeader.SuspendLayout();
            pnlStockDistribution.SuspendLayout();
            pnlDistributionHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize) dgvReportDetails).BeginInit();
            ((System.ComponentModel.ISupportInitialize) chartStockDistribution).BeginInit();

            pageLayout.Name = "pageLayout";
            pageLayout.ColumnCount = 1;
            pageLayout.RowCount = 5;
            pageLayout.Margin = new Padding(0);
            pageLayout.Dock = DockStyle.Fill;

            pnlPageHeader.Name = "pnlPageHeader";
            pnlPageHeader.Dock = DockStyle.Fill;
            pnlPageHeader.Margin = new Padding(0, 0, 0, 14);
            pnlPageHeader.BackColor = Color.FromArgb(255, 248, 246);

            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Text = "Inventory Reports";
            lblPageTitle.AutoSize = true;
            lblPageTitle.ForeColor = Color.FromArgb(111, 20, 33);
            lblPageTitle.Location = new Point(10, 10);
            lblPageTitle.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);

            lblPageDescription.Name = "lblPageDescription";
            lblPageDescription.Text = "Generate reports by category and date range, then export the results.";
            lblPageDescription.AutoSize = true;
            lblPageDescription.ForeColor = Color.FromArgb(86, 48, 44);
            lblPageDescription.Location = new Point(11, 48);
            lblPageDescription.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            pnlReportFilters.Name = "pnlReportFilters";
            pnlReportFilters.Dock = DockStyle.Fill;
            pnlReportFilters.Margin = new Padding(0, 0, 0, 14);
            pnlReportFilters.Padding = new Padding(12, 7, 12, 7);
            pnlReportFilters.BorderStyle = BorderStyle.FixedSingle;
            pnlReportFilters.BackColor = Color.FromArgb(243, 182, 182);

            filterLayout.Name = "filterLayout";
            filterLayout.ColumnCount = 4;
            filterLayout.RowCount = 3;
            filterLayout.Margin = new Padding(0);
            filterLayout.Dock = DockStyle.Fill;

            lblReportType.Name = "lblReportType";
            lblReportType.Text = "Report type";
            lblReportType.AutoSize = true;
            lblReportType.ForeColor = Color.FromArgb(52, 30, 31);
            lblReportType.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblReportType.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            lblReportType.Margin = new Padding(3, 0, 0, 1);

            cmbReportType.Name = "cmbReportType";
            cmbReportType.ForeColor = Color.FromArgb(52, 30, 31);
            cmbReportType.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            cmbReportType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReportType.FlatStyle = FlatStyle.Standard;
            cmbReportType.Margin = new Padding(4, 3, 10, 2);
            cmbReportType.Dock = DockStyle.Fill;

            lblCategory.Name = "lblCategory";
            lblCategory.Text = "Category";
            lblCategory.AutoSize = true;
            lblCategory.ForeColor = Color.FromArgb(52, 30, 31);
            lblCategory.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCategory.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            lblCategory.Margin = new Padding(3, 0, 0, 1);

            cmbCategory.Name = "cmbCategory";
            cmbCategory.ForeColor = Color.FromArgb(52, 30, 31);
            cmbCategory.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FlatStyle = FlatStyle.Standard;
            cmbCategory.Margin = new Padding(4, 3, 10, 2);
            cmbCategory.Dock = DockStyle.Fill;

            lblDateFrom.Name = "lblDateFrom";
            lblDateFrom.Text = "From";
            lblDateFrom.AutoSize = true;
            lblDateFrom.ForeColor = Color.FromArgb(52, 30, 31);
            lblDateFrom.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDateFrom.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            lblDateFrom.Margin = new Padding(3, 0, 0, 1);

            dtpDateFrom.Name = "dtpDateFrom";
            dtpDateFrom.ForeColor = Color.FromArgb(52, 30, 31);
            dtpDateFrom.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            dtpDateFrom.Margin = new Padding(4, 3, 10, 2);
            dtpDateFrom.Dock = DockStyle.Fill;
            dtpDateFrom.Format = DateTimePickerFormat.Short;

            lblDateTo.Name = "lblDateTo";
            lblDateTo.Text = "To";
            lblDateTo.AutoSize = true;
            lblDateTo.ForeColor = Color.FromArgb(52, 30, 31);
            lblDateTo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDateTo.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            lblDateTo.Margin = new Padding(3, 0, 0, 1);

            dtpDateTo.Name = "dtpDateTo";
            dtpDateTo.ForeColor = Color.FromArgb(52, 30, 31);
            dtpDateTo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            dtpDateTo.Margin = new Padding(4, 3, 10, 2);
            dtpDateTo.Dock = DockStyle.Fill;
            dtpDateTo.Format = DateTimePickerFormat.Short;

            reportActions.Name = "reportActions";
            reportActions.Dock = DockStyle.Fill;
            reportActions.Margin = new Padding(0);
            reportActions.FlowDirection = FlowDirection.RightToLeft;
            reportActions.WrapContents = false;
            reportActions.Padding = new Padding(0, 1, 0, 0);

            btnGenerateReport.Name = "btnGenerateReport";
            btnGenerateReport.Text = "Generate Report";
            btnGenerateReport.UseVisualStyleBackColor = false;
            btnGenerateReport.FlatStyle = FlatStyle.Flat;
            btnGenerateReport.FlatAppearance.BorderSize = 0;
            btnGenerateReport.FlatAppearance.BorderColor = Color.FromArgb(142, 21, 35);
            btnGenerateReport.FlatAppearance.MouseOverBackColor = Color.FromArgb(166, 55, 37);
            btnGenerateReport.BackColor = Color.FromArgb(142, 21, 35);
            btnGenerateReport.ForeColor = Color.White;
            btnGenerateReport.Cursor = Cursors.Hand;
            btnGenerateReport.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnGenerateReport.Size = new Size(128, 31);
            btnGenerateReport.Margin = new Padding(8, 2, 0, 2);

            btnExportPDF.Name = "btnExportPDF";
            btnExportPDF.Text = "Export PDF";
            btnExportPDF.UseVisualStyleBackColor = false;
            btnExportPDF.FlatStyle = FlatStyle.Flat;
            btnExportPDF.FlatAppearance.BorderSize = 1;
            btnExportPDF.FlatAppearance.BorderColor = Color.FromArgb(221, 171, 161);
            btnExportPDF.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 224, 220);
            btnExportPDF.BackColor = Color.White;
            btnExportPDF.ForeColor = Color.FromArgb(142, 21, 35);
            btnExportPDF.Cursor = Cursors.Hand;
            btnExportPDF.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnExportPDF.Size = new Size(107, 31);
            btnExportPDF.Margin = new Padding(8, 2, 0, 2);
            btnExportPDF.Enabled = false;

            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Text = "Export Excel";
            btnExportExcel.UseVisualStyleBackColor = false;
            btnExportExcel.FlatStyle = FlatStyle.Flat;
            btnExportExcel.FlatAppearance.BorderSize = 1;
            btnExportExcel.FlatAppearance.BorderColor = Color.FromArgb(221, 171, 161);
            btnExportExcel.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 224, 220);
            btnExportExcel.BackColor = Color.White;
            btnExportExcel.ForeColor = Color.FromArgb(142, 21, 35);
            btnExportExcel.Cursor = Cursors.Hand;
            btnExportExcel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnExportExcel.Size = new Size(113, 31);
            btnExportExcel.Margin = new Padding(8, 2, 0, 2);
            btnExportExcel.Enabled = false;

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

            lblTotalProductsTitle.Name = "lblTotalProductsTitle";
            lblTotalProductsTitle.Text = "Total Products";
            lblTotalProductsTitle.AutoSize = true;
            lblTotalProductsTitle.ForeColor = Color.FromArgb(111, 20, 33);
            lblTotalProductsTitle.Location = new Point(14, 10);
            lblTotalProductsTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            lblTotalProductsCount.Name = "lblTotalProductsCount";
            lblTotalProductsCount.Text = "0";
            lblTotalProductsCount.AutoSize = true;
            lblTotalProductsCount.ForeColor = Color.FromArgb(111, 20, 33);
            lblTotalProductsCount.Location = new Point(13, 32);
            lblTotalProductsCount.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);

            pnlMetric2.Name = "pnlMetric2";
            pnlMetric2.Dock = DockStyle.Fill;
            pnlMetric2.Margin = new Padding(0, 0, 12, 0);
            pnlMetric2.BackColor = Color.FromArgb(243, 182, 182);
            pnlMetric2.BorderStyle = BorderStyle.FixedSingle;

            lblStockInTitle.Name = "lblStockInTitle";
            lblStockInTitle.Text = "Stock In";
            lblStockInTitle.AutoSize = true;
            lblStockInTitle.ForeColor = Color.FromArgb(111, 20, 33);
            lblStockInTitle.Location = new Point(14, 10);
            lblStockInTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            lblStockInCount.Name = "lblStockInCount";
            lblStockInCount.Text = "0";
            lblStockInCount.AutoSize = true;
            lblStockInCount.ForeColor = Color.FromArgb(111, 20, 33);
            lblStockInCount.Location = new Point(13, 32);
            lblStockInCount.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);

            pnlMetric3.Name = "pnlMetric3";
            pnlMetric3.Dock = DockStyle.Fill;
            pnlMetric3.Margin = new Padding(0, 0, 12, 0);
            pnlMetric3.BackColor = Color.FromArgb(243, 182, 182);
            pnlMetric3.BorderStyle = BorderStyle.FixedSingle;

            lblStockOutTitle.Name = "lblStockOutTitle";
            lblStockOutTitle.Text = "Stock Out";
            lblStockOutTitle.AutoSize = true;
            lblStockOutTitle.ForeColor = Color.FromArgb(111, 20, 33);
            lblStockOutTitle.Location = new Point(14, 10);
            lblStockOutTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            lblStockOutCount.Name = "lblStockOutCount";
            lblStockOutCount.Text = "0";
            lblStockOutCount.AutoSize = true;
            lblStockOutCount.ForeColor = Color.FromArgb(111, 20, 33);
            lblStockOutCount.Location = new Point(13, 32);
            lblStockOutCount.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);

            pnlMetric4.Name = "pnlMetric4";
            pnlMetric4.Dock = DockStyle.Fill;
            pnlMetric4.Margin = new Padding(0, 0, 0, 0);
            pnlMetric4.BackColor = Color.FromArgb(243, 182, 182);
            pnlMetric4.BorderStyle = BorderStyle.FixedSingle;

            lblLowStockTitle.Name = "lblLowStockTitle";
            lblLowStockTitle.Text = "Below 20 Units";
            lblLowStockTitle.AutoSize = true;
            lblLowStockTitle.ForeColor = Color.FromArgb(111, 20, 33);
            lblLowStockTitle.Location = new Point(14, 10);
            lblLowStockTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            lblLowStockCount.Name = "lblLowStockCount";
            lblLowStockCount.Text = "0";
            lblLowStockCount.AutoSize = true;
            lblLowStockCount.ForeColor = Color.FromArgb(111, 20, 33);
            lblLowStockCount.Location = new Point(13, 32);
            lblLowStockCount.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);

            dgvReportDetails.Name = "dgvReportDetails";
            dgvReportDetails.AllowUserToAddRows = false;
            dgvReportDetails.AllowUserToDeleteRows = false;
            dgvReportDetails.AllowUserToResizeRows = false;
            dgvReportDetails.AutoGenerateColumns = false;
            dgvReportDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReportDetails.BackgroundColor = Color.White;
            dgvReportDetails.GridColor = Color.FromArgb(221, 171, 161);
            dgvReportDetails.BorderStyle = BorderStyle.None;
            dgvReportDetails.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvReportDetails.ColumnHeadersHeight = 36;
            dgvReportDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvReportDetails.EnableHeadersVisualStyles = false;
            dgvReportDetails.MultiSelect = false;
            dgvReportDetails.ReadOnly = true;
            dgvReportDetails.RowHeadersVisible = false;
            dgvReportDetails.RowTemplate.Height = 30;
            dgvReportDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReportDetails.Dock = DockStyle.Fill;
            dgvReportDetails.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(250, 224, 220);
            dgvReportDetails.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(52, 30, 31);
            dgvReportDetails.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 224, 220);
            dgvReportDetails.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(52, 30, 31);
            dgvReportDetails.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvReportDetails.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvReportDetails.DefaultCellStyle.ForeColor = Color.FromArgb(52, 30, 31);
            dgvReportDetails.DefaultCellStyle.BackColor = Color.White;
            dgvReportDetails.DefaultCellStyle.SelectionBackColor = Color.FromArgb(142, 21, 35);
            dgvReportDetails.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvReportDetails.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 248, 246);
            dgvReportDetails.DefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular);

            colSKU.Name = "colSKU";
            colSKU.HeaderText = "SKU";
            colSKU.FillWeight = 88F;
            colSKU.MinimumWidth = 54;
            colSKU.ReadOnly = true;

            colProductName.Name = "colProductName";
            colProductName.HeaderText = "Product Name";
            colProductName.FillWeight = 140F;
            colProductName.MinimumWidth = 54;
            colProductName.ReadOnly = true;

            colCategory.Name = "colCategory";
            colCategory.HeaderText = "Category";
            colCategory.FillWeight = 112F;
            colCategory.MinimumWidth = 54;
            colCategory.ReadOnly = true;

            colOpeningStock.Name = "colOpeningStock";
            colOpeningStock.HeaderText = "Opening Stock";
            colOpeningStock.FillWeight = 102F;
            colOpeningStock.MinimumWidth = 54;
            colOpeningStock.ReadOnly = true;
            colOpeningStock.DefaultCellStyle.Format = "0.###";
            colOpeningStock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            colStockIn.Name = "colStockIn";
            colStockIn.HeaderText = "Stock In";
            colStockIn.FillWeight = 89F;
            colStockIn.MinimumWidth = 54;
            colStockIn.ReadOnly = true;
            colStockIn.DefaultCellStyle.Format = "0.###";
            colStockIn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            colStockOut.Name = "colStockOut";
            colStockOut.HeaderText = "Stock Out";
            colStockOut.FillWeight = 89F;
            colStockOut.MinimumWidth = 54;
            colStockOut.ReadOnly = true;
            colStockOut.DefaultCellStyle.Format = "0.###";
            colStockOut.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            colCurrentStock.Name = "colCurrentStock";
            colCurrentStock.HeaderText = "Closing Stock";
            colCurrentStock.FillWeight = 102F;
            colCurrentStock.MinimumWidth = 54;
            colCurrentStock.ReadOnly = true;
            colCurrentStock.DefaultCellStyle.Format = "0.###";
            colCurrentStock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            colStockStatus.Name = "colStockStatus";
            colStockStatus.HeaderText = "Status";
            colStockStatus.FillWeight = 98F;
            colStockStatus.MinimumWidth = 54;
            colStockStatus.ReadOnly = true;

            pnlReportDetails.Name = "pnlReportDetails";
            pnlReportDetails.Dock = DockStyle.Fill;
            pnlReportDetails.Margin = new Padding(0);
            pnlReportDetails.BackColor = Color.White;
            pnlReportDetails.BorderStyle = BorderStyle.FixedSingle;

            pnlReportDetailsHeader.Name = "pnlReportDetailsHeader";
            pnlReportDetailsHeader.Dock = DockStyle.Top;
            pnlReportDetailsHeader.Height = 40;
            pnlReportDetailsHeader.BackColor = Color.FromArgb(142, 21, 35);

            lblReportDetailsTitle.Name = "lblReportDetailsTitle";
            lblReportDetailsTitle.Text = "Report Details";
            lblReportDetailsTitle.AutoSize = true;
            lblReportDetailsTitle.ForeColor = Color.White;
            lblReportDetailsTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblReportDetailsTitle.Location = new Point(12, 8);

            chartStockDistribution.Name = "chartStockDistribution";
            chartStockDistribution.Dock = DockStyle.Fill;
            chartStockDistribution.BackColor = Color.White;
            chartStockDistribution.Palette = ChartColorPalette.None;
            chartStockDistribution.PaletteCustomColors = new Color[] { Color.FromArgb(142, 21, 35), Color.FromArgb(206, 79, 47), Color.FromArgb(226, 155, 106) };

            chartStockDistributionArea.Name = "chartStockDistributionArea";
            chartStockDistributionArea.BackColor = Color.White;
            chartStockDistributionArea.AxisX.LineColor = Color.FromArgb(221, 171, 161);
            chartStockDistributionArea.AxisY.LineColor = Color.FromArgb(221, 171, 161);
            chartStockDistributionArea.AxisY.MajorGrid.LineColor = Color.FromArgb(221, 171, 161);
            chartStockDistributionArea.AxisX.MajorGrid.Enabled = false;
            chartStockDistributionArea.AxisX.LabelStyle.ForeColor = Color.FromArgb(52, 30, 31);
            chartStockDistributionArea.AxisY.LabelStyle.ForeColor = Color.FromArgb(52, 30, 31);
            chartStockDistributionArea.AxisX.LabelStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            chartStockDistributionArea.AxisY.LabelStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            chartStockDistributionLegend.Name = "chartStockDistributionLegend";
            chartStockDistributionLegend.Docking = Docking.Bottom;
            chartStockDistributionLegend.ForeColor = Color.FromArgb(52, 30, 31);
            chartStockDistributionLegend.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            distributionSeries.Name = "distributionSeries";
            distributionSeries.ChartType = SeriesChartType.Doughnut;
            distributionSeries.CustomProperties = "PieLabelStyle=Disabled";
            distributionSeries.Color = Color.Empty;
            distributionSeries.LegendText = "Stock Status";
            distributionSeries.BorderWidth = 1;
            distributionSeries.IsValueShownAsLabel = false;

            pnlStockDistribution.Name = "pnlStockDistribution";
            pnlStockDistribution.Dock = DockStyle.Fill;
            pnlStockDistribution.Margin = new Padding(0, 14, 0, 0);
            pnlStockDistribution.BackColor = Color.White;
            pnlStockDistribution.BorderStyle = BorderStyle.FixedSingle;

            pnlDistributionHeader.Name = "pnlDistributionHeader";
            pnlDistributionHeader.Dock = DockStyle.Top;
            pnlDistributionHeader.Height = 40;
            pnlDistributionHeader.BackColor = Color.FromArgb(142, 21, 35);

            lblDistributionTitle.Name = "lblDistributionTitle";
            lblDistributionTitle.Text = "Products by Stock Status";
            lblDistributionTitle.AutoSize = true;
            lblDistributionTitle.ForeColor = Color.White;
            lblDistributionTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDistributionTitle.Location = new Point(12, 8);

            pageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 89F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 118F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 101F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 248F));
            pnlPageHeader.Controls.Add(lblPageTitle);
            pnlPageHeader.Controls.Add(lblPageDescription);
            pageLayout.Controls.Add(pnlPageHeader, 0, 0);
            Controls.Add(pageLayout);
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 31F));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27F));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21F));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21F));
            filterLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 19F));
            filterLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 31F));
            filterLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            pnlReportFilters.Controls.Add(filterLayout);
            filterLayout.Controls.Add(lblReportType, 0, 0);
            filterLayout.Controls.Add(cmbReportType, 0, 1);
            filterLayout.Controls.Add(lblCategory, 1, 0);
            filterLayout.Controls.Add(cmbCategory, 1, 1);
            filterLayout.Controls.Add(lblDateFrom, 2, 0);
            filterLayout.Controls.Add(dtpDateFrom, 2, 1);
            filterLayout.Controls.Add(lblDateTo, 3, 0);
            filterLayout.Controls.Add(dtpDateTo, 3, 1);
            cmbReportType.Items.AddRange(new object[] { "Inventory Summary", "Stock Movement", "Low Stock Report", "Out of Stock Report" });
            cmbReportType.SelectedIndex = 0;
            btnGenerateReport.Click += btnGenerateReport_Click;
            reportActions.Controls.Add(btnGenerateReport);
            btnExportPDF.Click += btnExportPdf_Click;
            reportActions.Controls.Add(btnExportPDF);
            btnExportExcel.Click += btnExportExcel_Click;
            reportActions.Controls.Add(btnExportExcel);
            filterLayout.Controls.Add(reportActions, 0, 2);
            filterLayout.SetColumnSpan(reportActions, 4);
            pageLayout.Controls.Add(pnlReportFilters, 0, 1);
            metricsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            metricsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            metricsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            metricsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            metricsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlMetric1.Controls.Add(lblTotalProductsTitle);
            pnlMetric1.Controls.Add(lblTotalProductsCount);
            metricsLayout.Controls.Add(pnlMetric1, 0, 0);
            pnlMetric2.Controls.Add(lblStockInTitle);
            pnlMetric2.Controls.Add(lblStockInCount);
            metricsLayout.Controls.Add(pnlMetric2, 1, 0);
            pnlMetric3.Controls.Add(lblStockOutTitle);
            pnlMetric3.Controls.Add(lblStockOutCount);
            metricsLayout.Controls.Add(pnlMetric3, 2, 0);
            pnlMetric4.Controls.Add(lblLowStockTitle);
            pnlMetric4.Controls.Add(lblLowStockCount);
            metricsLayout.Controls.Add(pnlMetric4, 3, 0);
            pageLayout.Controls.Add(metricsLayout, 0, 2);
            dgvReportDetails.Columns.AddRange(new DataGridViewColumn[] { colSKU, colProductName, colCategory, colOpeningStock, colStockIn, colStockOut, colCurrentStock, colStockStatus });
            pnlReportDetailsHeader.Controls.Add(lblReportDetailsTitle);
            pnlReportDetails.Controls.Add(dgvReportDetails);
            pnlReportDetails.Controls.Add(pnlReportDetailsHeader);
            pageLayout.Controls.Add(pnlReportDetails, 0, 3);
            chartStockDistribution.ChartAreas.Add(chartStockDistributionArea);
            chartStockDistribution.Legends.Add(chartStockDistributionLegend);
            chartStockDistribution.Series.Add(distributionSeries);
            pnlDistributionHeader.Controls.Add(lblDistributionTitle);
            pnlStockDistribution.Controls.Add(chartStockDistribution);
            pnlStockDistribution.Controls.Add(pnlDistributionHeader);
            pageLayout.Controls.Add(pnlStockDistribution, 0, 4);
            cmbReportType.SelectedIndexChanged += reportFilter_Changed;
            cmbCategory.SelectedValueChanged += reportFilter_Changed;
            dtpDateFrom.ValueChanged += reportFilter_Changed;
            dtpDateTo.ValueChanged += reportFilter_Changed;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 246);
            Dock = DockStyle.Fill;
            Padding = new Padding(12, 14, 12, 12);
            MinimumSize = new Size(820, 805);
            Size = new Size(1004, 805);
            Name = "InventoryReports";
            ((System.ComponentModel.ISupportInitialize) dgvReportDetails).EndInit();
            ((System.ComponentModel.ISupportInitialize) chartStockDistribution).EndInit();
            pnlDistributionHeader.ResumeLayout(false);
            pnlStockDistribution.ResumeLayout(false);
            pnlReportDetailsHeader.ResumeLayout(false);
            pnlReportDetails.ResumeLayout(false);
            pnlMetric4.ResumeLayout(false);
            pnlMetric3.ResumeLayout(false);
            pnlMetric2.ResumeLayout(false);
            pnlMetric1.ResumeLayout(false);
            metricsLayout.ResumeLayout(false);
            reportActions.ResumeLayout(false);
            filterLayout.ResumeLayout(false);
            pnlReportFilters.ResumeLayout(false);
            pnlPageHeader.ResumeLayout(false);
            pageLayout.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
