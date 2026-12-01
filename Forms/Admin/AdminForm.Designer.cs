namespace InventorySystem.Forms.Admin
{
    partial class AdminForm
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
            DataGridViewCellStyle headerStyleRecent = new DataGridViewCellStyle();
            DataGridViewCellStyle cellStyleRecent = new DataGridViewCellStyle();
            DataGridViewCellStyle headerStyleUsers = new DataGridViewCellStyle();
            DataGridViewCellStyle cellStyleUsers = new DataGridViewCellStyle();
            DataGridViewCellStyle headerStyleCategories = new DataGridViewCellStyle();
            DataGridViewCellStyle cellStyleCategories = new DataGridViewCellStyle();
            DataGridViewCellStyle headerStyleUnits = new DataGridViewCellStyle();
            DataGridViewCellStyle cellStyleUnits = new DataGridViewCellStyle();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();

            pnlHeader = new Panel();
            lblHeaderTitle = new Label();
            btnLogout = new Button();
            pnlSideBar = new Panel();
            lblMenuSection = new Label();
            btnNavDashboard = new Button();
            btnNavUsers = new Button();
            btnNavCategories = new Button();
            btnNavUnits = new Button();
            pnlContent = new Panel();

            // Dashboard View
            pnlDashboardView = new Panel();
            pnlDashHeader = new Panel();
            lblDashTitle = new Label();
            lblDashSubtitle = new Label();
            tlpKpiCards = new TableLayoutPanel();
            pnlCardTotalUsers = new Panel();
            lblTotalUsersTitle = new Label();
            lblNumTotalUsers = new Label();
            pnlCardActiveUsers = new Panel();
            lblActiveUsersTitle = new Label();
            lblNumActiveUsers = new Label();
            pnlCardTotalCategories = new Panel();
            lblTotalCategoriesTitle = new Label();
            lblNumTotalCategories = new Label();
            pnlCardTotalUnits = new Panel();
            lblTotalUnitsTitle = new Label();
            lblNumTotalUnits = new Label();
            tlpDashMiddle = new TableLayoutPanel();
            pnlSystemOverview = new Panel();
            pnlSystemOverviewSub = new Panel();
            lblSystemOverview = new Label();
            chartOverview = new System.Windows.Forms.DataVisualization.Charting.Chart();
            pnlQuickActions = new Panel();
            pnlQuickActionsSub = new Panel();
            lblQuickActions = new Label();
            tlpQuickActions = new TableLayoutPanel();
            btnQuickCreateUser = new Button();
            btnQuickAddCategory = new Button();
            btnQuickAddUnit = new Button();
            btnQuickManageUsers = new Button();
            pnlRecentUsers = new Panel();
            pnlRecentUsersSub = new Panel();
            lblRecentUsers = new Label();
            btnViewAllUsers = new Button();
            dgvRecentUsers = new DataGridView();
            colRecentUserId = new DataGridViewTextBoxColumn();
            colRecentUsername = new DataGridViewTextBoxColumn();
            colRecentUserFullName = new DataGridViewTextBoxColumn();
            colRecentUserRole = new DataGridViewTextBoxColumn();
            colRecentUserActive = new DataGridViewCheckBoxColumn();
            colRecentUserCreatedAt = new DataGridViewTextBoxColumn();

            // Users View
            pnlUsersView = new Panel();
            pnlUsersPageHeader = new Panel();
            lblUsersTitle = new Label();
            lblUsersSubtitle = new Label();
            pnlUserFilterBar = new Panel();
            lblSearchUser = new Label();
            txtSearchUser = new TextBox();
            cbxRoleFilter = new ComboBox();
            cbxStatusFilter = new ComboBox();
            btnSearchUser = new Button();
            btnAddUser = new Button();
            pnlUsersListCard = new Panel();
            pnlUsersListHeader = new Panel();
            lblUsersListTitle = new Label();
            btnEditUser = new Button();
            btnToggleUserStatus = new Button();
            dgvUsers = new DataGridView();
            colUserId = new DataGridViewTextBoxColumn();
            colUsername = new DataGridViewTextBoxColumn();
            colUserFullName = new DataGridViewTextBoxColumn();
            colUserRole = new DataGridViewTextBoxColumn();
            colUserActive = new DataGridViewCheckBoxColumn();
            colUserCreatedAt = new DataGridViewTextBoxColumn();

            // Categories View
            pnlCategoriesView = new Panel();
            pnlCategoriesPageHeader = new Panel();
            lblCategoriesTitle = new Label();
            lblCategoriesSubtitle = new Label();
            pnlCategoryFilterBar = new Panel();
            lblSearchCategory = new Label();
            txtSearchCategory = new TextBox();
            cbxCategoryStatusFilter = new ComboBox();
            btnSearchCategory = new Button();
            btnAddCategory = new Button();
            pnlCategoriesListCard = new Panel();
            pnlCategoriesListHeader = new Panel();
            lblCategoriesListTitle = new Label();
            btnEditCategory = new Button();
            btnToggleCategoryStatus = new Button();
            btnDeleteCategory = new Button();
            dgvCategories = new DataGridView();
            colCategoryId = new DataGridViewTextBoxColumn();
            colCategoryName = new DataGridViewTextBoxColumn();
            colCategoryDescription = new DataGridViewTextBoxColumn();
            colCategoryActive = new DataGridViewCheckBoxColumn();
            colCategoryProductCount = new DataGridViewTextBoxColumn();

            // Units View
            pnlUnitsView = new Panel();
            pnlUnitsPageHeader = new Panel();
            lblUnitsTitle = new Label();
            lblUnitsSubtitle = new Label();
            pnlUnitFilterBar = new Panel();
            lblSearchUnit = new Label();
            txtSearchUnit = new TextBox();
            btnSearchUnit = new Button();
            btnAddUnit = new Button();
            pnlUnitsListCard = new Panel();
            pnlUnitsListHeader = new Panel();
            lblUnitsListTitle = new Label();
            btnEditUnit = new Button();
            btnDeleteUnit = new Button();
            dgvUnits = new DataGridView();
            colUnitId = new DataGridViewTextBoxColumn();
            colUnitName = new DataGridViewTextBoxColumn();
            colUnitSymbol = new DataGridViewTextBoxColumn();
            colAllowsFraction = new DataGridViewCheckBoxColumn();
            colUnitProductCount = new DataGridViewTextBoxColumn();

            pnlHeader.SuspendLayout();
            pnlSideBar.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlDashboardView.SuspendLayout();
            pnlDashHeader.SuspendLayout();
            tlpKpiCards.SuspendLayout();
            pnlCardTotalUsers.SuspendLayout();
            pnlCardActiveUsers.SuspendLayout();
            pnlCardTotalCategories.SuspendLayout();
            pnlCardTotalUnits.SuspendLayout();
            tlpDashMiddle.SuspendLayout();
            pnlSystemOverview.SuspendLayout();
            pnlSystemOverviewSub.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartOverview).BeginInit();
            pnlQuickActions.SuspendLayout();
            pnlQuickActionsSub.SuspendLayout();
            tlpQuickActions.SuspendLayout();
            pnlRecentUsers.SuspendLayout();
            pnlRecentUsersSub.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentUsers).BeginInit();
            pnlUsersView.SuspendLayout();
            pnlUsersPageHeader.SuspendLayout();
            pnlUserFilterBar.SuspendLayout();
            pnlUsersListCard.SuspendLayout();
            pnlUsersListHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            pnlCategoriesView.SuspendLayout();
            pnlCategoriesPageHeader.SuspendLayout();
            pnlCategoryFilterBar.SuspendLayout();
            pnlCategoriesListCard.SuspendLayout();
            pnlCategoriesListHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            pnlUnitsView.SuspendLayout();
            pnlUnitsPageHeader.SuspendLayout();
            pnlUnitFilterBar.SuspendLayout();
            pnlUnitsListCard.SuspendLayout();
            pnlUnitsListHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUnits).BeginInit();
            SuspendLayout();

            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(142, 21, 35);
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Controls.Add(btnLogout);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1264, 45);
            pnlHeader.TabIndex = 0;
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeaderTitle.ForeColor = Color.White;
            lblHeaderTitle.Location = new Point(12, 7);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(76, 30);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "Admin";
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.BackColor = Color.FromArgb(172, 55, 34);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(115, 35, 29);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(1171, 9);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(80, 27);
            btnLogout.TabIndex = 1;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;

            // 
            // pnlSideBar
            // 
            pnlSideBar.BackColor = Color.FromArgb(142, 21, 35);
            pnlSideBar.Controls.Add(btnNavUnits);
            pnlSideBar.Controls.Add(btnNavCategories);
            pnlSideBar.Controls.Add(btnNavUsers);
            pnlSideBar.Controls.Add(btnNavDashboard);
            pnlSideBar.Controls.Add(lblMenuSection);
            pnlSideBar.Dock = DockStyle.Left;
            pnlSideBar.Location = new Point(0, 45);
            pnlSideBar.Name = "pnlSideBar";
            pnlSideBar.Size = new Size(260, 636);
            pnlSideBar.TabIndex = 1;
            // 
            // lblMenuSection
            // 
            lblMenuSection.AutoSize = true;
            lblMenuSection.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMenuSection.ForeColor = Color.FromArgb(243, 182, 182);
            lblMenuSection.Location = new Point(20, 28);
            lblMenuSection.Name = "lblMenuSection";
            lblMenuSection.Size = new Size(110, 15);
            lblMenuSection.TabIndex = 0;
            lblMenuSection.Text = "ADMINISTRATION";
            // 
            // btnNavDashboard
            // 
            btnNavDashboard.BackColor = Color.FromArgb(166, 55, 37);
            btnNavDashboard.Cursor = Cursors.Hand;
            btnNavDashboard.FlatAppearance.BorderSize = 0;
            btnNavDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(166, 55, 37);
            btnNavDashboard.FlatStyle = FlatStyle.Flat;
            btnNavDashboard.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNavDashboard.ForeColor = Color.WhiteSmoke;
            btnNavDashboard.Location = new Point(0, 56);
            btnNavDashboard.Name = "btnNavDashboard";
            btnNavDashboard.Padding = new Padding(20, 0, 0, 0);
            btnNavDashboard.Size = new Size(260, 44);
            btnNavDashboard.TabIndex = 1;
            btnNavDashboard.Text = "Dashboard";
            btnNavDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnNavDashboard.UseVisualStyleBackColor = false;
            btnNavDashboard.Click += btnNavDashboard_Click;
            // 
            // btnNavUsers
            // 
            btnNavUsers.BackColor = Color.FromArgb(142, 21, 35);
            btnNavUsers.Cursor = Cursors.Hand;
            btnNavUsers.FlatAppearance.BorderSize = 0;
            btnNavUsers.FlatAppearance.MouseOverBackColor = Color.FromArgb(166, 55, 37);
            btnNavUsers.FlatStyle = FlatStyle.Flat;
            btnNavUsers.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNavUsers.ForeColor = Color.WhiteSmoke;
            btnNavUsers.Location = new Point(0, 106);
            btnNavUsers.Name = "btnNavUsers";
            btnNavUsers.Padding = new Padding(20, 0, 0, 0);
            btnNavUsers.Size = new Size(260, 44);
            btnNavUsers.TabIndex = 2;
            btnNavUsers.Text = "User Management";
            btnNavUsers.TextAlign = ContentAlignment.MiddleLeft;
            btnNavUsers.UseVisualStyleBackColor = false;
            btnNavUsers.Click += btnNavUsers_Click;
            // 
            // btnNavCategories
            // 
            btnNavCategories.BackColor = Color.FromArgb(142, 21, 35);
            btnNavCategories.Cursor = Cursors.Hand;
            btnNavCategories.FlatAppearance.BorderSize = 0;
            btnNavCategories.FlatAppearance.MouseOverBackColor = Color.FromArgb(166, 55, 37);
            btnNavCategories.FlatStyle = FlatStyle.Flat;
            btnNavCategories.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNavCategories.ForeColor = Color.WhiteSmoke;
            btnNavCategories.Location = new Point(0, 156);
            btnNavCategories.Name = "btnNavCategories";
            btnNavCategories.Padding = new Padding(20, 0, 0, 0);
            btnNavCategories.Size = new Size(260, 44);
            btnNavCategories.TabIndex = 3;
            btnNavCategories.Text = "Category Management";
            btnNavCategories.TextAlign = ContentAlignment.MiddleLeft;
            btnNavCategories.UseVisualStyleBackColor = false;
            btnNavCategories.Click += btnNavCategories_Click;
            // 
            // btnNavUnits
            // 
            btnNavUnits.BackColor = Color.FromArgb(142, 21, 35);
            btnNavUnits.Cursor = Cursors.Hand;
            btnNavUnits.FlatAppearance.BorderSize = 0;
            btnNavUnits.FlatAppearance.MouseOverBackColor = Color.FromArgb(166, 55, 37);
            btnNavUnits.FlatStyle = FlatStyle.Flat;
            btnNavUnits.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNavUnits.ForeColor = Color.WhiteSmoke;
            btnNavUnits.Location = new Point(0, 206);
            btnNavUnits.Name = "btnNavUnits";
            btnNavUnits.Padding = new Padding(20, 0, 0, 0);
            btnNavUnits.Size = new Size(260, 44);
            btnNavUnits.TabIndex = 4;
            btnNavUnits.Text = "Unit Management";
            btnNavUnits.TextAlign = ContentAlignment.MiddleLeft;
            btnNavUnits.UseVisualStyleBackColor = false;
            btnNavUnits.Click += btnNavUnits_Click;

            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(255, 248, 246);
            pnlContent.Controls.Add(pnlUnitsView);
            pnlContent.Controls.Add(pnlCategoriesView);
            pnlContent.Controls.Add(pnlUsersView);
            pnlContent.Controls.Add(pnlDashboardView);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(260, 45);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1004, 636);
            pnlContent.TabIndex = 2;

            // =================================================================
            // DASHBOARD VIEW (Matches ManagerDashboard.cs)
            // =================================================================
            pnlDashboardView.BackColor = Color.FromArgb(255, 248, 246);
            pnlDashboardView.Controls.Add(pnlRecentUsers);
            pnlDashboardView.Controls.Add(tlpDashMiddle);
            pnlDashboardView.Controls.Add(tlpKpiCards);
            pnlDashboardView.Controls.Add(pnlDashHeader);
            pnlDashboardView.Dock = DockStyle.Fill;
            pnlDashboardView.Location = new Point(0, 0);
            pnlDashboardView.Name = "pnlDashboardView";
            pnlDashboardView.Size = new Size(1004, 636);
            pnlDashboardView.TabIndex = 0;
            // 
            // pnlDashHeader
            // 
            pnlDashHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlDashHeader.BackColor = Color.FromArgb(255, 248, 246);
            pnlDashHeader.Controls.Add(lblDashSubtitle);
            pnlDashHeader.Controls.Add(lblDashTitle);
            pnlDashHeader.Location = new Point(12, 10);
            pnlDashHeader.Name = "pnlDashHeader";
            pnlDashHeader.Size = new Size(980, 76);
            pnlDashHeader.TabIndex = 0;
            // 
            // lblDashTitle
            // 
            lblDashTitle.AutoSize = true;
            lblDashTitle.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDashTitle.ForeColor = Color.FromArgb(111, 20, 33);
            lblDashTitle.Location = new Point(4, 8);
            lblDashTitle.Name = "lblDashTitle";
            lblDashTitle.Size = new Size(240, 37);
            lblDashTitle.TabIndex = 0;
            lblDashTitle.Text = "Admin Dashboard";
            // 
            // lblDashSubtitle
            // 
            lblDashSubtitle.AutoSize = true;
            lblDashSubtitle.ForeColor = Color.FromArgb(86, 48, 44);
            lblDashSubtitle.Location = new Point(8, 46);
            lblDashSubtitle.Name = "lblDashSubtitle";
            lblDashSubtitle.Size = new Size(340, 15);
            lblDashSubtitle.TabIndex = 1;
            lblDashSubtitle.Text = "Overview of users, categories, units, and quick actions at a glance.";
            // 
            // tlpKpiCards
            // 
            tlpKpiCards.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tlpKpiCards.ColumnCount = 4;
            tlpKpiCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpiCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpiCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpiCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpiCards.Controls.Add(pnlCardTotalUsers, 0, 0);
            tlpKpiCards.Controls.Add(pnlCardActiveUsers, 1, 0);
            tlpKpiCards.Controls.Add(pnlCardTotalCategories, 2, 0);
            tlpKpiCards.Controls.Add(pnlCardTotalUnits, 3, 0);
            tlpKpiCards.Location = new Point(12, 92);
            tlpKpiCards.Name = "tlpKpiCards";
            tlpKpiCards.RowCount = 1;
            tlpKpiCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpKpiCards.Size = new Size(980, 95);
            tlpKpiCards.TabIndex = 1;
            // 
            // pnlCardTotalUsers
            // 
            pnlCardTotalUsers.BackColor = Color.FromArgb(243, 182, 182);
            pnlCardTotalUsers.BorderStyle = BorderStyle.FixedSingle;
            pnlCardTotalUsers.Controls.Add(lblNumTotalUsers);
            pnlCardTotalUsers.Controls.Add(lblTotalUsersTitle);
            pnlCardTotalUsers.Dock = DockStyle.Fill;
            pnlCardTotalUsers.Location = new Point(0, 0);
            pnlCardTotalUsers.Margin = new Padding(0, 0, 6, 0);
            pnlCardTotalUsers.Name = "pnlCardTotalUsers";
            pnlCardTotalUsers.Size = new Size(239, 95);
            pnlCardTotalUsers.TabIndex = 0;
            // 
            // lblTotalUsersTitle
            // 
            lblTotalUsersTitle.AutoSize = true;
            lblTotalUsersTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalUsersTitle.ForeColor = Color.Black;
            lblTotalUsersTitle.Location = new Point(16, 16);
            lblTotalUsersTitle.Name = "lblTotalUsersTitle";
            lblTotalUsersTitle.Size = new Size(96, 21);
            lblTotalUsersTitle.TabIndex = 0;
            lblTotalUsersTitle.Text = "Total Users";
            // 
            // lblNumTotalUsers
            // 
            lblNumTotalUsers.AutoSize = true;
            lblNumTotalUsers.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);
            lblNumTotalUsers.ForeColor = Color.Black;
            lblNumTotalUsers.Location = new Point(16, 42);
            lblNumTotalUsers.Name = "lblNumTotalUsers";
            lblNumTotalUsers.Size = new Size(32, 37);
            lblNumTotalUsers.TabIndex = 1;
            lblNumTotalUsers.Text = "0";
            // 
            // pnlCardActiveUsers
            // 
            pnlCardActiveUsers.BackColor = Color.FromArgb(243, 182, 182);
            pnlCardActiveUsers.BorderStyle = BorderStyle.FixedSingle;
            pnlCardActiveUsers.Controls.Add(lblNumActiveUsers);
            pnlCardActiveUsers.Controls.Add(lblActiveUsersTitle);
            pnlCardActiveUsers.Dock = DockStyle.Fill;
            pnlCardActiveUsers.Location = new Point(248, 0);
            pnlCardActiveUsers.Margin = new Padding(3, 0, 3, 0);
            pnlCardActiveUsers.Name = "pnlCardActiveUsers";
            pnlCardActiveUsers.Size = new Size(239, 95);
            pnlCardActiveUsers.TabIndex = 1;
            // 
            // lblActiveUsersTitle
            // 
            lblActiveUsersTitle.AutoSize = true;
            lblActiveUsersTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblActiveUsersTitle.ForeColor = Color.Black;
            lblActiveUsersTitle.Location = new Point(16, 16);
            lblActiveUsersTitle.Name = "lblActiveUsersTitle";
            lblActiveUsersTitle.Size = new Size(105, 21);
            lblActiveUsersTitle.TabIndex = 0;
            lblActiveUsersTitle.Text = "Active Users";
            // 
            // lblNumActiveUsers
            // 
            lblNumActiveUsers.AutoSize = true;
            lblNumActiveUsers.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);
            lblNumActiveUsers.ForeColor = Color.Black;
            lblNumActiveUsers.Location = new Point(16, 42);
            lblNumActiveUsers.Name = "lblNumActiveUsers";
            lblNumActiveUsers.Size = new Size(32, 37);
            lblNumActiveUsers.TabIndex = 1;
            lblNumActiveUsers.Text = "0";
            // 
            // pnlCardTotalCategories
            // 
            pnlCardTotalCategories.BackColor = Color.FromArgb(243, 182, 182);
            pnlCardTotalCategories.BorderStyle = BorderStyle.FixedSingle;
            pnlCardTotalCategories.Controls.Add(lblNumTotalCategories);
            pnlCardTotalCategories.Controls.Add(lblTotalCategoriesTitle);
            pnlCardTotalCategories.Dock = DockStyle.Fill;
            pnlCardTotalCategories.Location = new Point(493, 0);
            pnlCardTotalCategories.Margin = new Padding(3, 0, 3, 0);
            pnlCardTotalCategories.Name = "pnlCardTotalCategories";
            pnlCardTotalCategories.Size = new Size(239, 95);
            pnlCardTotalCategories.TabIndex = 2;
            // 
            // lblTotalCategoriesTitle
            // 
            lblTotalCategoriesTitle.AutoSize = true;
            lblTotalCategoriesTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalCategoriesTitle.ForeColor = Color.Black;
            lblTotalCategoriesTitle.Location = new Point(16, 16);
            lblTotalCategoriesTitle.Name = "lblTotalCategoriesTitle";
            lblTotalCategoriesTitle.Size = new Size(135, 21);
            lblTotalCategoriesTitle.TabIndex = 0;
            lblTotalCategoriesTitle.Text = "Total Categories";
            // 
            // lblNumTotalCategories
            // 
            lblNumTotalCategories.AutoSize = true;
            lblNumTotalCategories.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);
            lblNumTotalCategories.ForeColor = Color.Black;
            lblNumTotalCategories.Location = new Point(16, 42);
            lblNumTotalCategories.Name = "lblNumTotalCategories";
            lblNumTotalCategories.Size = new Size(32, 37);
            lblNumTotalCategories.TabIndex = 1;
            lblNumTotalCategories.Text = "0";
            // 
            // pnlCardTotalUnits
            // 
            pnlCardTotalUnits.BackColor = Color.FromArgb(243, 182, 182);
            pnlCardTotalUnits.BorderStyle = BorderStyle.FixedSingle;
            pnlCardTotalUnits.Controls.Add(lblNumTotalUnits);
            pnlCardTotalUnits.Controls.Add(lblTotalUnitsTitle);
            pnlCardTotalUnits.Dock = DockStyle.Fill;
            pnlCardTotalUnits.Location = new Point(741, 0);
            pnlCardTotalUnits.Margin = new Padding(6, 0, 0, 0);
            pnlCardTotalUnits.Name = "pnlCardTotalUnits";
            pnlCardTotalUnits.Size = new Size(239, 95);
            pnlCardTotalUnits.TabIndex = 3;
            // 
            // lblTotalUnitsTitle
            // 
            lblTotalUnitsTitle.AutoSize = true;
            lblTotalUnitsTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalUnitsTitle.ForeColor = Color.Black;
            lblTotalUnitsTitle.Location = new Point(16, 16);
            lblTotalUnitsTitle.Name = "lblTotalUnitsTitle";
            lblTotalUnitsTitle.Size = new Size(94, 21);
            lblTotalUnitsTitle.TabIndex = 0;
            lblTotalUnitsTitle.Text = "Total Units";
            // 
            // lblNumTotalUnits
            // 
            lblNumTotalUnits.AutoSize = true;
            lblNumTotalUnits.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);
            lblNumTotalUnits.ForeColor = Color.Black;
            lblNumTotalUnits.Location = new Point(16, 42);
            lblNumTotalUnits.Name = "lblNumTotalUnits";
            lblNumTotalUnits.Size = new Size(32, 37);
            lblNumTotalUnits.TabIndex = 1;
            lblNumTotalUnits.Text = "0";
            // 
            // tlpDashMiddle
            // 
            tlpDashMiddle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tlpDashMiddle.ColumnCount = 2;
            tlpDashMiddle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            tlpDashMiddle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlpDashMiddle.Controls.Add(pnlSystemOverview, 0, 0);
            tlpDashMiddle.Controls.Add(pnlQuickActions, 1, 0);
            tlpDashMiddle.Location = new Point(12, 197);
            tlpDashMiddle.Name = "tlpDashMiddle";
            tlpDashMiddle.RowCount = 1;
            tlpDashMiddle.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDashMiddle.Size = new Size(980, 210);
            tlpDashMiddle.TabIndex = 2;
            // 
            // pnlSystemOverview
            // 
            pnlSystemOverview.BackColor = Color.White;
            pnlSystemOverview.BorderStyle = BorderStyle.FixedSingle;
            pnlSystemOverview.Controls.Add(chartOverview);
            pnlSystemOverview.Controls.Add(pnlSystemOverviewSub);
            pnlSystemOverview.Dock = DockStyle.Fill;
            pnlSystemOverview.Location = new Point(0, 0);
            pnlSystemOverview.Margin = new Padding(0, 0, 6, 0);
            pnlSystemOverview.Name = "pnlSystemOverview";
            pnlSystemOverview.Size = new Size(562, 210);
            pnlSystemOverview.TabIndex = 0;
            // 
            // pnlSystemOverviewSub
            // 
            pnlSystemOverviewSub.BackColor = Color.FromArgb(142, 21, 35);
            pnlSystemOverviewSub.Controls.Add(lblSystemOverview);
            pnlSystemOverviewSub.Dock = DockStyle.Top;
            pnlSystemOverviewSub.Location = new Point(0, 0);
            pnlSystemOverviewSub.Name = "pnlSystemOverviewSub";
            pnlSystemOverviewSub.Size = new Size(560, 42);
            pnlSystemOverviewSub.TabIndex = 1;
            // 
            // lblSystemOverview
            // 
            lblSystemOverview.AutoSize = true;
            lblSystemOverview.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSystemOverview.ForeColor = Color.White;
            lblSystemOverview.Location = new Point(14, 10);
            lblSystemOverview.Name = "lblSystemOverview";
            lblSystemOverview.Size = new Size(146, 21);
            lblSystemOverview.TabIndex = 0;
            lblSystemOverview.Text = "System Overview";
            // 
            // chartOverview
            // 
            chartArea1.AxisX.MajorGrid.LineColor = Color.FromArgb(250, 224, 220);
            chartArea1.AxisY.MajorGrid.LineColor = Color.FromArgb(250, 224, 220);
            chartArea1.Name = "ChartArea1";
            chartOverview.ChartAreas.Add(chartArea1);
            chartOverview.Dock = DockStyle.Fill;
            legend1.Enabled = false;
            legend1.Name = "Legend1";
            chartOverview.Legends.Add(legend1);
            chartOverview.Location = new Point(0, 42);
            chartOverview.Name = "chartOverview";
            series1.ChartArea = "ChartArea1";
            series1.Color = Color.FromArgb(142, 21, 35);
            series1.IsValueShownAsLabel = true;
            series1.Legend = "Legend1";
            series1.Name = "Counts";
            chartOverview.Series.Add(series1);
            chartOverview.Size = new Size(560, 166);
            chartOverview.TabIndex = 0;
            // 
            // pnlQuickActions
            // 
            pnlQuickActions.BackColor = Color.FromArgb(255, 248, 246);
            pnlQuickActions.BorderStyle = BorderStyle.FixedSingle;
            pnlQuickActions.Controls.Add(tlpQuickActions);
            pnlQuickActions.Controls.Add(pnlQuickActionsSub);
            pnlQuickActions.Dock = DockStyle.Fill;
            pnlQuickActions.Location = new Point(574, 0);
            pnlQuickActions.Margin = new Padding(6, 0, 0, 0);
            pnlQuickActions.Name = "pnlQuickActions";
            pnlQuickActions.Size = new Size(406, 210);
            pnlQuickActions.TabIndex = 1;
            // 
            // pnlQuickActionsSub
            // 
            pnlQuickActionsSub.BackColor = Color.FromArgb(142, 21, 35);
            pnlQuickActionsSub.Controls.Add(lblQuickActions);
            pnlQuickActionsSub.Dock = DockStyle.Top;
            pnlQuickActionsSub.Location = new Point(0, 0);
            pnlQuickActionsSub.Name = "pnlQuickActionsSub";
            pnlQuickActionsSub.Size = new Size(404, 42);
            pnlQuickActionsSub.TabIndex = 0;
            // 
            // lblQuickActions
            // 
            lblQuickActions.AutoSize = true;
            lblQuickActions.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuickActions.ForeColor = Color.White;
            lblQuickActions.Location = new Point(14, 10);
            lblQuickActions.Name = "lblQuickActions";
            lblQuickActions.Size = new Size(115, 21);
            lblQuickActions.TabIndex = 0;
            lblQuickActions.Text = "Quick Actions";
            // 
            // tlpQuickActions
            // 
            tlpQuickActions.ColumnCount = 2;
            tlpQuickActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpQuickActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpQuickActions.Controls.Add(btnQuickCreateUser, 0, 0);
            tlpQuickActions.Controls.Add(btnQuickAddCategory, 1, 0);
            tlpQuickActions.Controls.Add(btnQuickAddUnit, 0, 1);
            tlpQuickActions.Controls.Add(btnQuickManageUsers, 1, 1);
            tlpQuickActions.Dock = DockStyle.Fill;
            tlpQuickActions.Location = new Point(0, 42);
            tlpQuickActions.Name = "tlpQuickActions";
            tlpQuickActions.Padding = new Padding(6);
            tlpQuickActions.RowCount = 2;
            tlpQuickActions.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpQuickActions.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpQuickActions.Size = new Size(404, 166);
            tlpQuickActions.TabIndex = 1;
            // 
            // btnQuickCreateUser
            // 
            btnQuickCreateUser.BackColor = Color.White;
            btnQuickCreateUser.Cursor = Cursors.Hand;
            btnQuickCreateUser.Dock = DockStyle.Fill;
            btnQuickCreateUser.FlatStyle = FlatStyle.Flat;
            btnQuickCreateUser.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btnQuickCreateUser.ForeColor = Color.FromArgb(111, 20, 33);
            btnQuickCreateUser.Location = new Point(10, 10);
            btnQuickCreateUser.Margin = new Padding(4);
            btnQuickCreateUser.Name = "btnQuickCreateUser";
            btnQuickCreateUser.Size = new Size(188, 69);
            btnQuickCreateUser.TabIndex = 0;
            btnQuickCreateUser.Text = "Create User";
            btnQuickCreateUser.UseVisualStyleBackColor = false;
            btnQuickCreateUser.Click += btnQuickCreateUser_Click;
            // 
            // btnQuickAddCategory
            // 
            btnQuickAddCategory.BackColor = Color.White;
            btnQuickAddCategory.Cursor = Cursors.Hand;
            btnQuickAddCategory.Dock = DockStyle.Fill;
            btnQuickAddCategory.FlatStyle = FlatStyle.Flat;
            btnQuickAddCategory.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btnQuickAddCategory.ForeColor = Color.FromArgb(111, 20, 33);
            btnQuickAddCategory.Location = new Point(206, 10);
            btnQuickAddCategory.Margin = new Padding(4);
            btnQuickAddCategory.Name = "btnQuickAddCategory";
            btnQuickAddCategory.Size = new Size(188, 69);
            btnQuickAddCategory.TabIndex = 1;
            btnQuickAddCategory.Text = "Add Category";
            btnQuickAddCategory.UseVisualStyleBackColor = false;
            btnQuickAddCategory.Click += btnQuickAddCategory_Click;
            // 
            // btnQuickAddUnit
            // 
            btnQuickAddUnit.BackColor = Color.White;
            btnQuickAddUnit.Cursor = Cursors.Hand;
            btnQuickAddUnit.Dock = DockStyle.Fill;
            btnQuickAddUnit.FlatStyle = FlatStyle.Flat;
            btnQuickAddUnit.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btnQuickAddUnit.ForeColor = Color.FromArgb(111, 20, 33);
            btnQuickAddUnit.Location = new Point(10, 87);
            btnQuickAddUnit.Margin = new Padding(4);
            btnQuickAddUnit.Name = "btnQuickAddUnit";
            btnQuickAddUnit.Size = new Size(188, 69);
            btnQuickAddUnit.TabIndex = 2;
            btnQuickAddUnit.Text = "Add Unit";
            btnQuickAddUnit.UseVisualStyleBackColor = false;
            btnQuickAddUnit.Click += btnQuickAddUnit_Click;
            // 
            // btnQuickManageUsers
            // 
            btnQuickManageUsers.BackColor = Color.White;
            btnQuickManageUsers.Cursor = Cursors.Hand;
            btnQuickManageUsers.Dock = DockStyle.Fill;
            btnQuickManageUsers.FlatStyle = FlatStyle.Flat;
            btnQuickManageUsers.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btnQuickManageUsers.ForeColor = Color.FromArgb(111, 20, 33);
            btnQuickManageUsers.Location = new Point(206, 87);
            btnQuickManageUsers.Margin = new Padding(4);
            btnQuickManageUsers.Name = "btnQuickManageUsers";
            btnQuickManageUsers.Size = new Size(188, 69);
            btnQuickManageUsers.TabIndex = 3;
            btnQuickManageUsers.Text = "Manage Users";
            btnQuickManageUsers.UseVisualStyleBackColor = false;
            btnQuickManageUsers.Click += btnQuickManageUsers_Click;
            // 
            // pnlRecentUsers
            // 
            pnlRecentUsers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlRecentUsers.BackColor = Color.White;
            pnlRecentUsers.BorderStyle = BorderStyle.FixedSingle;
            pnlRecentUsers.Controls.Add(dgvRecentUsers);
            pnlRecentUsers.Controls.Add(pnlRecentUsersSub);
            pnlRecentUsers.Location = new Point(12, 417);
            pnlRecentUsers.Name = "pnlRecentUsers";
            pnlRecentUsers.Size = new Size(980, 207);
            pnlRecentUsers.TabIndex = 3;
            // 
            // pnlRecentUsersSub
            // 
            pnlRecentUsersSub.BackColor = Color.FromArgb(142, 21, 35);
            pnlRecentUsersSub.Controls.Add(btnViewAllUsers);
            pnlRecentUsersSub.Controls.Add(lblRecentUsers);
            pnlRecentUsersSub.Dock = DockStyle.Top;
            pnlRecentUsersSub.Location = new Point(0, 0);
            pnlRecentUsersSub.Name = "pnlRecentUsersSub";
            pnlRecentUsersSub.Size = new Size(978, 44);
            pnlRecentUsersSub.TabIndex = 1;
            // 
            // lblRecentUsers
            // 
            lblRecentUsers.AutoSize = true;
            lblRecentUsers.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecentUsers.ForeColor = Color.White;
            lblRecentUsers.Location = new Point(14, 11);
            lblRecentUsers.Name = "lblRecentUsers";
            lblRecentUsers.Size = new Size(112, 21);
            lblRecentUsers.TabIndex = 0;
            lblRecentUsers.Text = "Recent Users";
            // 
            // btnViewAllUsers
            // 
            btnViewAllUsers.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnViewAllUsers.BackColor = Color.White;
            btnViewAllUsers.Cursor = Cursors.Hand;
            btnViewAllUsers.FlatStyle = FlatStyle.Flat;
            btnViewAllUsers.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewAllUsers.ForeColor = Color.FromArgb(142, 21, 35);
            btnViewAllUsers.Location = new Point(854, 10);
            btnViewAllUsers.Name = "btnViewAllUsers";
            btnViewAllUsers.Size = new Size(112, 25);
            btnViewAllUsers.TabIndex = 1;
            btnViewAllUsers.Text = "View All   -->";
            btnViewAllUsers.UseVisualStyleBackColor = false;
            btnViewAllUsers.Click += btnViewAllUsers_Click;
            // 
            // dgvRecentUsers
            // 
            dgvRecentUsers.AllowUserToAddRows = false;
            dgvRecentUsers.AllowUserToDeleteRows = false;
            dgvRecentUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecentUsers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRecentUsers.RowTemplate.Height = 30;
            dgvRecentUsers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 248, 246);
            dgvRecentUsers.BackgroundColor = Color.White;
            dgvRecentUsers.BorderStyle = BorderStyle.None;
            headerStyleRecent.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyleRecent.BackColor = Color.FromArgb(250, 224, 220);
            headerStyleRecent.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            headerStyleRecent.ForeColor = Color.FromArgb(52, 30, 31);
            headerStyleRecent.SelectionBackColor = Color.FromArgb(250, 224, 220);
            headerStyleRecent.SelectionForeColor = Color.FromArgb(52, 30, 31);
            dgvRecentUsers.ColumnHeadersDefaultCellStyle = headerStyleRecent;
            dgvRecentUsers.ColumnHeadersHeight = 36;
            dgvRecentUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellStyleRecent.Alignment = DataGridViewContentAlignment.MiddleLeft;
            cellStyleRecent.BackColor = Color.White;
            cellStyleRecent.Font = new Font("Segoe UI", 9F);
            cellStyleRecent.ForeColor = Color.FromArgb(52, 30, 31);
            cellStyleRecent.SelectionBackColor = Color.FromArgb(142, 21, 35);
            cellStyleRecent.SelectionForeColor = Color.White;
            dgvRecentUsers.DefaultCellStyle = cellStyleRecent;
            dgvRecentUsers.Dock = DockStyle.Fill;
            dgvRecentUsers.EnableHeadersVisualStyles = false;
            dgvRecentUsers.GridColor = Color.FromArgb(221, 171, 161);
            dgvRecentUsers.Location = new Point(0, 44);
            dgvRecentUsers.MultiSelect = false;
            dgvRecentUsers.Name = "dgvRecentUsers";
            dgvRecentUsers.AutoGenerateColumns = false;
            dgvRecentUsers.Columns.AddRange(new DataGridViewColumn[] { colRecentUserId, colRecentUsername, colRecentUserFullName, colRecentUserRole, colRecentUserActive, colRecentUserCreatedAt });
            colRecentUserId.Name = "colRecentUserId";
            colRecentUserId.DataPropertyName = "UserId";
            colRecentUserId.HeaderText = "User ID";
            colRecentUserId.FillWeight = 65F;
            colRecentUsername.Name = "colRecentUsername";
            colRecentUsername.DataPropertyName = "Username";
            colRecentUsername.HeaderText = "Username";
            colRecentUsername.FillWeight = 119F;
            colRecentUserFullName.Name = "colRecentUserFullName";
            colRecentUserFullName.DataPropertyName = "FullName";
            colRecentUserFullName.HeaderText = "Full Name";
            colRecentUserFullName.FillWeight = 178F;
            colRecentUserRole.Name = "colRecentUserRole";
            colRecentUserRole.DataPropertyName = "UserRole";
            colRecentUserRole.HeaderText = "Role";
            colRecentUserRole.FillWeight = 100F;
            colRecentUserActive.Name = "colRecentUserActive";
            colRecentUserActive.DataPropertyName = "IsActive";
            colRecentUserActive.HeaderText = "Active";
            colRecentUserActive.FillWeight = 82F;
            colRecentUserCreatedAt.Name = "colRecentUserCreatedAt";
            colRecentUserCreatedAt.DataPropertyName = "CreatedAt";
            colRecentUserCreatedAt.HeaderText = "Created At";
            colRecentUserCreatedAt.FillWeight = 150F;
            dgvRecentUsers.ReadOnly = true;
            dgvRecentUsers.RowHeadersVisible = false;
            dgvRecentUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecentUsers.Size = new Size(978, 161);
            dgvRecentUsers.TabIndex = 0;

            // =================================================================
            // USER MANAGEMENT VIEW
            // =================================================================
            pnlUsersView.BackColor = Color.FromArgb(255, 248, 246);
            pnlUsersView.Controls.Add(pnlUsersListCard);
            pnlUsersView.Controls.Add(pnlUserFilterBar);
            pnlUsersView.Controls.Add(pnlUsersPageHeader);
            pnlUsersView.Dock = DockStyle.Fill;
            pnlUsersView.Location = new Point(0, 0);
            pnlUsersView.Name = "pnlUsersView";
            pnlUsersView.Size = new Size(1004, 636);
            pnlUsersView.TabIndex = 1;
            pnlUsersView.Visible = false;
            // 
            // pnlUsersPageHeader
            // 
            pnlUsersPageHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlUsersPageHeader.BackColor = Color.FromArgb(255, 248, 246);
            pnlUsersPageHeader.Controls.Add(lblUsersSubtitle);
            pnlUsersPageHeader.Controls.Add(lblUsersTitle);
            pnlUsersPageHeader.Location = new Point(12, 10);
            pnlUsersPageHeader.Name = "pnlUsersPageHeader";
            pnlUsersPageHeader.Size = new Size(980, 76);
            pnlUsersPageHeader.TabIndex = 0;
            // 
            // lblUsersTitle
            // 
            lblUsersTitle.AutoSize = true;
            lblUsersTitle.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsersTitle.ForeColor = Color.FromArgb(111, 20, 33);
            lblUsersTitle.Location = new Point(4, 8);
            lblUsersTitle.Name = "lblUsersTitle";
            lblUsersTitle.Size = new Size(250, 37);
            lblUsersTitle.TabIndex = 0;
            lblUsersTitle.Text = "User Management";
            // 
            // lblUsersSubtitle
            // 
            lblUsersSubtitle.AutoSize = true;
            lblUsersSubtitle.ForeColor = Color.FromArgb(86, 48, 44);
            lblUsersSubtitle.Location = new Point(8, 46);
            lblUsersSubtitle.Name = "lblUsersSubtitle";
            lblUsersSubtitle.Size = new Size(320, 15);
            lblUsersSubtitle.TabIndex = 1;
            lblUsersSubtitle.Text = "Create, edit, filter, and manage system user accounts.";
            // 
            // pnlUserFilterBar
            // 
            pnlUserFilterBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlUserFilterBar.BackColor = Color.FromArgb(243, 182, 182);
            pnlUserFilterBar.BorderStyle = BorderStyle.FixedSingle;
            pnlUserFilterBar.Controls.Add(btnAddUser);
            pnlUserFilterBar.Controls.Add(btnSearchUser);
            pnlUserFilterBar.Controls.Add(cbxStatusFilter);
            pnlUserFilterBar.Controls.Add(cbxRoleFilter);
            pnlUserFilterBar.Controls.Add(txtSearchUser);
            pnlUserFilterBar.Controls.Add(lblSearchUser);
            pnlUserFilterBar.Location = new Point(12, 92);
            pnlUserFilterBar.Name = "pnlUserFilterBar";
            pnlUserFilterBar.Size = new Size(980, 62);
            pnlUserFilterBar.TabIndex = 1;
            // 
            // lblSearchUser
            // 
            lblSearchUser.AutoSize = true;
            lblSearchUser.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSearchUser.ForeColor = Color.FromArgb(52, 30, 31);
            lblSearchUser.Location = new Point(14, 22);
            lblSearchUser.Name = "lblSearchUser";
            lblSearchUser.Size = new Size(49, 15);
            lblSearchUser.TabIndex = 0;
            lblSearchUser.Text = "Search:";
            // 
            // txtSearchUser
            // 
            txtSearchUser.Location = new Point(72, 18);
            txtSearchUser.Name = "txtSearchUser";
            txtSearchUser.PlaceholderText = "Search username or full name...";
            txtSearchUser.Size = new Size(215, 23);
            txtSearchUser.TabIndex = 1;
            txtSearchUser.KeyDown += txtSearchUser_KeyDown;
            // 
            // cbxRoleFilter
            // 
            cbxRoleFilter.BackColor = Color.White;
            cbxRoleFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxRoleFilter.FormattingEnabled = true;
            cbxRoleFilter.Items.AddRange(new object[] { "All Roles", "Admin", "Manager", "Staff" });
            cbxRoleFilter.Location = new Point(297, 18);
            cbxRoleFilter.Name = "cbxRoleFilter";
            cbxRoleFilter.Size = new Size(120, 23);
            cbxRoleFilter.TabIndex = 2;
            cbxRoleFilter.SelectedIndex = 0;
            cbxRoleFilter.SelectedIndexChanged += cbxRoleFilter_SelectedIndexChanged;
            // 
            // cbxStatusFilter
            // 
            cbxStatusFilter.BackColor = Color.White;
            cbxStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxStatusFilter.FormattingEnabled = true;
            cbxStatusFilter.Items.AddRange(new object[] { "All Status", "Active", "Inactive" });
            cbxStatusFilter.Location = new Point(425, 18);
            cbxStatusFilter.Name = "cbxStatusFilter";
            cbxStatusFilter.Size = new Size(115, 23);
            cbxStatusFilter.TabIndex = 3;
            cbxStatusFilter.SelectedIndex = 0;
            cbxStatusFilter.SelectedIndexChanged += cbxStatusFilter_SelectedIndexChanged;
            // 
            // btnSearchUser
            // 
            btnSearchUser.BackColor = Color.FromArgb(142, 21, 35);
            btnSearchUser.Cursor = Cursors.Hand;
            btnSearchUser.FlatAppearance.BorderSize = 0;
            btnSearchUser.FlatStyle = FlatStyle.Flat;
            btnSearchUser.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearchUser.ForeColor = Color.White;
            btnSearchUser.Location = new Point(550, 14);
            btnSearchUser.Name = "btnSearchUser";
            btnSearchUser.Size = new Size(90, 32);
            btnSearchUser.TabIndex = 4;
            btnSearchUser.Text = "Search";
            btnSearchUser.UseVisualStyleBackColor = false;
            btnSearchUser.Click += btnSearchUser_Click;
            // 
            // btnAddUser
            // 
            btnAddUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddUser.BackColor = Color.FromArgb(142, 21, 35);
            btnAddUser.Cursor = Cursors.Hand;
            btnAddUser.FlatAppearance.BorderSize = 0;
            btnAddUser.FlatStyle = FlatStyle.Flat;
            btnAddUser.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddUser.ForeColor = Color.White;
            btnAddUser.Location = new Point(834, 14);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(130, 32);
            btnAddUser.TabIndex = 5;
            btnAddUser.Text = "+ Create User";
            btnAddUser.UseVisualStyleBackColor = false;
            btnAddUser.Click += btnAddUser_Click;
            // 
            // pnlUsersListCard
            // 
            pnlUsersListCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlUsersListCard.BackColor = Color.White;
            pnlUsersListCard.BorderStyle = BorderStyle.FixedSingle;
            pnlUsersListCard.Controls.Add(dgvUsers);
            pnlUsersListCard.Controls.Add(pnlUsersListHeader);
            pnlUsersListCard.Location = new Point(12, 164);
            pnlUsersListCard.Name = "pnlUsersListCard";
            pnlUsersListCard.Size = new Size(980, 460);
            pnlUsersListCard.TabIndex = 2;
            // 
            // pnlUsersListHeader
            // 
            pnlUsersListHeader.BackColor = Color.FromArgb(142, 21, 35);
            pnlUsersListHeader.Controls.Add(btnToggleUserStatus);
            pnlUsersListHeader.Controls.Add(btnEditUser);
            pnlUsersListHeader.Controls.Add(lblUsersListTitle);
            pnlUsersListHeader.Dock = DockStyle.Top;
            pnlUsersListHeader.Location = new Point(0, 0);
            pnlUsersListHeader.Name = "pnlUsersListHeader";
            pnlUsersListHeader.Size = new Size(978, 44);
            pnlUsersListHeader.TabIndex = 0;
            // 
            // lblUsersListTitle
            // 
            lblUsersListTitle.AutoSize = true;
            lblUsersListTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsersListTitle.ForeColor = Color.White;
            lblUsersListTitle.Location = new Point(14, 11);
            lblUsersListTitle.Name = "lblUsersListTitle";
            lblUsersListTitle.Size = new Size(88, 21);
            lblUsersListTitle.TabIndex = 0;
            lblUsersListTitle.Text = "Users List";
            // 
            // btnEditUser
            // 
            btnEditUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEditUser.BackColor = Color.White;
            btnEditUser.Cursor = Cursors.Hand;
            btnEditUser.FlatStyle = FlatStyle.Flat;
            btnEditUser.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditUser.ForeColor = Color.FromArgb(142, 21, 35);
            btnEditUser.Location = new Point(756, 10);
            btnEditUser.Name = "btnEditUser";
            btnEditUser.Size = new Size(95, 25);
            btnEditUser.TabIndex = 1;
            btnEditUser.Text = "Edit User";
            btnEditUser.UseVisualStyleBackColor = false;
            btnEditUser.Click += btnEditUser_Click;
            // 
            // btnToggleUserStatus
            // 
            btnToggleUserStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnToggleUserStatus.BackColor = Color.White;
            btnToggleUserStatus.Cursor = Cursors.Hand;
            btnToggleUserStatus.FlatStyle = FlatStyle.Flat;
            btnToggleUserStatus.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnToggleUserStatus.ForeColor = Color.FromArgb(142, 21, 35);
            btnToggleUserStatus.Location = new Point(859, 10);
            btnToggleUserStatus.Name = "btnToggleUserStatus";
            btnToggleUserStatus.Size = new Size(108, 25);
            btnToggleUserStatus.TabIndex = 2;
            btnToggleUserStatus.Text = "Toggle Status";
            btnToggleUserStatus.UseVisualStyleBackColor = false;
            btnToggleUserStatus.Click += btnToggleUserStatus_Click;
            // 
            // dgvUsers
            // 
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvUsers.RowTemplate.Height = 30;
            dgvUsers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 248, 246);
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.BorderStyle = BorderStyle.None;
            headerStyleUsers.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyleUsers.BackColor = Color.FromArgb(250, 224, 220);
            headerStyleUsers.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            headerStyleUsers.ForeColor = Color.FromArgb(52, 30, 31);
            headerStyleUsers.SelectionBackColor = Color.FromArgb(250, 224, 220);
            headerStyleUsers.SelectionForeColor = Color.FromArgb(52, 30, 31);
            dgvUsers.ColumnHeadersDefaultCellStyle = headerStyleUsers;
            dgvUsers.ColumnHeadersHeight = 36;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellStyleUsers.Alignment = DataGridViewContentAlignment.MiddleLeft;
            cellStyleUsers.BackColor = Color.White;
            cellStyleUsers.Font = new Font("Segoe UI", 9F);
            cellStyleUsers.ForeColor = Color.FromArgb(52, 30, 31);
            cellStyleUsers.SelectionBackColor = Color.FromArgb(142, 21, 35);
            cellStyleUsers.SelectionForeColor = Color.White;
            dgvUsers.DefaultCellStyle = cellStyleUsers;
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.EnableHeadersVisualStyles = false;
            dgvUsers.GridColor = Color.FromArgb(221, 171, 161);
            dgvUsers.Location = new Point(0, 44);
            dgvUsers.MultiSelect = false;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.AutoGenerateColumns = false;
            dgvUsers.Columns.AddRange(new DataGridViewColumn[] { colUserId, colUsername, colUserFullName, colUserRole, colUserActive, colUserCreatedAt });
            colUserId.Name = "colUserId";
            colUserId.DataPropertyName = "UserId";
            colUserId.HeaderText = "User ID";
            colUserId.FillWeight = 65F;
            colUsername.Name = "colUsername";
            colUsername.DataPropertyName = "Username";
            colUsername.HeaderText = "Username";
            colUsername.FillWeight = 119F;
            colUserFullName.Name = "colUserFullName";
            colUserFullName.DataPropertyName = "FullName";
            colUserFullName.HeaderText = "Full Name";
            colUserFullName.FillWeight = 178F;
            colUserRole.Name = "colUserRole";
            colUserRole.DataPropertyName = "UserRole";
            colUserRole.HeaderText = "Role";
            colUserRole.FillWeight = 100F;
            colUserActive.Name = "colUserActive";
            colUserActive.DataPropertyName = "IsActive";
            colUserActive.HeaderText = "Active";
            colUserActive.FillWeight = 82F;
            colUserCreatedAt.Name = "colUserCreatedAt";
            colUserCreatedAt.DataPropertyName = "CreatedAt";
            colUserCreatedAt.HeaderText = "Created At";
            colUserCreatedAt.FillWeight = 150F;
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new Size(978, 414);
            dgvUsers.TabIndex = 1;

            // =================================================================
            // CATEGORY MANAGEMENT VIEW
            // =================================================================
            pnlCategoriesView.BackColor = Color.FromArgb(255, 248, 246);
            pnlCategoriesView.Controls.Add(pnlCategoriesListCard);
            pnlCategoriesView.Controls.Add(pnlCategoryFilterBar);
            pnlCategoriesView.Controls.Add(pnlCategoriesPageHeader);
            pnlCategoriesView.Dock = DockStyle.Fill;
            pnlCategoriesView.Location = new Point(0, 0);
            pnlCategoriesView.Name = "pnlCategoriesView";
            pnlCategoriesView.Size = new Size(1004, 636);
            pnlCategoriesView.TabIndex = 2;
            pnlCategoriesView.Visible = false;
            // 
            // pnlCategoriesPageHeader
            // 
            pnlCategoriesPageHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlCategoriesPageHeader.BackColor = Color.FromArgb(255, 248, 246);
            pnlCategoriesPageHeader.Controls.Add(lblCategoriesSubtitle);
            pnlCategoriesPageHeader.Controls.Add(lblCategoriesTitle);
            pnlCategoriesPageHeader.Location = new Point(12, 10);
            pnlCategoriesPageHeader.Name = "pnlCategoriesPageHeader";
            pnlCategoriesPageHeader.Size = new Size(980, 76);
            pnlCategoriesPageHeader.TabIndex = 0;
            // 
            // lblCategoriesTitle
            // 
            lblCategoriesTitle.AutoSize = true;
            lblCategoriesTitle.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCategoriesTitle.ForeColor = Color.FromArgb(111, 20, 33);
            lblCategoriesTitle.Location = new Point(4, 8);
            lblCategoriesTitle.Name = "lblCategoriesTitle";
            lblCategoriesTitle.Size = new Size(300, 37);
            lblCategoriesTitle.TabIndex = 0;
            lblCategoriesTitle.Text = "Category Management";
            // 
            // lblCategoriesSubtitle
            // 
            lblCategoriesSubtitle.AutoSize = true;
            lblCategoriesSubtitle.ForeColor = Color.FromArgb(86, 48, 44);
            lblCategoriesSubtitle.Location = new Point(8, 46);
            lblCategoriesSubtitle.Name = "lblCategoriesSubtitle";
            lblCategoriesSubtitle.Size = new Size(330, 15);
            lblCategoriesSubtitle.TabIndex = 1;
            lblCategoriesSubtitle.Text = "Organize product categories and manage their active status.";
            // 
            // pnlCategoryFilterBar
            // 
            pnlCategoryFilterBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlCategoryFilterBar.BackColor = Color.FromArgb(243, 182, 182);
            pnlCategoryFilterBar.BorderStyle = BorderStyle.FixedSingle;
            pnlCategoryFilterBar.Controls.Add(btnAddCategory);
            pnlCategoryFilterBar.Controls.Add(btnSearchCategory);
            pnlCategoryFilterBar.Controls.Add(cbxCategoryStatusFilter);
            pnlCategoryFilterBar.Controls.Add(txtSearchCategory);
            pnlCategoryFilterBar.Controls.Add(lblSearchCategory);
            pnlCategoryFilterBar.Location = new Point(12, 92);
            pnlCategoryFilterBar.Name = "pnlCategoryFilterBar";
            pnlCategoryFilterBar.Size = new Size(980, 62);
            pnlCategoryFilterBar.TabIndex = 1;
            // 
            // lblSearchCategory
            // 
            lblSearchCategory.AutoSize = true;
            lblSearchCategory.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSearchCategory.ForeColor = Color.FromArgb(52, 30, 31);
            lblSearchCategory.Location = new Point(14, 22);
            lblSearchCategory.Name = "lblSearchCategory";
            lblSearchCategory.Size = new Size(49, 15);
            lblSearchCategory.TabIndex = 0;
            lblSearchCategory.Text = "Search:";
            // 
            // txtSearchCategory
            // 
            txtSearchCategory.Location = new Point(72, 18);
            txtSearchCategory.Name = "txtSearchCategory";
            txtSearchCategory.PlaceholderText = "Search category name or description...";
            txtSearchCategory.Size = new Size(250, 23);
            txtSearchCategory.TabIndex = 1;
            txtSearchCategory.KeyDown += txtSearchCategory_KeyDown;
            // 
            // cbxCategoryStatusFilter
            // 
            cbxCategoryStatusFilter.BackColor = Color.White;
            cbxCategoryStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxCategoryStatusFilter.FormattingEnabled = true;
            cbxCategoryStatusFilter.Items.AddRange(new object[] { "All Status", "Active", "Inactive" });
            cbxCategoryStatusFilter.Location = new Point(332, 18);
            cbxCategoryStatusFilter.Name = "cbxCategoryStatusFilter";
            cbxCategoryStatusFilter.Size = new Size(120, 23);
            cbxCategoryStatusFilter.TabIndex = 2;
            cbxCategoryStatusFilter.SelectedIndex = 0;
            cbxCategoryStatusFilter.SelectedIndexChanged += cbxCategoryStatusFilter_SelectedIndexChanged;
            // 
            // btnSearchCategory
            // 
            btnSearchCategory.BackColor = Color.FromArgb(142, 21, 35);
            btnSearchCategory.Cursor = Cursors.Hand;
            btnSearchCategory.FlatAppearance.BorderSize = 0;
            btnSearchCategory.FlatStyle = FlatStyle.Flat;
            btnSearchCategory.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearchCategory.ForeColor = Color.White;
            btnSearchCategory.Location = new Point(462, 14);
            btnSearchCategory.Name = "btnSearchCategory";
            btnSearchCategory.Size = new Size(90, 32);
            btnSearchCategory.TabIndex = 3;
            btnSearchCategory.Text = "Search";
            btnSearchCategory.UseVisualStyleBackColor = false;
            btnSearchCategory.Click += btnSearchCategory_Click;
            // 
            // btnAddCategory
            // 
            btnAddCategory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddCategory.BackColor = Color.FromArgb(142, 21, 35);
            btnAddCategory.Cursor = Cursors.Hand;
            btnAddCategory.FlatAppearance.BorderSize = 0;
            btnAddCategory.FlatStyle = FlatStyle.Flat;
            btnAddCategory.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddCategory.ForeColor = Color.White;
            btnAddCategory.Location = new Point(824, 14);
            btnAddCategory.Name = "btnAddCategory";
            btnAddCategory.Size = new Size(140, 32);
            btnAddCategory.TabIndex = 4;
            btnAddCategory.Text = "+ Add Category";
            btnAddCategory.UseVisualStyleBackColor = false;
            btnAddCategory.Click += btnAddCategory_Click;
            // 
            // pnlCategoriesListCard
            // 
            pnlCategoriesListCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlCategoriesListCard.BackColor = Color.White;
            pnlCategoriesListCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCategoriesListCard.Controls.Add(dgvCategories);
            pnlCategoriesListCard.Controls.Add(pnlCategoriesListHeader);
            pnlCategoriesListCard.Location = new Point(12, 164);
            pnlCategoriesListCard.Name = "pnlCategoriesListCard";
            pnlCategoriesListCard.Size = new Size(980, 460);
            pnlCategoriesListCard.TabIndex = 2;
            // 
            // pnlCategoriesListHeader
            // 
            pnlCategoriesListHeader.BackColor = Color.FromArgb(142, 21, 35);
            pnlCategoriesListHeader.Controls.Add(btnDeleteCategory);
            pnlCategoriesListHeader.Controls.Add(btnToggleCategoryStatus);
            pnlCategoriesListHeader.Controls.Add(btnEditCategory);
            pnlCategoriesListHeader.Controls.Add(lblCategoriesListTitle);
            pnlCategoriesListHeader.Dock = DockStyle.Top;
            pnlCategoriesListHeader.Location = new Point(0, 0);
            pnlCategoriesListHeader.Name = "pnlCategoriesListHeader";
            pnlCategoriesListHeader.Size = new Size(978, 44);
            pnlCategoriesListHeader.TabIndex = 0;
            // 
            // lblCategoriesListTitle
            // 
            lblCategoriesListTitle.AutoSize = true;
            lblCategoriesListTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCategoriesListTitle.ForeColor = Color.White;
            lblCategoriesListTitle.Location = new Point(14, 11);
            lblCategoriesListTitle.Name = "lblCategoriesListTitle";
            lblCategoriesListTitle.Size = new Size(125, 21);
            lblCategoriesListTitle.TabIndex = 0;
            lblCategoriesListTitle.Text = "Categories List";
            // 
            // btnEditCategory
            // 
            btnEditCategory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEditCategory.BackColor = Color.White;
            btnEditCategory.Cursor = Cursors.Hand;
            btnEditCategory.FlatStyle = FlatStyle.Flat;
            btnEditCategory.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditCategory.ForeColor = Color.FromArgb(142, 21, 35);
            btnEditCategory.Location = new Point(660, 10);
            btnEditCategory.Name = "btnEditCategory";
            btnEditCategory.Size = new Size(85, 25);
            btnEditCategory.TabIndex = 1;
            btnEditCategory.Text = "Edit";
            btnEditCategory.UseVisualStyleBackColor = false;
            btnEditCategory.Click += btnEditCategory_Click;
            // 
            // btnToggleCategoryStatus
            // 
            btnToggleCategoryStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnToggleCategoryStatus.BackColor = Color.White;
            btnToggleCategoryStatus.Cursor = Cursors.Hand;
            btnToggleCategoryStatus.FlatStyle = FlatStyle.Flat;
            btnToggleCategoryStatus.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnToggleCategoryStatus.ForeColor = Color.FromArgb(142, 21, 35);
            btnToggleCategoryStatus.Location = new Point(753, 10);
            btnToggleCategoryStatus.Name = "btnToggleCategoryStatus";
            btnToggleCategoryStatus.Size = new Size(115, 25);
            btnToggleCategoryStatus.TabIndex = 2;
            btnToggleCategoryStatus.Text = "Toggle Status";
            btnToggleCategoryStatus.UseVisualStyleBackColor = false;
            btnToggleCategoryStatus.Click += btnToggleCategoryStatus_Click;
            // 
            // btnDeleteCategory
            // 
            btnDeleteCategory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDeleteCategory.BackColor = Color.White;
            btnDeleteCategory.Cursor = Cursors.Hand;
            btnDeleteCategory.FlatStyle = FlatStyle.Flat;
            btnDeleteCategory.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteCategory.ForeColor = Color.FromArgb(142, 21, 35);
            btnDeleteCategory.Location = new Point(876, 10);
            btnDeleteCategory.Name = "btnDeleteCategory";
            btnDeleteCategory.Size = new Size(90, 25);
            btnDeleteCategory.TabIndex = 3;
            btnDeleteCategory.Text = "Delete";
            btnDeleteCategory.UseVisualStyleBackColor = false;
            btnDeleteCategory.Click += btnDeleteCategory_Click;
            // 
            // dgvCategories
            // 
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AllowUserToDeleteRows = false;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCategories.RowTemplate.Height = 30;
            dgvCategories.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 248, 246);
            dgvCategories.BackgroundColor = Color.White;
            dgvCategories.BorderStyle = BorderStyle.None;
            headerStyleCategories.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyleCategories.BackColor = Color.FromArgb(250, 224, 220);
            headerStyleCategories.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            headerStyleCategories.ForeColor = Color.FromArgb(52, 30, 31);
            headerStyleCategories.SelectionBackColor = Color.FromArgb(250, 224, 220);
            headerStyleCategories.SelectionForeColor = Color.FromArgb(52, 30, 31);
            dgvCategories.ColumnHeadersDefaultCellStyle = headerStyleCategories;
            dgvCategories.ColumnHeadersHeight = 36;
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellStyleCategories.Alignment = DataGridViewContentAlignment.MiddleLeft;
            cellStyleCategories.BackColor = Color.White;
            cellStyleCategories.Font = new Font("Segoe UI", 9F);
            cellStyleCategories.ForeColor = Color.FromArgb(52, 30, 31);
            cellStyleCategories.SelectionBackColor = Color.FromArgb(142, 21, 35);
            cellStyleCategories.SelectionForeColor = Color.White;
            dgvCategories.DefaultCellStyle = cellStyleCategories;
            dgvCategories.Dock = DockStyle.Fill;
            dgvCategories.EnableHeadersVisualStyles = false;
            dgvCategories.GridColor = Color.FromArgb(221, 171, 161);
            dgvCategories.Location = new Point(0, 44);
            dgvCategories.MultiSelect = false;
            dgvCategories.Name = "dgvCategories";
            dgvCategories.AutoGenerateColumns = false;
            dgvCategories.Columns.AddRange(new DataGridViewColumn[] { colCategoryId, colCategoryName, colCategoryDescription, colCategoryActive, colCategoryProductCount });
            colCategoryId.Name = "colCategoryId";
            colCategoryId.DataPropertyName = "CategoryId";
            colCategoryId.HeaderText = "Category ID";
            colCategoryId.FillWeight = 87F;
            colCategoryName.Name = "colCategoryName";
            colCategoryName.DataPropertyName = "CategoryName";
            colCategoryName.HeaderText = "Category Name";
            colCategoryName.FillWeight = 175F;
            colCategoryDescription.Name = "colCategoryDescription";
            colCategoryDescription.DataPropertyName = "Description";
            colCategoryDescription.HeaderText = "Description";
            colCategoryDescription.FillWeight = 245F;
            colCategoryActive.Name = "colCategoryActive";
            colCategoryActive.DataPropertyName = "IsActive";
            colCategoryActive.HeaderText = "Active";
            colCategoryActive.FillWeight = 95F;
            colCategoryProductCount.Name = "colCategoryProductCount";
            colCategoryProductCount.DataPropertyName = "ProductCount";
            colCategoryProductCount.HeaderText = "Products Count";
            colCategoryProductCount.FillWeight = 123F;
            dgvCategories.ReadOnly = true;
            dgvCategories.RowHeadersVisible = false;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.Size = new Size(978, 414);
            dgvCategories.TabIndex = 1;

            // =================================================================
            // UNIT MANAGEMENT VIEW
            // =================================================================
            pnlUnitsView.BackColor = Color.FromArgb(255, 248, 246);
            pnlUnitsView.Controls.Add(pnlUnitsListCard);
            pnlUnitsView.Controls.Add(pnlUnitFilterBar);
            pnlUnitsView.Controls.Add(pnlUnitsPageHeader);
            pnlUnitsView.Dock = DockStyle.Fill;
            pnlUnitsView.Location = new Point(0, 0);
            pnlUnitsView.Name = "pnlUnitsView";
            pnlUnitsView.Size = new Size(1004, 636);
            pnlUnitsView.TabIndex = 3;
            pnlUnitsView.Visible = false;
            // 
            // pnlUnitsPageHeader
            // 
            pnlUnitsPageHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlUnitsPageHeader.BackColor = Color.FromArgb(255, 248, 246);
            pnlUnitsPageHeader.Controls.Add(lblUnitsSubtitle);
            pnlUnitsPageHeader.Controls.Add(lblUnitsTitle);
            pnlUnitsPageHeader.Location = new Point(12, 10);
            pnlUnitsPageHeader.Name = "pnlUnitsPageHeader";
            pnlUnitsPageHeader.Size = new Size(980, 76);
            pnlUnitsPageHeader.TabIndex = 0;
            // 
            // lblUnitsTitle
            // 
            lblUnitsTitle.AutoSize = true;
            lblUnitsTitle.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUnitsTitle.ForeColor = Color.FromArgb(111, 20, 33);
            lblUnitsTitle.Location = new Point(4, 8);
            lblUnitsTitle.Name = "lblUnitsTitle";
            lblUnitsTitle.Size = new Size(250, 37);
            lblUnitsTitle.TabIndex = 0;
            lblUnitsTitle.Text = "Unit Management";
            // 
            // lblUnitsSubtitle
            // 
            lblUnitsSubtitle.AutoSize = true;
            lblUnitsSubtitle.ForeColor = Color.FromArgb(86, 48, 44);
            lblUnitsSubtitle.Location = new Point(8, 46);
            lblUnitsSubtitle.Name = "lblUnitsSubtitle";
            lblUnitsSubtitle.Size = new Size(340, 15);
            lblUnitsSubtitle.TabIndex = 1;
            lblUnitsSubtitle.Text = "Define measurement units, symbols, and fractional quantity rules.";
            // 
            // pnlUnitFilterBar
            // 
            pnlUnitFilterBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlUnitFilterBar.BackColor = Color.FromArgb(243, 182, 182);
            pnlUnitFilterBar.BorderStyle = BorderStyle.FixedSingle;
            pnlUnitFilterBar.Controls.Add(btnAddUnit);
            pnlUnitFilterBar.Controls.Add(btnSearchUnit);
            pnlUnitFilterBar.Controls.Add(txtSearchUnit);
            pnlUnitFilterBar.Controls.Add(lblSearchUnit);
            pnlUnitFilterBar.Location = new Point(12, 92);
            pnlUnitFilterBar.Name = "pnlUnitFilterBar";
            pnlUnitFilterBar.Size = new Size(980, 62);
            pnlUnitFilterBar.TabIndex = 1;
            // 
            // lblSearchUnit
            // 
            lblSearchUnit.AutoSize = true;
            lblSearchUnit.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSearchUnit.ForeColor = Color.FromArgb(52, 30, 31);
            lblSearchUnit.Location = new Point(14, 22);
            lblSearchUnit.Name = "lblSearchUnit";
            lblSearchUnit.Size = new Size(49, 15);
            lblSearchUnit.TabIndex = 0;
            lblSearchUnit.Text = "Search:";
            // 
            // txtSearchUnit
            // 
            txtSearchUnit.Location = new Point(72, 18);
            txtSearchUnit.Name = "txtSearchUnit";
            txtSearchUnit.PlaceholderText = "Search unit name or symbol...";
            txtSearchUnit.Size = new Size(260, 23);
            txtSearchUnit.TabIndex = 1;
            txtSearchUnit.KeyDown += txtSearchUnit_KeyDown;
            // 
            // btnSearchUnit
            // 
            btnSearchUnit.BackColor = Color.FromArgb(142, 21, 35);
            btnSearchUnit.Cursor = Cursors.Hand;
            btnSearchUnit.FlatAppearance.BorderSize = 0;
            btnSearchUnit.FlatStyle = FlatStyle.Flat;
            btnSearchUnit.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearchUnit.ForeColor = Color.White;
            btnSearchUnit.Location = new Point(342, 14);
            btnSearchUnit.Name = "btnSearchUnit";
            btnSearchUnit.Size = new Size(90, 32);
            btnSearchUnit.TabIndex = 2;
            btnSearchUnit.Text = "Search";
            btnSearchUnit.UseVisualStyleBackColor = false;
            btnSearchUnit.Click += btnSearchUnit_Click;
            // 
            // btnAddUnit
            // 
            btnAddUnit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddUnit.BackColor = Color.FromArgb(142, 21, 35);
            btnAddUnit.Cursor = Cursors.Hand;
            btnAddUnit.FlatAppearance.BorderSize = 0;
            btnAddUnit.FlatStyle = FlatStyle.Flat;
            btnAddUnit.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddUnit.ForeColor = Color.White;
            btnAddUnit.Location = new Point(844, 14);
            btnAddUnit.Name = "btnAddUnit";
            btnAddUnit.Size = new Size(120, 32);
            btnAddUnit.TabIndex = 3;
            btnAddUnit.Text = "+ Add Unit";
            btnAddUnit.UseVisualStyleBackColor = false;
            btnAddUnit.Click += btnAddUnit_Click;
            // 
            // pnlUnitsListCard
            // 
            pnlUnitsListCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlUnitsListCard.BackColor = Color.White;
            pnlUnitsListCard.BorderStyle = BorderStyle.FixedSingle;
            pnlUnitsListCard.Controls.Add(dgvUnits);
            pnlUnitsListCard.Controls.Add(pnlUnitsListHeader);
            pnlUnitsListCard.Location = new Point(12, 164);
            pnlUnitsListCard.Name = "pnlUnitsListCard";
            pnlUnitsListCard.Size = new Size(980, 460);
            pnlUnitsListCard.TabIndex = 2;
            // 
            // pnlUnitsListHeader
            // 
            pnlUnitsListHeader.BackColor = Color.FromArgb(142, 21, 35);
            pnlUnitsListHeader.Controls.Add(btnDeleteUnit);
            pnlUnitsListHeader.Controls.Add(btnEditUnit);
            pnlUnitsListHeader.Controls.Add(lblUnitsListTitle);
            pnlUnitsListHeader.Dock = DockStyle.Top;
            pnlUnitsListHeader.Location = new Point(0, 0);
            pnlUnitsListHeader.Name = "pnlUnitsListHeader";
            pnlUnitsListHeader.Size = new Size(978, 44);
            pnlUnitsListHeader.TabIndex = 0;
            // 
            // lblUnitsListTitle
            // 
            lblUnitsListTitle.AutoSize = true;
            lblUnitsListTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUnitsListTitle.ForeColor = Color.White;
            lblUnitsListTitle.Location = new Point(14, 11);
            lblUnitsListTitle.Name = "lblUnitsListTitle";
            lblUnitsListTitle.Size = new Size(86, 21);
            lblUnitsListTitle.TabIndex = 0;
            lblUnitsListTitle.Text = "Units List";
            // 
            // btnEditUnit
            // 
            btnEditUnit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEditUnit.BackColor = Color.White;
            btnEditUnit.Cursor = Cursors.Hand;
            btnEditUnit.FlatStyle = FlatStyle.Flat;
            btnEditUnit.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditUnit.ForeColor = Color.FromArgb(142, 21, 35);
            btnEditUnit.Location = new Point(772, 10);
            btnEditUnit.Name = "btnEditUnit";
            btnEditUnit.Size = new Size(90, 25);
            btnEditUnit.TabIndex = 1;
            btnEditUnit.Text = "Edit";
            btnEditUnit.UseVisualStyleBackColor = false;
            btnEditUnit.Click += btnEditUnit_Click;
            // 
            // btnDeleteUnit
            // 
            btnDeleteUnit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDeleteUnit.BackColor = Color.White;
            btnDeleteUnit.Cursor = Cursors.Hand;
            btnDeleteUnit.FlatStyle = FlatStyle.Flat;
            btnDeleteUnit.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteUnit.ForeColor = Color.FromArgb(142, 21, 35);
            btnDeleteUnit.Location = new Point(870, 10);
            btnDeleteUnit.Name = "btnDeleteUnit";
            btnDeleteUnit.Size = new Size(96, 25);
            btnDeleteUnit.TabIndex = 2;
            btnDeleteUnit.Text = "Delete";
            btnDeleteUnit.UseVisualStyleBackColor = false;
            btnDeleteUnit.Click += btnDeleteUnit_Click;
            // 
            // dgvUnits
            // 
            dgvUnits.AllowUserToAddRows = false;
            dgvUnits.AllowUserToDeleteRows = false;
            dgvUnits.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUnits.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvUnits.RowTemplate.Height = 30;
            dgvUnits.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 248, 246);
            dgvUnits.BackgroundColor = Color.White;
            dgvUnits.BorderStyle = BorderStyle.None;
            headerStyleUnits.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyleUnits.BackColor = Color.FromArgb(250, 224, 220);
            headerStyleUnits.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            headerStyleUnits.ForeColor = Color.FromArgb(52, 30, 31);
            headerStyleUnits.SelectionBackColor = Color.FromArgb(250, 224, 220);
            headerStyleUnits.SelectionForeColor = Color.FromArgb(52, 30, 31);
            dgvUnits.ColumnHeadersDefaultCellStyle = headerStyleUnits;
            dgvUnits.ColumnHeadersHeight = 36;
            dgvUnits.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellStyleUnits.Alignment = DataGridViewContentAlignment.MiddleLeft;
            cellStyleUnits.BackColor = Color.White;
            cellStyleUnits.Font = new Font("Segoe UI", 9F);
            cellStyleUnits.ForeColor = Color.FromArgb(52, 30, 31);
            cellStyleUnits.SelectionBackColor = Color.FromArgb(142, 21, 35);
            cellStyleUnits.SelectionForeColor = Color.White;
            dgvUnits.DefaultCellStyle = cellStyleUnits;
            dgvUnits.Dock = DockStyle.Fill;
            dgvUnits.EnableHeadersVisualStyles = false;
            dgvUnits.GridColor = Color.FromArgb(221, 171, 161);
            dgvUnits.Location = new Point(0, 44);
            dgvUnits.MultiSelect = false;
            dgvUnits.Name = "dgvUnits";
            dgvUnits.AutoGenerateColumns = false;
            dgvUnits.Columns.AddRange(new DataGridViewColumn[] { colUnitId, colUnitName, colUnitSymbol, colAllowsFraction, colUnitProductCount });
            colUnitId.Name = "colUnitId";
            colUnitId.DataPropertyName = "UnitId";
            colUnitId.HeaderText = "Unit ID";
            colUnitId.FillWeight = 78F;
            colUnitName.Name = "colUnitName";
            colUnitName.DataPropertyName = "UnitName";
            colUnitName.HeaderText = "Unit Name";
            colUnitName.FillWeight = 220F;
            colUnitSymbol.Name = "colUnitSymbol";
            colUnitSymbol.DataPropertyName = "UnitSymbol";
            colUnitSymbol.HeaderText = "Symbol";
            colUnitSymbol.FillWeight = 105F;
            colAllowsFraction.Name = "colAllowsFraction";
            colAllowsFraction.DataPropertyName = "AllowsFraction";
            colAllowsFraction.HeaderText = "Allows Fraction";
            colAllowsFraction.FillWeight = 151F;
            colUnitProductCount.Name = "colUnitProductCount";
            colUnitProductCount.DataPropertyName = "ProductCount";
            colUnitProductCount.HeaderText = "Products Count";
            colUnitProductCount.FillWeight = 113F;
            dgvUnits.ReadOnly = true;
            dgvUnits.RowHeadersVisible = false;
            dgvUnits.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUnits.Size = new Size(978, 414);
            dgvUnits.TabIndex = 1;

            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1264, 681);
            Controls.Add(pnlContent);
            Controls.Add(pnlSideBar);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(1080, 650);
            Name = "AdminForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin Dashboard";
            WindowState = FormWindowState.Maximized;
            Load += AdminForm_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlSideBar.ResumeLayout(false);
            pnlSideBar.PerformLayout();
            pnlContent.ResumeLayout(false);
            pnlDashboardView.ResumeLayout(false);
            pnlDashHeader.ResumeLayout(false);
            pnlDashHeader.PerformLayout();
            tlpKpiCards.ResumeLayout(false);
            pnlCardTotalUsers.ResumeLayout(false);
            pnlCardTotalUsers.PerformLayout();
            pnlCardActiveUsers.ResumeLayout(false);
            pnlCardActiveUsers.PerformLayout();
            pnlCardTotalCategories.ResumeLayout(false);
            pnlCardTotalCategories.PerformLayout();
            pnlCardTotalUnits.ResumeLayout(false);
            pnlCardTotalUnits.PerformLayout();
            tlpDashMiddle.ResumeLayout(false);
            pnlSystemOverview.ResumeLayout(false);
            pnlSystemOverviewSub.ResumeLayout(false);
            pnlSystemOverviewSub.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartOverview).EndInit();
            pnlQuickActions.ResumeLayout(false);
            pnlQuickActionsSub.ResumeLayout(false);
            pnlQuickActionsSub.PerformLayout();
            tlpQuickActions.ResumeLayout(false);
            pnlRecentUsers.ResumeLayout(false);
            pnlRecentUsersSub.ResumeLayout(false);
            pnlRecentUsersSub.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentUsers).EndInit();
            pnlUsersView.ResumeLayout(false);
            pnlUsersPageHeader.ResumeLayout(false);
            pnlUsersPageHeader.PerformLayout();
            pnlUserFilterBar.ResumeLayout(false);
            pnlUserFilterBar.PerformLayout();
            pnlUsersListCard.ResumeLayout(false);
            pnlUsersListHeader.ResumeLayout(false);
            pnlUsersListHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            pnlCategoriesView.ResumeLayout(false);
            pnlCategoriesPageHeader.ResumeLayout(false);
            pnlCategoriesPageHeader.PerformLayout();
            pnlCategoryFilterBar.ResumeLayout(false);
            pnlCategoryFilterBar.PerformLayout();
            pnlCategoriesListCard.ResumeLayout(false);
            pnlCategoriesListHeader.ResumeLayout(false);
            pnlCategoriesListHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            pnlUnitsView.ResumeLayout(false);
            pnlUnitsPageHeader.ResumeLayout(false);
            pnlUnitsPageHeader.PerformLayout();
            pnlUnitFilterBar.ResumeLayout(false);
            pnlUnitFilterBar.PerformLayout();
            pnlUnitsListCard.ResumeLayout(false);
            pnlUnitsListHeader.ResumeLayout(false);
            pnlUnitsListHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUnits).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private Button btnLogout;
        private Panel pnlSideBar;
        private Label lblMenuSection;
        private Button btnNavDashboard;
        private Button btnNavUsers;
        private Button btnNavCategories;
        private Button btnNavUnits;
        private Panel pnlContent;

        // Dashboard View
        private Panel pnlDashboardView;
        private Panel pnlDashHeader;
        private Label lblDashTitle;
        private Label lblDashSubtitle;
        private TableLayoutPanel tlpKpiCards;
        private Panel pnlCardTotalUsers;
        private Label lblTotalUsersTitle;
        private Label lblNumTotalUsers;
        private Panel pnlCardActiveUsers;
        private Label lblActiveUsersTitle;
        private Label lblNumActiveUsers;
        private Panel pnlCardTotalCategories;
        private Label lblTotalCategoriesTitle;
        private Label lblNumTotalCategories;
        private Panel pnlCardTotalUnits;
        private Label lblTotalUnitsTitle;
        private Label lblNumTotalUnits;
        private TableLayoutPanel tlpDashMiddle;
        private Panel pnlSystemOverview;
        private Panel pnlSystemOverviewSub;
        private Label lblSystemOverview;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartOverview;
        private Panel pnlQuickActions;
        private Panel pnlQuickActionsSub;
        private Label lblQuickActions;
        private TableLayoutPanel tlpQuickActions;
        private Button btnQuickCreateUser;
        private Button btnQuickAddCategory;
        private Button btnQuickAddUnit;
        private Button btnQuickManageUsers;
        private Panel pnlRecentUsers;
        private Panel pnlRecentUsersSub;
        private Label lblRecentUsers;
        private Button btnViewAllUsers;
        private DataGridView dgvRecentUsers;

        // User Management View
        private Panel pnlUsersView;
        private Panel pnlUsersPageHeader;
        private Label lblUsersTitle;
        private Label lblUsersSubtitle;
        private Panel pnlUserFilterBar;
        private Label lblSearchUser;
        private TextBox txtSearchUser;
        private ComboBox cbxRoleFilter;
        private ComboBox cbxStatusFilter;
        private Button btnSearchUser;
        private Button btnAddUser;
        private Panel pnlUsersListCard;
        private Panel pnlUsersListHeader;
        private Label lblUsersListTitle;
        private Button btnEditUser;
        private Button btnToggleUserStatus;
        private DataGridView dgvUsers;

        // Category Management View
        private Panel pnlCategoriesView;
        private Panel pnlCategoriesPageHeader;
        private Label lblCategoriesTitle;
        private Label lblCategoriesSubtitle;
        private Panel pnlCategoryFilterBar;
        private Label lblSearchCategory;
        private TextBox txtSearchCategory;
        private ComboBox cbxCategoryStatusFilter;
        private Button btnSearchCategory;
        private Button btnAddCategory;
        private Panel pnlCategoriesListCard;
        private Panel pnlCategoriesListHeader;
        private Label lblCategoriesListTitle;
        private Button btnEditCategory;
        private Button btnToggleCategoryStatus;
        private Button btnDeleteCategory;
        private DataGridView dgvCategories;

        // Unit Management View
        private Panel pnlUnitsView;
        private Panel pnlUnitsPageHeader;
        private Label lblUnitsTitle;
        private Label lblUnitsSubtitle;
        private Panel pnlUnitFilterBar;
        private Label lblSearchUnit;
        private TextBox txtSearchUnit;
        private Button btnSearchUnit;
        private Button btnAddUnit;
        private Panel pnlUnitsListCard;
        private Panel pnlUnitsListHeader;
        private Label lblUnitsListTitle;
        private Button btnEditUnit;
        private Button btnDeleteUnit;
        private DataGridView dgvUnits;
        private DataGridViewTextBoxColumn colRecentUserId;
        private DataGridViewTextBoxColumn colRecentUsername;
        private DataGridViewTextBoxColumn colRecentUserFullName;
        private DataGridViewTextBoxColumn colRecentUserRole;
        private DataGridViewCheckBoxColumn colRecentUserActive;
        private DataGridViewTextBoxColumn colRecentUserCreatedAt;
        private DataGridViewTextBoxColumn colUserId;
        private DataGridViewTextBoxColumn colUsername;
        private DataGridViewTextBoxColumn colUserFullName;
        private DataGridViewTextBoxColumn colUserRole;
        private DataGridViewCheckBoxColumn colUserActive;
        private DataGridViewTextBoxColumn colUserCreatedAt;
        private DataGridViewTextBoxColumn colCategoryId;
        private DataGridViewTextBoxColumn colCategoryName;
        private DataGridViewTextBoxColumn colCategoryDescription;
        private DataGridViewCheckBoxColumn colCategoryActive;
        private DataGridViewTextBoxColumn colCategoryProductCount;
        private DataGridViewTextBoxColumn colUnitId;
        private DataGridViewTextBoxColumn colUnitName;
        private DataGridViewTextBoxColumn colUnitSymbol;
        private DataGridViewCheckBoxColumn colAllowsFraction;
        private DataGridViewTextBoxColumn colUnitProductCount;
    }
}
