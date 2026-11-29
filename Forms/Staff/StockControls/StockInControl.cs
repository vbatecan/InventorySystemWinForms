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

        // Loads only incoming movements (In / AdjustIn) from the database.
        // No client-side filtering needed — the query already restricts the rows.
        private void LoadStockInRecords() {
            try {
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
            } catch (Exception ex) {
                MessageBox.Show($"Could not load stock-in records: {ex.Message}", "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        // Resets all entry fields.
        // Uses SelectedIndex = -1 so the combo is cleared even when the list is empty.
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
            int? createdBy = (_currentUserId.HasValue && _currentUserId.Value > 0) ? _currentUserId.Value : null;

            try {
                _stockMovementService.StockIn(
                    productId,
                    quantity,
                    storageLocation,
                    referenceNo,
                    remarks,
                    createdBy
                );

                // Only clear and refresh after a confirmed successful save.
                LoadStockInRecords();
                ClearEntry();
                MessageBox.Show("Stock in recorded successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            } catch (Exception ex) {
                // Show the error but keep all entered values so the user can correct and retry.
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e) {
            ClearEntry();
        }

        private void StockInControl_Load(object sender, EventArgs e) {
            ImportProductsToProductSelection();
            LoadStockInRecords();
        }
    }
}
