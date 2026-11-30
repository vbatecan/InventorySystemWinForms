using InventorySystem.Models;
using InventorySystem.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace InventorySystem.Forms.Staff
{
    public partial class StockInControl : UserControl {

        private readonly StockMovementService _stockMovementService = new StockMovementService();
        private readonly ProductService _productService = new ProductService();
        private readonly int? _currentUserId;

        public StockInControl() : this(null) {
        }

        public StockInControl(int? currentUserId) {
            _currentUserId = currentUserId;
            InitializeComponent();
        }

        private void LoadStockInRecords() {
            List<StockMovement> stockMovements = _stockMovementService.GetIncomingMovements();
            dgvStockInLog.Rows.Clear();

            for (int i = 0; i < stockMovements.Count; i++) {
                StockMovement m = stockMovements[i];
                dgvStockInLog.Rows.Add(
                    m.MovementId,
                    m.ProductId,
                    m.MovementType.ToString(),
                    m.Quantity,
                    m.StorageLocation,
                    m.ReferenceNo,
                    m.Remarks);
            }
        }

        private void ImportProductsToProductSelection() {
            try {
                List<Product> products = _productService.All();
                cmbProducts.DataSource = null;
                cmbProducts.DisplayMember = "ProductName";
                cmbProducts.ValueMember = "ProductId";
                cmbProducts.DataSource = products;
                cmbProducts.SelectedIndex = -1;
            } catch (Exception ex) {
                MessageBox.Show($"Could not load products: {ex.Message}", "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ClearEntry() {
            NumQuantity.Value = NumQuantity.Minimum;
            txtLocation.Clear();
            txtRefNo.Clear();
            rtxtRemarks.Clear();
            cmbProducts.SelectedIndex = -1;
        }

        private void btnSaveStock_Click(object sender, EventArgs e) {
            if (cmbProducts.SelectedIndex == -1 || cmbProducts.SelectedValue == null) {
                MessageBox.Show("Please select a product.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            long productId = Convert.ToInt64(cmbProducts.SelectedValue);
            decimal quantity = NumQuantity.Value;
            string storageLocation = txtLocation.Text;
            string referenceNo = txtRefNo.Text;
            string remarks = rtxtRemarks.Text;
            int? createdBy = null;
            if (_currentUserId.HasValue && _currentUserId.Value > 0) {
                createdBy = _currentUserId.Value;
            }

            try {
                string? error = _stockMovementService.StockIn(
                    productId,
                    quantity,
                    storageLocation,
                    referenceNo,
                    remarks,
                    createdBy
                );

                if (error != null) {
                    MessageBox.Show(error, "Stock In Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            } catch (Exception ex) {
                MessageBox.Show($"Could not save stock in.\n\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ClearEntry();
            try {
                LoadStockInRecords();
                MessageBox.Show("Stock in recorded successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            } catch (Exception ex) {
                MessageBox.Show($"Stock in was saved, but the records could not be refreshed. Reopen Stock In to reload them.\n\n{ex.Message}", "Stock In Saved", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClear_Click(object sender, EventArgs e) {
            ClearEntry();
        }

        private void StockInControl_Load(object sender, EventArgs e) {
            ImportProductsToProductSelection();
            try {
                LoadStockInRecords();
            } catch (Exception ex) {
                MessageBox.Show($"Could not load stock-in records: {ex.Message}", "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
