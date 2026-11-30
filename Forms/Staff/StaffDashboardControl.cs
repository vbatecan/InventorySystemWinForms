using InventorySystem.Exceptions;
using InventorySystem.Models;
using InventorySystem.Services;

namespace InventorySystem.Forms.Staff {
    public partial class StaffDashboardControl : UserControl {

        private readonly ProductService ProductService = new();
        private readonly StockService StockService = new();
        private readonly StockMovementService StockMovementService = new();
        private readonly CategoryService CategoryService = new();

        public StaffDashboardControl()
        {
            InitializeComponent();
        }

        private void LoadKpis()
        {
            try {
                // Total products
                int rowCount = ProductService.Count();
                lblTotalProducts.Text = rowCount.ToString();

                // Low stock products
                lblLowStock.Text = StockService.CountLowStock().ToString();

                // Today's transactions: from start of today to start of tomorrow
                DateTime startOfToday = DateTime.Today;
                DateTime startOfTomorrow = DateTime.Today.AddDays(1);
                lblTransactions.Text = StockMovementService.CountByCreatedAtRange(startOfToday, startOfTomorrow).ToString();
            }
            catch (Exception ex) {
                MessageBox.Show($"Could not load KPI totals: {ex.Message}", "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadRecentTransactions()
        {
            try {
                List<StockMovement> movements = StockMovementService.All();

                // Clear existing rows before loading to prevent duplicate rows on refresh
                dgvTransactions.Rows.Clear();
                for (int i = 0; i < movements.Count; i++) {
                    StockMovement movement = movements[i];
                    dgvTransactions.Rows.Add(
                        movement.ProductId,
                        movement.MovementType.ToString(),
                        movement.Quantity,
                        movement.StorageLocation ?? string.Empty,
                        movement.ReferenceNo ?? string.Empty,
                        movement.CreatedBy.HasValue ? movement.CreatedBy.Value.ToString() : string.Empty
                    );
                }
            }
            catch (Exception ex) {
                MessageBox.Show($"Could not load transactions: {ex.Message}", "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void DashboardControl_Load(object sender, EventArgs e)
        {
            LoadKpis();
            LoadRecentTransactions();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // Refresh both totals and rows
            txtSearch.Clear();
            LoadKpis();
            LoadRecentTransactions();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();

            try {
                List<StockMovement> movements = StockMovementService.Find(searchTerm);

                dgvTransactions.Rows.Clear();
                for (int i = 0; i < movements.Count; i++) {
                    StockMovement movement = movements[i];
                    dgvTransactions.Rows.Add(
                        movement.ProductId,
                        movement.MovementType.ToString(),
                        movement.Quantity,
                        movement.StorageLocation ?? string.Empty,
                        movement.ReferenceNo ?? string.Empty,
                        movement.CreatedBy.HasValue ? movement.CreatedBy.Value.ToString() : string.Empty
                    );
                }
            }
            catch (Exception ex) {
                MessageBox.Show($"Search failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}