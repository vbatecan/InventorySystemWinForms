using InventorySystem.Exceptions;
using InventorySystem.Models;
using InventorySystem.Services;

namespace InventorySystem.Forms.Staff {
    public partial class StaffDashboardControl : UserControl {

        private readonly ProductService ProductService = new ProductService();
        private readonly StockService StockService = new StockService();
        private readonly StockMovementService StockMovementService = new StockMovementService();
        private readonly CategoryService CategoryService = new CategoryService();

        public StaffDashboardControl()
        {
            InitializeComponent();
        }

        private void LoadKpis()
        {
            int rowCount = ProductService.Count();
            lblTotalProducts.Text = rowCount.ToString();

            lblLowStock.Text = StockService.CountLowStock().ToString();

            DateTime today = DateTime.Today;
            lblTransactions.Text = StockMovementService.CountByCreatedAtRange(today, today.AddDays(1)).ToString();
        }

        private void LoadRecentTransactions()
        {
            List<StockMovement> movements = StockMovementService.All();
            dgvTransactions.Rows.Clear();

            for (int i = 0; i < movements.Count; i++) {
                StockMovement movement = movements[i];
                dgvTransactions.Rows.Add(
                    movement.ProductId,
                    movement.MovementType.ToString(),
                    movement.Quantity,
                    movement.StorageLocation ?? "",
                    movement.ReferenceNo ?? "",
                    movement.CreatedBy?.ToString() ?? ""
                );
            }
        }

        private void DashboardControl_Load(object sender, EventArgs e)
        {
            LoadKpis();
            LoadRecentTransactions();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadKpis();
            LoadRecentTransactions();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text;

            List<StockMovement> movements = StockMovementService.Find(searchTerm);

            dgvTransactions.Rows.Clear();
            for (int i = 0; i < movements.Count; i++) {
                StockMovement movement = movements[i];
                dgvTransactions.Rows.Add(
                    movement.ProductId,
                    movement.MovementType.ToString(),
                    movement.Quantity,
                    movement.StorageLocation ?? "",
                    movement.ReferenceNo ?? "",
                    movement.CreatedBy?.ToString() ?? ""
                );
            }
        }
    }
}
