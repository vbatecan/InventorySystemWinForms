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
    public partial class ManagerDashboard : UserControl
    {
        private readonly InventoryService inventoryService = new InventoryService();
        public event EventHandler? AddProduct;
        public event EventHandler? EditProduct;
        public event EventHandler? SearchInventory;
        public event EventHandler? ViewReports;
        public event EventHandler? ViewActivity;

        public ManagerDashboard()
        {
            InitializeComponent();
            lblLowStock.Text = $"Below {InventoryRow.LowStockLevel} Units";
        }

        private void btnAddProduct_Click(object sender, EventArgs e) { AddProduct?.Invoke(this, e); }
        private void btnEditProduct_Click(object sender, EventArgs e) { EditProduct?.Invoke(this, e); }
        private void btnSearchInventory_Click(object sender, EventArgs e) { SearchInventory?.Invoke(this, e); }
        private void btnViewReports_Click(object sender, EventArgs e) { ViewReports?.Invoke(this, e); }
        private void btnViewAll_Click(object sender, EventArgs e) { ViewActivity?.Invoke(this, e); }

        public void LoadDashboard()
        {
            List<InventoryRow> inventory = inventoryService.GetCurrentInventory();
            lblNumProduct.Text = inventory.Count.ToString();
            decimal totalStock = 0;
            int lowStockCount = 0;
            int movementCount = 0;
            Dictionary<string, decimal> categoryTotals = new Dictionary<string, decimal>();
            for (int i = 0; i < inventory.Count; i++) {
                InventoryRow product = inventory[i];
                totalStock = totalStock + product.CurrentStock;
                movementCount = movementCount + product.MovementCount;
                if (product.IsLowStock) {
                    lowStockCount++;
                }
                if (categoryTotals.ContainsKey(product.Category)) {
                    categoryTotals[product.Category] = categoryTotals[product.Category] + product.CurrentStock;
                }
                else {
                    categoryTotals.Add(product.Category, product.CurrentStock);
                }
            }
            lblNumStocks.Text = totalStock.ToString("0.###");
            lblNumLowStock.Text = lowStockCount.ToString();
            lblNumMovement.Text = movementCount.ToString();

            chartInventory.Series[0].Points.Clear();
            foreach (KeyValuePair<string, decimal> category in categoryTotals) {
                chartInventory.Series[0].Points.AddXY(category.Key, category.Value);
            }

            dgvRecentActivity.Rows.Clear();
            foreach (DataRow movement in inventoryService.GetActivity(10).Rows) {
                DateTime date = Convert.ToDateTime(movement["Date and Time"]);
                decimal quantity = Convert.ToDecimal(movement["Quantity"]);
                dgvRecentActivity.Rows.Add(date.ToString("g"), movement["Action"],
                    $"{movement["Product"]} ({quantity:0.###})", movement["Performed By"]);
            }
        }

    }
}
