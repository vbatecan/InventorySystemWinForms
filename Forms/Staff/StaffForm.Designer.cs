namespace InventorySystem.Forms.Manager {
    partial class StaffForm {
        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private Button btnLogout;
        private Panel pnlSideBar;
        private Label lblMenuSection;
        private Button btnDashboard;
        private Button btnStockIn;
        private Button btnStockOut;
        private Button btnStockHistory;
        private Panel panelContainer;

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblHeaderTitle = new Label();
            btnLogout = new Button();
            pnlSideBar = new Panel();
            lblMenuSection = new Label();
            btnDashboard = new Button();
            btnStockIn = new Button();
            btnStockOut = new Button();
            btnStockHistory = new Button();
            panelContainer = new Panel();

            SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlSideBar.SuspendLayout();
            panelContainer.SuspendLayout();

            pnlHeader.Name = "pnlHeader";
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 45;
            pnlHeader.BackColor = Color.FromArgb(142, 21, 35);
            pnlHeader.Size = new Size(1264, 45);

            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Text = "Staff";
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.ForeColor = Color.White;
            lblHeaderTitle.Location = new Point(12, 7);
            lblHeaderTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);

            btnLogout.Name = "btnLogout";
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.BorderColor = Color.FromArgb(172, 55, 34);
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(115, 35, 29);
            btnLogout.BackColor = Color.FromArgb(172, 55, 34);
            btnLogout.ForeColor = Color.White;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnLogout.Location = new Point(1171, 9);
            btnLogout.Size = new Size(80, 27);
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.TabIndex = 0;

            pnlSideBar.Name = "pnlSideBar";
            pnlSideBar.Dock = DockStyle.Left;
            pnlSideBar.Width = 260;
            pnlSideBar.BackColor = Color.FromArgb(142, 21, 35);

            lblMenuSection.Name = "lblMenuSection";
            lblMenuSection.Text = "STOCK OPERATIONS";
            lblMenuSection.AutoSize = true;
            lblMenuSection.ForeColor = Color.FromArgb(243, 182, 182);
            lblMenuSection.Location = new Point(20, 28);
            lblMenuSection.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            btnDashboard.Name = "btnDashboard";
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatAppearance.BorderColor = Color.FromArgb(166, 55, 37);
            btnDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(166, 55, 37);
            btnDashboard.BackColor = Color.FromArgb(166, 55, 37);
            btnDashboard.ForeColor = Color.WhiteSmoke;
            btnDashboard.Cursor = Cursors.Hand;
            btnDashboard.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnDashboard.Location = new Point(0, 56);
            btnDashboard.Size = new Size(260, 44);
            btnDashboard.Padding = new Padding(20, 0, 0, 0);
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.TabIndex = 1;

            btnStockIn.Name = "btnStockIn";
            btnStockIn.Text = "Stock In";
            btnStockIn.UseVisualStyleBackColor = false;
            btnStockIn.FlatStyle = FlatStyle.Flat;
            btnStockIn.FlatAppearance.BorderSize = 0;
            btnStockIn.FlatAppearance.BorderColor = Color.FromArgb(142, 21, 35);
            btnStockIn.FlatAppearance.MouseOverBackColor = Color.FromArgb(166, 55, 37);
            btnStockIn.BackColor = Color.FromArgb(142, 21, 35);
            btnStockIn.ForeColor = Color.WhiteSmoke;
            btnStockIn.Cursor = Cursors.Hand;
            btnStockIn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnStockIn.Location = new Point(0, 106);
            btnStockIn.Size = new Size(260, 44);
            btnStockIn.Padding = new Padding(20, 0, 0, 0);
            btnStockIn.TextAlign = ContentAlignment.MiddleLeft;
            btnStockIn.TabIndex = 2;

            btnStockOut.Name = "btnStockOut";
            btnStockOut.Text = "Stock Out";
            btnStockOut.UseVisualStyleBackColor = false;
            btnStockOut.FlatStyle = FlatStyle.Flat;
            btnStockOut.FlatAppearance.BorderSize = 0;
            btnStockOut.FlatAppearance.BorderColor = Color.FromArgb(142, 21, 35);
            btnStockOut.FlatAppearance.MouseOverBackColor = Color.FromArgb(166, 55, 37);
            btnStockOut.BackColor = Color.FromArgb(142, 21, 35);
            btnStockOut.ForeColor = Color.WhiteSmoke;
            btnStockOut.Cursor = Cursors.Hand;
            btnStockOut.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnStockOut.Location = new Point(0, 156);
            btnStockOut.Size = new Size(260, 44);
            btnStockOut.Padding = new Padding(20, 0, 0, 0);
            btnStockOut.TextAlign = ContentAlignment.MiddleLeft;
            btnStockOut.TabIndex = 3;

            btnStockHistory.Name = "btnStockHistory";
            btnStockHistory.Text = "Stock History";
            btnStockHistory.UseVisualStyleBackColor = false;
            btnStockHistory.FlatStyle = FlatStyle.Flat;
            btnStockHistory.FlatAppearance.BorderSize = 0;
            btnStockHistory.FlatAppearance.BorderColor = Color.FromArgb(142, 21, 35);
            btnStockHistory.FlatAppearance.MouseOverBackColor = Color.FromArgb(166, 55, 37);
            btnStockHistory.BackColor = Color.FromArgb(142, 21, 35);
            btnStockHistory.ForeColor = Color.WhiteSmoke;
            btnStockHistory.Cursor = Cursors.Hand;
            btnStockHistory.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnStockHistory.Location = new Point(0, 206);
            btnStockHistory.Size = new Size(260, 44);
            btnStockHistory.Padding = new Padding(20, 0, 0, 0);
            btnStockHistory.TextAlign = ContentAlignment.MiddleLeft;
            btnStockHistory.TabIndex = 4;

            panelContainer.Name = "panelContainer";
            panelContainer.Dock = DockStyle.Fill;
            panelContainer.AutoScroll = true;
            panelContainer.AutoScrollMinSize = new Size(820, 560);
            panelContainer.BackColor = Color.FromArgb(255, 248, 246);

            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Controls.Add(btnLogout);
            btnLogout.Click += btnLogout_Click;
            pnlSideBar.Controls.Add(lblMenuSection);
            pnlSideBar.Controls.Add(btnDashboard);
            btnDashboard.Click += btnDashboard_Click;
            pnlSideBar.Controls.Add(btnStockIn);
            btnStockIn.Click += btnStockIn_Click;
            pnlSideBar.Controls.Add(btnStockOut);
            btnStockOut.Click += btnStockOut_Click;
            pnlSideBar.Controls.Add(btnStockHistory);
            btnStockHistory.Click += btnStockHistory_Click;
            Controls.Add(panelContainer);
            Controls.Add(pnlSideBar);
            Controls.Add(pnlHeader);

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 246);
            ClientSize = new Size(1264, 681);
            MinimumSize = new Size(1120, 620);
            Name = "StaffForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Inventory System - Staff";
            Load += StaffForm_Load;
            FormClosed += StaffForm_FormClosed;
            panelContainer.ResumeLayout(false);
            pnlSideBar.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
