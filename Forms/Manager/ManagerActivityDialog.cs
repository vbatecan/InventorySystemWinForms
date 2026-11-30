using System.Data;

namespace InventorySystem.Forms.Manager {
    public partial class ManagerActivityDialog : Form {
        public ManagerActivityDialog()
        {
            InitializeComponent();
        }

        public ManagerActivityDialog(string title, DataTable rows, bool showNotifications = false) : this()
        {
            Text = title;
            lblDialogTitle.Text = title;
            colNotification.Visible = showNotifications;
            colAction.Visible = !showNotifications;
            colProduct.Visible = !showNotifications;
            colQuantity.Visible = !showNotifications;
            colUser.Visible = !showNotifications;
            dgvActivity.DataSource = rows;
        }
    }
}
