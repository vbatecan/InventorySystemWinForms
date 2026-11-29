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

        private void LoadStockOutRecords()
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

            _stockMovementService.StockOut(
                selectedProduct.ProductId,
                NumStockOutQuantity.Value,
                txtStockOutLocation.Text.Trim(),
                txtStockOutRefNo.Text.Trim(),
                rtxtStockOutRemarks.Text.Trim()
            );

            ClearEntry();
            try {
                LoadStockOutRecords();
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
            LoadStockOutRecords();
            LoadComboBox();
        }
    }
}