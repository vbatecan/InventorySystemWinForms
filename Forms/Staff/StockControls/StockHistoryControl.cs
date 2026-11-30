#nullable disable

using InventorySystem.Models;
using InventorySystem.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace InventorySystem.Forms.Staff
{
    public partial class StockHistoryControl : UserControl {

        private readonly StockMovementService _stockMovementService = new StockMovementService();
        private readonly CategoryService _categoryService = new CategoryService();
        private readonly UserService _userService = new UserService();

        private int _currentPage = 0;
        private const int PageSize = 100;
        private bool _isLoadingFilters = false;

        public StockHistoryControl() {
            InitializeComponent();
        }

        private class ComboItem
        {
            public string Text { get; set; }
            public object Value { get; set; }

            public ComboItem(string text, object value)
            {
                Text = text;
                Value = value;
            }

            public override string ToString()
            {
                return Text;
            }
        }

        private void LoadFilterOptions()
        {
            _isLoadingFilters = true;

            try {
                ProdCategory.Items.Clear();
                ProdCategory.Items.Add(new ComboItem("All Categories", 0));
                List<Category> categories = _categoryService.All();
                for (int i = 0; i < categories.Count; i++) {
                    ProdCategory.Items.Add(new ComboItem(categories[i].CategoryName, categories[i].CategoryId));
                }
                ProdCategory.SelectedIndex = 0;

                Movement.SelectedIndex = 0;

                cbxCreatedBy.Items.Clear();
                cbxCreatedBy.Items.Add(new ComboItem("All Users", 0));
                List<User> users = _userService.All();
                for (int i = 0; i < users.Count; i++) {
                    string displayName = users[i].FullName;
                    if (string.IsNullOrWhiteSpace(displayName)) {
                        displayName = users[i].Username;
                    }
                    cbxCreatedBy.Items.Add(new ComboItem(displayName, users[i].UserId));
                }
                cbxCreatedBy.SelectedIndex = 0;
            }
            catch (Exception ex) {
                MessageBox.Show($"Could not load filter options: {ex.Message}", "Load Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally {
                _isLoadingFilters = false;
            }
        }

        private void ApplyFilters()
        {
            if (_isLoadingFilters) {
                return;
            }

            try {
                string productSearch = ProductSearch.Text.Trim();

                int? categoryId = null;
                if (ProdCategory.SelectedItem is ComboItem catItem && catItem.Value is int catVal && catVal > 0) {
                    categoryId = catVal;
                }

                string movementType = null;
                if (Movement.SelectedIndex > 0) {
                    movementType = Movement.Text;
                }

                int? createdBy = null;
                if (cbxCreatedBy.SelectedItem is ComboItem userItem && userItem.Value is int userVal && userVal > 0) {
                    createdBy = userVal;
                }

                DataTable ledgerData = _stockMovementService.GetStockHistory(
                    productSearch,
                    categoryId,
                    movementType,
                    createdBy,
                    _currentPage,
                    PageSize
                );

                dgvTransactionLedger.DataSource = ledgerData;
            }
            catch (Exception ex) {
                MessageBox.Show($"Failed to load stock history: {ex.Message}", "Query Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e) {
            _currentPage = 0;
            ApplyFilters();
        }

        private void btnStockOutClear_Click(object sender, EventArgs e) {
            _isLoadingFilters = true;
            ProductSearch.Clear();
            if (ProdCategory.Items.Count > 0) ProdCategory.SelectedIndex = 0;
            if (Movement.Items.Count > 0) Movement.SelectedIndex = 0;
            if (cbxCreatedBy.Items.Count > 0) cbxCreatedBy.SelectedIndex = 0;
            _isLoadingFilters = false;

            _currentPage = 0;
            ApplyFilters();
        }

        private void StockHistoryControl_Load(object sender, EventArgs e) {
            LoadFilterOptions();
            ApplyFilters();
        }

        private void FilterChanged(object sender, EventArgs e) {
            _currentPage = 0;
            ApplyFilters();
        }
    }
}
