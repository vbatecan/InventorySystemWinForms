namespace InventorySystem.Forms.Manager {
    partial class ManagerActivityDialog {
        private Panel pnlDialogHeader;
        private Label lblDialogTitle;
        private Panel pnlBody;
        private DataGridView dgvActivity;
        private DataGridViewTextBoxColumn colTime;
        private DataGridViewTextBoxColumn colAction;
        private DataGridViewTextBoxColumn colProduct;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colUser;
        private DataGridViewTextBoxColumn colNotification;
        private Panel pnlFooter;
        private Button btnClose;

        private void InitializeComponent()
        {
            pnlDialogHeader = new Panel();
            lblDialogTitle = new Label();
            pnlBody = new Panel();
            dgvActivity = new DataGridView();
            colTime = new DataGridViewTextBoxColumn();
            colAction = new DataGridViewTextBoxColumn();
            colProduct = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colUser = new DataGridViewTextBoxColumn();
            colNotification = new DataGridViewTextBoxColumn();
            pnlFooter = new Panel();
            btnClose = new Button();

            SuspendLayout();
            pnlDialogHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize) dgvActivity).BeginInit();

            pnlDialogHeader.Name = "pnlDialogHeader";
            pnlDialogHeader.Dock = DockStyle.Top;
            pnlDialogHeader.Height = 45;
            pnlDialogHeader.BackColor = Color.FromArgb(142, 21, 35);

            lblDialogTitle.Name = "lblDialogTitle";
            lblDialogTitle.Text = "Stock Movement Activity";
            lblDialogTitle.AutoSize = true;
            lblDialogTitle.ForeColor = Color.White;
            lblDialogTitle.Location = new Point(15, 7);
            lblDialogTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);

            pnlBody.Name = "pnlBody";
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Padding = new Padding(20, 16, 20, 0);
            pnlBody.BackColor = Color.FromArgb(255, 248, 246);

            dgvActivity.Name = "dgvActivity";
            dgvActivity.AllowUserToAddRows = false;
            dgvActivity.AllowUserToDeleteRows = false;
            dgvActivity.AllowUserToResizeRows = false;
            dgvActivity.AutoGenerateColumns = false;
            dgvActivity.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvActivity.BackgroundColor = Color.White;
            dgvActivity.GridColor = Color.FromArgb(221, 171, 161);
            dgvActivity.BorderStyle = BorderStyle.None;
            dgvActivity.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvActivity.ColumnHeadersHeight = 36;
            dgvActivity.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvActivity.EnableHeadersVisualStyles = false;
            dgvActivity.MultiSelect = false;
            dgvActivity.ReadOnly = true;
            dgvActivity.RowHeadersVisible = false;
            dgvActivity.RowTemplate.Height = 30;
            dgvActivity.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvActivity.Dock = DockStyle.Fill;
            dgvActivity.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(250, 224, 220);
            dgvActivity.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(52, 30, 31);
            dgvActivity.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 224, 220);
            dgvActivity.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(52, 30, 31);
            dgvActivity.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvActivity.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvActivity.DefaultCellStyle.ForeColor = Color.FromArgb(52, 30, 31);
            dgvActivity.DefaultCellStyle.BackColor = Color.White;
            dgvActivity.DefaultCellStyle.SelectionBackColor = Color.FromArgb(142, 21, 35);
            dgvActivity.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvActivity.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 248, 246);
            dgvActivity.DefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular);

            colTime.Name = "colTime";
            colTime.HeaderText = "Date and time";
            colTime.FillWeight = 110F;
            colTime.MinimumWidth = 54;
            colTime.ReadOnly = true;
            colTime.DataPropertyName = "Date and Time";
            colTime.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";

            colAction.Name = "colAction";
            colAction.HeaderText = "Action";
            colAction.FillWeight = 77F;
            colAction.MinimumWidth = 54;
            colAction.ReadOnly = true;
            colAction.DataPropertyName = "Action";

            colProduct.Name = "colProduct";
            colProduct.HeaderText = "Product";
            colProduct.FillWeight = 155F;
            colProduct.MinimumWidth = 54;
            colProduct.ReadOnly = true;
            colProduct.DataPropertyName = "Product";

            colQuantity.Name = "colQuantity";
            colQuantity.HeaderText = "Quantity";
            colQuantity.FillWeight = 62F;
            colQuantity.MinimumWidth = 54;
            colQuantity.ReadOnly = true;
            colQuantity.DataPropertyName = "Quantity";
            colQuantity.DefaultCellStyle.Format = "0.###";
            colQuantity.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            colUser.Name = "colUser";
            colUser.HeaderText = "Performed by";
            colUser.FillWeight = 154F;
            colUser.MinimumWidth = 54;
            colUser.ReadOnly = true;
            colUser.DataPropertyName = "Performed By";

            colNotification.Name = "colNotification";
            colNotification.HeaderText = "Notification";
            colNotification.FillWeight = 270F;
            colNotification.MinimumWidth = 54;
            colNotification.ReadOnly = true;
            colNotification.DataPropertyName = "Notification";
            colNotification.Visible = false;

            pnlFooter.Name = "pnlFooter";
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Height = 67;
            pnlFooter.Size = new Size(860, 67);
            pnlFooter.BackColor = Color.FromArgb(255, 248, 246);

            btnClose.Name = "btnClose";
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 1;
            btnClose.FlatAppearance.BorderColor = Color.FromArgb(221, 171, 161);
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 224, 220);
            btnClose.BackColor = Color.White;
            btnClose.ForeColor = Color.FromArgb(142, 21, 35);
            btnClose.Cursor = Cursors.Hand;
            btnClose.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnClose.Location = new Point(736, 14);
            btnClose.Size = new Size(104, 35);
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.DialogResult = DialogResult.Cancel;

            pnlDialogHeader.Controls.Add(lblDialogTitle);
            dgvActivity.Columns.AddRange(new DataGridViewColumn[] { colTime, colAction, colProduct, colQuantity, colUser, colNotification });
            pnlBody.Controls.Add(dgvActivity);
            pnlFooter.Controls.Add(btnClose);
            Controls.Add(pnlBody);
            Controls.Add(pnlFooter);
            Controls.Add(pnlDialogHeader);

            CancelButton = btnClose;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 246);
            ClientSize = new Size(860, 500);
            MinimumSize = new Size(620, 360);
            Name = "ManagerActivityDialog";
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            Text = "Stock Movement Activity";
            ((System.ComponentModel.ISupportInitialize) dgvActivity).EndInit();
            pnlFooter.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            pnlDialogHeader.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
