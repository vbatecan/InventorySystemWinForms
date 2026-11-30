using InventorySystem.Services;

namespace InventorySystem.Forms.Staff {
    public partial class StockOutControl : UserControl {

        private readonly ProductService _productService = new ProductService();
        private readonly StockMovementService _stockMovementService = new StockMovementService();
        private readonly int? _currentUserId;

        public StockOutControl() : this(null)
        {
        }

        public StockOutControl(int? currentUserId)
        {
            _currentUserId = currentUserId;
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
            cmbStockOutProducts.DataSource = null;
            cmbStockOutProducts.DisplayMember = "ProductName";
            cmbStockOutProducts.ValueMember = "ProductId";
            cmbStockOutProducts.DataSource = products;
            cmbStockOutProducts.SelectedIndex = -1;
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
            if (cmbStockOutProducts.SelectedIndex == -1 || cmbStockOutProducts.SelectedValue == null) {
                MessageBox.Show(this, "Please select a product.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (NumStockOutQuantity.Value <= 0) {
                MessageBox.Show(this, "Quantity must be greater than zero.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            long productId = Convert.ToInt64(cmbStockOutProducts.SelectedValue);
            int? createdBy = null;
            if (_currentUserId.HasValue && _currentUserId.Value > 0) {
                createdBy = _currentUserId.Value;
            }

            try {
                string? error = _stockMovementService.StockOut(
                    productId,
                    NumStockOutQuantity.Value,
                    txtStockOutLocation.Text.Trim(),
                    txtStockOutRefNo.Text.Trim(),
                    rtxtStockOutRemarks.Text.Trim(),
                    createdBy
                );
                if (error != null) {
                    MessageBox.Show(this, error, "Stock Out Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            catch (Exception error) {
                MessageBox.Show(this, $"Could not save stock out.\n\n{error.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ClearEntry();
            try {
                LoadRecords();
                MessageBox.Show(this, "Stock out recorded successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception error) {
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
            catch (Exception error) {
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
