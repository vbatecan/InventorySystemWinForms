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
            lblNumStocks.Text = inventory.Sum(product => product.CurrentStock).ToString("0.###");
            lblNumLowStock.Text = inventory.Count(product => product.IsLowStock).ToString();
            lblNumMovement.Text = inventory.Sum(product => product.MovementCount).ToString();

            chartInventory.Series[0].Points.Clear();
            foreach (var category in inventory.GroupBy(product => product.Category)) {
                chartInventory.Series[0].Points.AddXY(category.Key, category.Sum(product => product.CurrentStock));
            }

            dgvRecentActivity.Rows.Clear();
            foreach (DataRow movement in inventoryService.GetActivity(10).Rows) {
                DateTime date = Convert.ToDateTime(movement["Date and Time"]);
                decimal quantity = Convert.ToDecimal(movement["Quantity"]);
                dgvRecentActivity.Rows.Add(date.ToString("g"), movement["Action"],
                    $"{movement["Product"]} ({quantity:0.###})", movement["Performed By"]);
            }
        }

        private void lblTotalProducts_Click(object sender, EventArgs e)
        {

        }

        private void fill(object sender, EventArgs e)
        {

        }
    }
}
