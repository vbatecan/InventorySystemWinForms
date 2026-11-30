using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using InventorySystem.Models;
using InventorySystem.Services;

namespace InventorySystem.Forms.Manager
{
    public partial class InventoryMonitoring : UserControl
    {
        private readonly InventoryService inventoryService = new InventoryService();
        private List<InventoryRow> inventory = new List<InventoryRow>();

        public InventoryMonitoring()
        {
            InitializeComponent();
            lblLowStockTitle.Text = $"Below {InventoryRow.LowStockLevel} Units";
        }

        public void FocusSearch()
        {
            txtSearchProduct.Focus();
        }

        public void LoadInventory()
        {
            int categoryId = cmbCategory.SelectedValue as int? ?? 0;
            ManagerLookups.Bind(cmbCategory, ManagerLookups.Categories(true));
            cmbCategory.SelectedValue = categoryId;
            if (cmbCategory.SelectedIndex < 0) {
                cmbCategory.SelectedValue = 0;
            }

            inventory = inventoryService.GetCurrentInventory();
            lblTotalProductsCount.Text = inventory.Count.ToString();
            int inStockCount = 0;
            int lowStockCount = 0;
            int outOfStockCount = 0;
            for (int i = 0; i < inventory.Count; i++) {
                InventoryRow product = inventory[i];
                if (product.Status == "In Stock") {
                    inStockCount++;
                }
                if (product.IsLowStock) {
                    lowStockCount++;
                }
                if (product.CurrentStock <= 0) {
                    outOfStockCount++;
                }
            }
            lblInStockCount.Text = inStockCount.ToString();
            lblLowStockCount.Text = lowStockCount.ToString();
            lblOutOfStockCount.Text = outOfStockCount.ToString();
            ShowInventory();
            LoadTrend();
            ShowAlerts(GetAlerts(4));
        }

        private void ShowInventory()
        {
            int categoryId = cmbCategory.SelectedValue as int? ?? 0;
            string status = cmbStockStatus.Text;
            string search = txtSearchProduct.Text.Trim();
            dgvInventory.Rows.Clear();
            foreach (InventoryRow product in inventory) {
                if (categoryId != 0 && product.CategoryId != categoryId) {
                    continue;
                }
                if (status != "All Statuses" && product.Status != status) {
                    continue;
                }
                if (!product.Sku.Contains(search, StringComparison.OrdinalIgnoreCase) &&
                    !product.ProductName.Contains(search, StringComparison.OrdinalIgnoreCase)) {
                    continue;
                }
                dgvInventory.Rows.Add(product.Sku, product.ProductName, product.Category, product.CurrentStock,
                    product.ReorderLevel, product.Status, product.LastMovement?.ToString("g") ?? "");
            }
        }

        private void LoadTrend()
        {
            DateTime today = DateTime.Today;
            DateTime start = today.AddDays(-6);
            DataTable movements = inventoryService.GetDailyMovements(start, today.AddDays(1));
            chartStockTrend.Series[0].Points.Clear();
            chartStockTrend.Series[1].Points.Clear();
            int index = 0;
            for (DateTime date = start; date <= today; date = date.AddDays(1)) {
                decimal stockIn = 0;
                decimal stockOut = 0;
                if (index < movements.Rows.Count && Convert.ToDateTime(movements.Rows[index]["MovementDate"]).Date == date) {
                    stockIn = Convert.ToDecimal(movements.Rows[index]["StockIn"]);
                    stockOut = Convert.ToDecimal(movements.Rows[index]["StockOut"]);
                    index++;
                }
                chartStockTrend.Series[0].Points.AddXY(date.ToString("MMM d"), stockIn);
                chartStockTrend.Series[1].Points.AddXY(date.ToString("MMM d"), stockOut);
            }
        }

        private DataTable GetAlerts(int activityLimit = 0)
        {
            DataTable alerts = new DataTable();
            alerts.Columns.Add("Notification");
            alerts.Columns.Add("Date and Time");
            foreach (InventoryRow product in inventory) {
                if (product.IsLowStock) {
                    alerts.Rows.Add($"{product.ProductName} ({product.Sku}) - {product.Status}, {product.CurrentStock:0.###} remaining",
                        product.LastMovement?.ToString("g") ?? "");
                }
            }
            foreach (DataRow movement in inventoryService.GetActivity(activityLimit).Rows) {
                decimal quantity = Convert.ToDecimal(movement["Quantity"]);
                DateTime date = Convert.ToDateTime(movement["Date and Time"]);
                alerts.Rows.Add($"{movement["Action"]}: {movement["Product"]} ({quantity:0.###})", date.ToString("g"));
            }
            return alerts;
        }

        private void ShowAlerts(DataTable alerts)
        {
            Panel[] panels = { pnlAlert1, pnlAlert2, pnlAlert3, pnlAlert4 };
            Label[] messages = { lblAlert1, lblAlert2, lblAlert3, lblAlert4 };
            Label[] times = { lblAlertTime1, lblAlertTime2, label2, lblAlertTime4 };
            for (int index = 0; index < panels.Length; index++) {
                panels[index].Visible = index < alerts.Rows.Count;
                if (index < alerts.Rows.Count) {
                    messages[index].Text = Convert.ToString(alerts.Rows[index]["Notification"]);
                    times[index].Text = Convert.ToString(alerts.Rows[index]["Date and Time"]);
                }
            }
            if (alerts.Rows.Count == 0) {
                pnlAlert1.Visible = true;
                lblAlert1.Text = "No alerts or recent movements.";
                lblAlertTime1.Text = "";
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try {
                LoadInventory();
            }
            catch (Exception ex) {
                MessageBox.Show(this, "Could not refresh inventory. " + ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ShowInventory();
        }

        private void filter_SelectionChangeCommitted(object sender, EventArgs e)
        {
            ShowInventory();
        }

        private void btnViewAllNotifications_Click(object sender, EventArgs e)
        {
            try {
                using ManagerActivityDialog dialog = new ManagerActivityDialog("Inventory Notifications", GetAlerts(), true);
                dialog.ShowDialog(this);
            }
            catch (Exception ex) {
                MessageBox.Show(this, "Could not load notifications. " + ex.Message);
            }
        }
    }
}
