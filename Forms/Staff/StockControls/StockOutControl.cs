using InventorySystem.Exceptions;
using InventorySystem.Models;
using InventorySystem.Services;
using MySql.Data.MySqlClient;

namespace InventorySystem.Forms.Staff {
    public partial class StockOutControl : UserControl {

        private readonly ProductService _productService = new ProductService();
        private readonly StockMovementService _stockMovementService = new StockMovementService();

        public StockOutControl()
        {
            InitializeComponent();
        }

        private void LoadRecords()
        {
            var stockOutRecords = _stockMovementService.GetOutgoingMovements();
            dgvStockOutLog.Rows.Clear();
            foreach (var movement in stockOutRecords) {
                dgvStockOutLog.Rows.Add(
                    movement.MovementId,
                    movement.ProductId,
                    movement.MovementType.ToString(),
                    movement.Quantity,
                    movement.StorageLocation ?? string.Empty,
                    movement.ReferenceNo ?? string.Empty,
                    movement.Remarks ?? string.Empty
                );
            }
        }

        private void LoadComboBox()
        {
            var products = _productService.All();
            cmbStockOutProducts.Items.Clear();
            cmbStockOutProducts.Items.AddRange([.. products]);
        }

        private void btnStockOutClear_Click(object sender, EventArgs e)
        {
            ClearEntry();
        }

        private void ClearEntry()
        {
            cmbStockOutProducts.SelectedIndex = -1;
            NumStockOutQuantity.Value = NumStockOutQuantity.Minimum;
            txtStockOutLocation.Clear();
            txtStockOutRefNo.Clear();
            rtxtStockOutRemarks.Clear();
        }

        private void btnSaveStockOut_Click(object sender, EventArgs e)
        {
            if (cmbStockOutProducts.SelectedItem is not Product selectedProduct) {
                MessageBox.Show(this, "Please select a product.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (NumStockOutQuantity.Value <= 0) {
                MessageBox.Show(this, "Quantity must be greater than zero.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try {
                _stockMovementService.StockOut(
                    selectedProduct.ProductId,
                    NumStockOutQuantity.Value,
                    string.IsNullOrWhiteSpace(txtStockOutLocation.Text) ? null : txtStockOutLocation.Text.Trim(),
                    string.IsNullOrWhiteSpace(txtStockOutRefNo.Text) ? null : txtStockOutRefNo.Text.Trim(),
                    string.IsNullOrWhiteSpace(rtxtStockOutRemarks.Text) ? null : rtxtStockOutRemarks.Text.Trim()
                );
            }
            catch (OperationFailedException error) {
                MessageBox.Show(this, error.Message, "Stock Out Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (MySqlException error) {
                MessageBox.Show(this, $"Could not save stock out.\n\n{error.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ClearEntry();
            try {
                LoadRecords();
                MessageBox.Show(this, "Stock out recorded successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (MySqlException error) {
                MessageBox.Show(
                    this,
                    $"Stock out was saved, but the records could not be refreshed. Reopen Stock Out to reload them.\n\n{error.Message}",
                    "Stock Out Saved",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void StockOutControl_Load(object sender, EventArgs e)
        {
            try {
                LoadRecords();
                LoadComboBox();
            }
            catch (MySqlException error) {
                MessageBox.Show(
                    this,
                    $"Could not load stock out data.\n\n{error.Message}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
