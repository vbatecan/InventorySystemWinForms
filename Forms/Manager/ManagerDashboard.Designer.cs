namespace InventorySystem.Forms.Manager
{
    partial class ManagerDashboard
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea5 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend5 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series5 = new System.Windows.Forms.DataVisualization.Charting.Series();
            lblTitle = new Label();
            lblSubTitle = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            lblNumProduct = new Label();
            lblTotalProducts = new Label();
            panel3 = new Panel();
            lblNumStocks = new Label();
            lblTotalStock = new Label();
            panel4 = new Panel();
            lblNumLowStock = new Label();
            lblLowStock = new Label();
            panel5 = new Panel();
            lblNumMovement = new Label();
            lblTotalMovement = new Label();
            pnlInventoryOverview = new Panel();
            chartInventory = new System.Windows.Forms.DataVisualization.Charting.Chart();
            pnlInventoryOverviewSub = new Panel();
            picInventory = new PictureBox();
            lblInventoryOverview = new Label();
            pnlQuickActions = new Panel();
            btnViewReports = new Button();
            btnSearchInventory = new Button();
            btnEditProduct = new Button();
            btnAddProduct = new Button();
            pnlQuickActionsSub = new Panel();
            picActions = new PictureBox();
            lblQuickActions = new Label();
            pnlRecentActivity = new Panel();
            panel6 = new Panel();
            btnViewAll = new Button();
            pictureBox1 = new PictureBox();
            lblbRecentActivity = new Label();
            dgvRecentActivity = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            picPageIcon = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox6 = new PictureBox();
            pictureBox7 = new PictureBox();
            pictureBox8 = new PictureBox();
            pictureBox9 = new PictureBox();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            pnlInventoryOverview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartInventory).BeginInit();
            pnlInventoryOverviewSub.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picInventory).BeginInit();
            pnlQuickActions.SuspendLayout();
            pnlQuickActionsSub.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picActions).BeginInit();
            pnlRecentActivity.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRecentActivity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picPageIcon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(10, 39, 93);
            lblTitle.Location = new Point(71, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(279, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Manager Dashboard";
            // 
            // lblSubTitle
            // 
            lblSubTitle.AutoSize = true;
            lblSubTitle.ForeColor = Color.FromArgb(20, 45, 85);
            lblSubTitle.Location = new Point(76, 45);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new Size(305, 15);
            lblSubTitle.TabIndex = 1;
            lblSubTitle.Text = "Overview of inventory, products, and reports at a glance.";
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.FromArgb(245, 248, 253);
            panel1.Controls.Add(picPageIcon);
            panel1.Controls.Add(lblTitle);
            panel1.Controls.Add(lblSubTitle);
            panel1.Location = new Point(8, 9);
            panel1.Name = "panel1";
            panel1.Size = new Size(967, 78);
            panel1.TabIndex = 3;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Transparent;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(pictureBox2);
            panel2.Controls.Add(lblNumProduct);
            panel2.Controls.Add(lblTotalProducts);
            panel2.Location = new Point(8, 93);
            panel2.Name = "panel2";
            panel2.Size = new Size(237, 95);
            panel2.TabIndex = 4;
            // 
            // lblNumProduct
            // 
            lblNumProduct.AutoSize = true;
            lblNumProduct.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);
            lblNumProduct.ForeColor = Color.Black;
            lblNumProduct.Location = new Point(73, 38);
            lblNumProduct.Name = "lblNumProduct";
            lblNumProduct.Size = new Size(65, 37);
            lblNumProduct.TabIndex = 2;
            lblNumProduct.Text = "250";
            // 
            // lblTotalProducts
            // 
            lblTotalProducts.AutoSize = true;
            lblTotalProducts.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalProducts.ForeColor = Color.Black;
            lblTotalProducts.Location = new Point(76, 19);
            lblTotalProducts.Name = "lblTotalProducts";
            lblTotalProducts.Size = new Size(123, 21);
            lblTotalProducts.TabIndex = 1;
            lblTotalProducts.Text = "Total Products ";
            // 
            // panel3
            // 
            panel3.BackColor = Color.Transparent;
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(pictureBox4);
            panel3.Controls.Add(lblNumStocks);
            panel3.Controls.Add(lblTotalStock);
            panel3.Location = new Point(251, 93);
            panel3.Name = "panel3";
            panel3.Size = new Size(237, 95);
            panel3.TabIndex = 5;
            // 
            // lblNumStocks
            // 
            lblNumStocks.AutoSize = true;
            lblNumStocks.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);
            lblNumStocks.ForeColor = Color.Black;
            lblNumStocks.Location = new Point(75, 38);
            lblNumStocks.Name = "lblNumStocks";
            lblNumStocks.Size = new Size(65, 37);
            lblNumStocks.TabIndex = 2;
            lblNumStocks.Text = "450";
            // 
            // lblTotalStock
            // 
            lblTotalStock.AutoSize = true;
            lblTotalStock.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalStock.ForeColor = Color.Black;
            lblTotalStock.Location = new Point(75, 18);
            lblTotalStock.Name = "lblTotalStock";
            lblTotalStock.Size = new Size(94, 21);
            lblTotalStock.TabIndex = 1;
            lblTotalStock.Text = "Total Stock";
            // 
            // panel4
            // 
            panel4.BackColor = Color.Transparent;
            panel4.BorderStyle = BorderStyle.FixedSingle;
            panel4.Controls.Add(pictureBox3);
            panel4.Controls.Add(lblNumLowStock);
            panel4.Controls.Add(lblLowStock);
            panel4.Location = new Point(495, 93);
            panel4.Name = "panel4";
            panel4.Size = new Size(237, 95);
            panel4.TabIndex = 6;
            // 
            // lblNumLowStock
            // 
            lblNumLowStock.AutoSize = true;
            lblNumLowStock.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);
            lblNumLowStock.ForeColor = Color.Black;
            lblNumLowStock.Location = new Point(77, 37);
            lblNumLowStock.Name = "lblNumLowStock";
            lblNumLowStock.Size = new Size(49, 37);
            lblNumLowStock.TabIndex = 2;
            lblNumLowStock.Text = "28";
            // 
            // lblLowStock
            // 
            lblLowStock.AutoSize = true;
            lblLowStock.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblLowStock.ForeColor = Color.Black;
            lblLowStock.Location = new Point(77, 18);
            lblLowStock.Name = "lblLowStock";
            lblLowStock.Size = new Size(133, 21);
            lblLowStock.TabIndex = 1;
            lblLowStock.Text = "Low Stock Items";
            // 
            // panel5
            // 
            panel5.BackColor = Color.Transparent;
            panel5.BorderStyle = BorderStyle.FixedSingle;
            panel5.Controls.Add(pictureBox5);
            panel5.Controls.Add(lblNumMovement);
            panel5.Controls.Add(lblTotalMovement);
            panel5.Location = new Point(738, 93);
            panel5.Name = "panel5";
            panel5.Size = new Size(237, 95);
            panel5.TabIndex = 7;
            // 
            // lblNumMovement
            // 
            lblNumMovement.AutoSize = true;
            lblNumMovement.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);
            lblNumMovement.ForeColor = Color.Black;
            lblNumMovement.Location = new Point(79, 37);
            lblNumMovement.Name = "lblNumMovement";
            lblNumMovement.Size = new Size(65, 37);
            lblNumMovement.TabIndex = 2;
            lblNumMovement.Text = "700";
            // 
            // lblTotalMovement
            // 
            lblTotalMovement.AutoSize = true;
            lblTotalMovement.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalMovement.ForeColor = Color.Black;
            lblTotalMovement.Location = new Point(79, 18);
            lblTotalMovement.Name = "lblTotalMovement";
            lblTotalMovement.Size = new Size(135, 21);
            lblTotalMovement.TabIndex = 1;
            lblTotalMovement.Text = "Total Movement";
            // 
            // pnlInventoryOverview
            // 
            pnlInventoryOverview.BackColor = Color.White;
            pnlInventoryOverview.BorderStyle = BorderStyle.FixedSingle;
            pnlInventoryOverview.Controls.Add(chartInventory);
            pnlInventoryOverview.Controls.Add(pnlInventoryOverviewSub);
            pnlInventoryOverview.Location = new Point(8, 194);
            pnlInventoryOverview.Name = "pnlInventoryOverview";
            pnlInventoryOverview.Size = new Size(567, 205);
            pnlInventoryOverview.TabIndex = 8;
            // 
            // chartInventory
            // 
            chartInventory.BorderlineColor = Color.Transparent;
            chartInventory.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            chartArea5.Name = "ChartArea1";
            chartInventory.ChartAreas.Add(chartArea5);
            chartInventory.Dock = DockStyle.Bottom;
            legend5.Name = "Legend1";
            chartInventory.Legends.Add(legend5);
            chartInventory.Location = new Point(0, 43);
            chartInventory.Name = "chartInventory";
            series5.ChartArea = "ChartArea1";
            series5.Legend = "Legend1";
            series5.Name = "Series1";
            chartInventory.Series.Add(series5);
            chartInventory.Size = new Size(565, 160);
            chartInventory.TabIndex = 2;
            // 
            // pnlInventoryOverviewSub
            // 
            pnlInventoryOverviewSub.BackColor = Color.FromArgb(6, 38, 75);
            pnlInventoryOverviewSub.BorderStyle = BorderStyle.FixedSingle;
            pnlInventoryOverviewSub.Controls.Add(picInventory);
            pnlInventoryOverviewSub.Controls.Add(lblInventoryOverview);
            pnlInventoryOverviewSub.Location = new Point(0, 0);
            pnlInventoryOverviewSub.Name = "pnlInventoryOverviewSub";
            pnlInventoryOverviewSub.Size = new Size(567, 42);
            pnlInventoryOverviewSub.TabIndex = 1;
            // 
            // picInventory
            // 
            picInventory.Location = new Point(12, 6);
            picInventory.Name = "picInventory";
            picInventory.Size = new Size(34, 30);
            picInventory.TabIndex = 1;
            picInventory.TabStop = false;
            // 
            // lblInventoryOverview
            // 
            lblInventoryOverview.AutoSize = true;
            lblInventoryOverview.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInventoryOverview.ForeColor = Color.White;
            lblInventoryOverview.Location = new Point(57, 10);
            lblInventoryOverview.Name = "lblInventoryOverview";
            lblInventoryOverview.Size = new Size(162, 21);
            lblInventoryOverview.TabIndex = 0;
            lblInventoryOverview.Text = "Inventory Overview";
            // 
            // pnlQuickActions
            // 
            pnlQuickActions.BorderStyle = BorderStyle.FixedSingle;
            pnlQuickActions.Controls.Add(pictureBox9);
            pnlQuickActions.Controls.Add(pictureBox8);
            pnlQuickActions.Controls.Add(pictureBox7);
            pnlQuickActions.Controls.Add(pictureBox6);
            pnlQuickActions.Controls.Add(btnViewReports);
            pnlQuickActions.Controls.Add(btnSearchInventory);
            pnlQuickActions.Controls.Add(btnEditProduct);
            pnlQuickActions.Controls.Add(btnAddProduct);
            pnlQuickActions.Controls.Add(pnlQuickActionsSub);
            pnlQuickActions.Location = new Point(584, 194);
            pnlQuickActions.Name = "pnlQuickActions";
            pnlQuickActions.Size = new Size(391, 205);
            pnlQuickActions.TabIndex = 9;
            // 
            // btnViewReports
            // 
            btnViewReports.BackColor = Color.White;
            btnViewReports.FlatStyle = FlatStyle.Flat;
            btnViewReports.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btnViewReports.ForeColor = Color.FromArgb(10, 39, 93);
            btnViewReports.Location = new Point(198, 125);
            btnViewReports.Name = "btnViewReports";
            btnViewReports.Size = new Size(181, 70);
            btnViewReports.TabIndex = 4;
            btnViewReports.Text = "\r\nView Reports";
            btnViewReports.UseVisualStyleBackColor = false;
            btnViewReports.Click += btnViewReports_Click;
            // 
            // btnSearchInventory
            // 
            btnSearchInventory.BackColor = Color.White;
            btnSearchInventory.FlatStyle = FlatStyle.Flat;
            btnSearchInventory.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btnSearchInventory.ForeColor = Color.FromArgb(10, 39, 93);
            btnSearchInventory.Location = new Point(198, 50);
            btnSearchInventory.Name = "btnSearchInventory";
            btnSearchInventory.Size = new Size(181, 69);
            btnSearchInventory.TabIndex = 3;
            btnSearchInventory.Text = "\r\nSearch Inventory";
            btnSearchInventory.UseVisualStyleBackColor = false;
            btnSearchInventory.Click += btnSearchInventory_Click;
            // 
            // btnEditProduct
            // 
            btnEditProduct.BackColor = Color.White;
            btnEditProduct.FlatStyle = FlatStyle.Flat;
            btnEditProduct.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btnEditProduct.ForeColor = Color.FromArgb(10, 39, 93);
            btnEditProduct.Location = new Point(10, 125);
            btnEditProduct.Name = "btnEditProduct";
            btnEditProduct.Size = new Size(182, 70);
            btnEditProduct.TabIndex = 2;
            btnEditProduct.Text = "\r\nEdit Product";
            btnEditProduct.UseVisualStyleBackColor = false;
            btnEditProduct.Click += btnEditProduct_Click;
            // 
            // btnAddProduct
            // 
            btnAddProduct.BackColor = Color.White;
            btnAddProduct.FlatStyle = FlatStyle.Flat;
            btnAddProduct.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btnAddProduct.ForeColor = Color.FromArgb(10, 39, 93);
            btnAddProduct.Location = new Point(11, 50);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(181, 69);
            btnAddProduct.TabIndex = 1;
            btnAddProduct.Text = "\r\nAdd Product";
            btnAddProduct.UseVisualStyleBackColor = false;
            btnAddProduct.Click += btnAddProduct_Click;
            // 
            // pnlQuickActionsSub
            // 
            pnlQuickActionsSub.BackColor = Color.FromArgb(6, 38, 75);
            pnlQuickActionsSub.BorderStyle = BorderStyle.FixedSingle;
            pnlQuickActionsSub.Controls.Add(picActions);
            pnlQuickActionsSub.Controls.Add(lblQuickActions);
            pnlQuickActionsSub.Location = new Point(0, 0);
            pnlQuickActionsSub.Name = "pnlQuickActionsSub";
            pnlQuickActionsSub.Size = new Size(391, 42);
            pnlQuickActionsSub.TabIndex = 0;
            // 
            // picActions
            // 
            picActions.Location = new Point(15, 6);
            picActions.Name = "picActions";
            picActions.Size = new Size(34, 30);
            picActions.TabIndex = 1;
            picActions.TabStop = false;
            // 
            // lblQuickActions
            // 
            lblQuickActions.AutoSize = true;
            lblQuickActions.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuickActions.ForeColor = Color.White;
            lblQuickActions.Location = new Point(60, 10);
            lblQuickActions.Name = "lblQuickActions";
            lblQuickActions.Size = new Size(115, 21);
            lblQuickActions.TabIndex = 0;
            lblQuickActions.Text = "Quick Actions";
            // 
            // pnlRecentActivity
            // 
            pnlRecentActivity.BorderStyle = BorderStyle.FixedSingle;
            pnlRecentActivity.Controls.Add(panel6);
            pnlRecentActivity.Controls.Add(dgvRecentActivity);
            pnlRecentActivity.Location = new Point(8, 405);
            pnlRecentActivity.Name = "pnlRecentActivity";
            pnlRecentActivity.Size = new Size(967, 214);
            pnlRecentActivity.TabIndex = 10;
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(6, 38, 75);
            panel6.Controls.Add(btnViewAll);
            panel6.Controls.Add(pictureBox1);
            panel6.Controls.Add(lblbRecentActivity);
            panel6.Location = new Point(0, 0);
            panel6.Name = "panel6";
            panel6.Size = new Size(967, 44);
            panel6.TabIndex = 2;
            // 
            // btnViewAll
            // 
            btnViewAll.BackColor = Color.White;
            btnViewAll.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewAll.ForeColor = Color.FromArgb(0, 75, 190);
            btnViewAll.Location = new Point(843, 11);
            btnViewAll.Name = "btnViewAll";
            btnViewAll.Size = new Size(112, 23);
            btnViewAll.TabIndex = 2;
            btnViewAll.Text = "View All   -->";
            btnViewAll.UseVisualStyleBackColor = false;
            btnViewAll.Click += btnViewAll_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(10, 7);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(34, 30);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // lblbRecentActivity
            // 
            lblbRecentActivity.AutoSize = true;
            lblbRecentActivity.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblbRecentActivity.ForeColor = Color.White;
            lblbRecentActivity.Location = new Point(64, 11);
            lblbRecentActivity.Name = "lblbRecentActivity";
            lblbRecentActivity.Size = new Size(125, 21);
            lblbRecentActivity.TabIndex = 0;
            lblbRecentActivity.Text = "Recent Activity";
            // 
            // dgvRecentActivity
            // 
            dgvRecentActivity.AllowUserToAddRows = false;
            dgvRecentActivity.AllowUserToDeleteRows = false;
            dgvRecentActivity.BackgroundColor = Color.White;
            dgvRecentActivity.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecentActivity.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4 });
            dgvRecentActivity.Location = new Point(3, 49);
            dgvRecentActivity.Name = "dgvRecentActivity";
            dgvRecentActivity.ReadOnly = true;
            dgvRecentActivity.RowHeadersVisible = false;
            dgvRecentActivity.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecentActivity.Size = new Size(959, 159);
            dgvRecentActivity.TabIndex = 1;
            // 
            // Column1
            // 
            Column1.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column1.HeaderText = "Date & Time";
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column2.HeaderText = "Action";
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // Column3
            // 
            Column3.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column3.HeaderText = "Details";
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            // 
            // Column4
            // 
            Column4.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column4.HeaderText = "Performed By";
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            // 
            // picPageIcon
            // 
            picPageIcon.BackColor = Color.Transparent;
            picPageIcon.Image = Properties.Resources.image_removebg_preview__1_;
            picPageIcon.Location = new Point(6, 7);
            picPageIcon.Name = "picPageIcon";
            picPageIcon.Size = new Size(64, 64);
            picPageIcon.SizeMode = PictureBoxSizeMode.Zoom;
            picPageIcon.TabIndex = 4;
            picPageIcon.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = Properties.Resources.O3L53QbMUaqEe6s3iy5BuqEy1L46DytZKtucqEbKXfwEVZX0QPqaW0y7wrpiMMGUbflrOYDEV8KS_QtWRByOY_Wpyhii4WTbPhg_z1a79WqUIaUlbvPCKZDjRwqiE236hvtrNhPEZ0ifvhkQZd9W5sVcMhRLwGJhW0qbEbIJoonJrIS_b5WC0ZFF0cTclPw6;
            pictureBox2.Location = new Point(13, 19);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(50, 50);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 12;
            pictureBox2.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.Transparent;
            pictureBox4.Image = Properties.Resources.U4PBa6Apck09PUjDqghEfT4aBc2RHXycuscwvxPnjRa2eggbsXFL1ql8zc43coOOXRO__dx8SwOgexxviwPcqXx63qx9Du5UlIf6uHE9SSqFD81JWuAbkflBipRn8As2lraCYImn5__WF_W7e5teI_9iQKcQ9f48IdQ6rUL5mjz7pvzJh9lvlNYjs3oYx5pj;
            pictureBox4.Location = new Point(13, 21);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(50, 50);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 15;
            pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.Transparent;
            pictureBox3.Image = Properties.Resources._08zsf0_j21mhTSL6wjmBEZyqmaOh0JYcRIrbfiAM854kwCeEZIMyyLApI_Kav4QIiwOR4yyrSKfpUVKB6dc2_xaeRG1zijN_4fCFf6z07Dann4MU3sXAJNHzwes9Xab_P5XhxzTgFZLpeQEIfmNlIUbEcGgIt4b_1ec2Gv1oe85vIEkI09NCOifcFQ5oBUwU;
            pictureBox3.Location = new Point(13, 21);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(50, 50);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 14;
            pictureBox3.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.BackColor = Color.Transparent;
            pictureBox5.Image = Properties.Resources.image_removebg_preview__2_;
            pictureBox5.Location = new Point(12, 21);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(50, 50);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 15;
            pictureBox5.TabStop = false;
            // 
            // pictureBox6
            // 
            pictureBox6.BackColor = Color.Transparent;
            pictureBox6.Image = Properties.Resources.image_removebg_preview__3_;
            pictureBox6.Location = new Point(85, 55);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(30, 30);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 16;
            pictureBox6.TabStop = false;
            // 
            // pictureBox7
            // 
            pictureBox7.BackColor = Color.Transparent;
            pictureBox7.Image = Properties.Resources.image_removebg_preview__4_;
            pictureBox7.Location = new Point(268, 55);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(30, 30);
            pictureBox7.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox7.TabIndex = 17;
            pictureBox7.TabStop = false;
            // 
            // pictureBox8
            // 
            pictureBox8.BackColor = Color.Transparent;
            pictureBox8.Image = Properties.Resources.image_removebg_preview__5_;
            pictureBox8.Location = new Point(85, 130);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(30, 30);
            pictureBox8.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox8.TabIndex = 18;
            pictureBox8.TabStop = false;
            // 
            // pictureBox9
            // 
            pictureBox9.BackColor = Color.Transparent;
            pictureBox9.Image = Properties.Resources.image_removebg_preview__6_;
            pictureBox9.Location = new Point(268, 130);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(30, 30);
            pictureBox9.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox9.TabIndex = 19;
            pictureBox9.TabStop = false;
            // 
            // ManagerDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 253);
            Controls.Add(pnlRecentActivity);
            Controls.Add(pnlQuickActions);
            Controls.Add(pnlInventoryOverview);
            Controls.Add(panel5);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Margin = new Padding(2);
            Name = "ManagerDashboard";
            Size = new Size(984, 636);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            pnlInventoryOverview.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartInventory).EndInit();
            pnlInventoryOverviewSub.ResumeLayout(false);
            pnlInventoryOverviewSub.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picInventory).EndInit();
            pnlQuickActions.ResumeLayout(false);
            pnlQuickActionsSub.ResumeLayout(false);
            pnlQuickActionsSub.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picActions).EndInit();
            pnlRecentActivity.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRecentActivity).EndInit();
            ((System.ComponentModel.ISupportInitialize)picPageIcon).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Label lblSubTitle;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;
        private Panel panel5;
        private Label lblTotalProducts;
        private Label lblTotalStock;
        private Label lblLowStock;
        private Label lblTotalMovement;
        private Label lblNumProduct;
        private Label lblNumStocks;
        private Label lblNumLowStock;
        private Label lblNumMovement;
        private Panel pnlInventoryOverview;
        private Label lblInventoryOverview;
        private Panel pnlInventoryOverviewSub;
        private PictureBox picInventory;
        private Panel pnlQuickActions;
        private Panel pnlQuickActionsSub;
        private PictureBox picActions;
        private Label lblQuickActions;
        private Button btnViewReports;
        private Button btnSearchInventory;
        private Button btnEditProduct;
        private Button btnAddProduct;
        private Panel pnlRecentActivity;
        private Panel panel6;
        private PictureBox pictureBox1;
        private Label lblbRecentActivity;
        private DataGridView dgvRecentActivity;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private Button btnViewAll;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartInventory;
        private PictureBox picPageIcon;
        private PictureBox pictureBox2;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private PictureBox pictureBox5;
        private PictureBox pictureBox9;
        private PictureBox pictureBox8;
        private PictureBox pictureBox7;
        private PictureBox pictureBox6;
    }
}
