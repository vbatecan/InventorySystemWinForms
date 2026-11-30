using InventorySystem.Forms.Staff;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace InventorySystem.Forms.Manager
{
    public partial class StaffForm : Form
    {
        private readonly int _currentUserId;
        private readonly Login? login;
        private readonly Color activeNavColor;
        private readonly Color inactiveNavColor;
        private Button? currentButton;

        public StaffForm() : this(0)
        {
        }

        public StaffForm(int userId)
        {
            _currentUserId = userId;
            InitializeComponent();
            activeNavColor = btnDashboard.BackColor;
            inactiveNavColor = btnStockIn.BackColor;
        }

        public StaffForm(int userId, Login login) : this(userId)
        {
            this.login = login;
        }

        public int CurrentUserId => _currentUserId;

        private void LoadUserControl(UserControl control, Button button)
        {
            if (panelContainer.Controls.Count > 0) {
                panelContainer.Controls[0].Dispose();
            }
            panelContainer.AutoScrollMinSize = control.MinimumSize;
            panelContainer.Controls.Add(control);
            if (currentButton != null) {
                currentButton.BackColor = inactiveNavColor;
            }
            currentButton = button;
            button.BackColor = activeNavColor;
        }

        private void StaffForm_Load(object sender, EventArgs e)
        {
            LoadUserControl(new StaffDashboardControl(), btnDashboard);
        }
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            LoadUserControl(new StaffDashboardControl(), btnDashboard);
        }

        private void btnStockIn_Click(object sender, EventArgs e)
        {
            LoadUserControl(new StockInControl(_currentUserId), btnStockIn);
        }

        private void btnStockOut_Click(object sender, EventArgs e)
        {
            LoadUserControl(new StockOutControl(_currentUserId), btnStockOut);
        }

        private void btnStockHistory_Click(object sender, EventArgs e)
        {
            LoadUserControl(new StockHistoryControl(), btnStockHistory);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "Log out of Inventory System?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) {
                Close();
            }
        }

        private void StaffForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing) {
                login?.ShowAfterLogout();
            }
        }
    }
}
