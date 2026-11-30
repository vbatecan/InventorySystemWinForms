namespace InventorySystem.Forms.Manager {
    partial class ManagerActivityDialog {
        private DataGridView dgvActivity;
        private Button btnClose;
        private DataGridViewTextBoxColumn colTime;
        private DataGridViewTextBoxColumn colAction;
        private DataGridViewTextBoxColumn colProduct;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colUser;
        private DataGridViewTextBoxColumn colNotification;

        private void InitializeComponent()
        {
            dgvActivity = new DataGridView();
            btnClose = new Button();
            colTime = new DataGridViewTextBoxColumn();
            colAction = new DataGridViewTextBoxColumn();
            colProduct = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colUser = new DataGridViewTextBoxColumn();
            colNotification = new DataGridViewTextBoxColumn();
            SuspendLayout();

            dgvActivity.Dock = DockStyle.Fill;
            dgvActivity.ReadOnly = true;
            dgvActivity.AllowUserToAddRows = false;
            dgvActivity.AllowUserToDeleteRows = false;
            dgvActivity.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvActivity.Name = "dgvActivity";
            dgvActivity.AutoGenerateColumns = false;
            dgvActivity.Columns.AddRange(new DataGridViewColumn[] { colTime, colAction, colProduct, colQuantity, colUser, colNotification });

            colTime.Name = "colTime";
            colTime.HeaderText = "Date and Time";
            colTime.DataPropertyName = "Date and Time";
            colAction.Name = "colAction";
            colAction.HeaderText = "Action";
            colAction.DataPropertyName = "Action";
            colProduct.Name = "colProduct";
            colProduct.HeaderText = "Product";
            colProduct.DataPropertyName = "Product";
            colQuantity.Name = "colQuantity";
            colQuantity.HeaderText = "Quantity";
            colQuantity.DataPropertyName = "Quantity";
            colUser.Name = "colUser";
            colUser.HeaderText = "Performed By";
            colUser.DataPropertyName = "Performed By";
            colNotification.Name = "colNotification";
            colNotification.HeaderText = "Notification";
            colNotification.DataPropertyName = "Notification";

            btnClose.Dock = DockStyle.Bottom;
            btnClose.Height = 35;
            btnClose.Text = "Close";
            btnClose.DialogResult = DialogResult.Cancel;

            ClientSize = new Size(860, 460);
            Controls.Add(dgvActivity);
            Controls.Add(btnClose);
            CancelButton = btnClose;
            StartPosition = FormStartPosition.CenterParent;
            ResumeLayout(false);
        }
    }
}
