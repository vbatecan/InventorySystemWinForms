#nullable disable

using InventorySystem.Models;
using InventorySystem.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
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
            ProdCategory.SelectedIndexChanged += (s, e) => { _currentPage = 0; ApplyFilters(); };
            Movement.SelectedIndexChanged += (s, e) => { _currentPage = 0; ApplyFilters(); };
            cbxCreatedBy.SelectedIndexChanged += (s, e) => { _currentPage = 0; ApplyFilters(); };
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

        private void SetupLedgerColumns()
        {
            dgvTransactionLedger.AutoGenerateColumns = false;
            dgvTransactionLedger.Columns.Clear();

            dgvTransactionLedger.Columns.Add(new DataGridViewTextBoxColumn {
                Name = "MovementId",
                HeaderText = "ID",
                DataPropertyName = "MovementId",
                Width = 55
            });

            dgvTransactionLedger.Columns.Add(new DataGridViewTextBoxColumn {
                Name = "CreatedAt",
                HeaderText = "Date / Time",
                DataPropertyName = "CreatedAt",
                Width = 135,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd HH:mm" }
            });

            dgvTransactionLedger.Columns.Add(new DataGridViewTextBoxColumn {
                Name = "ProductName",
                HeaderText = "Product Name",
                DataPropertyName = "ProductName",
                Width = 175
            });

            dgvTransactionLedger.Columns.Add(new DataGridViewTextBoxColumn {
                Name = "CategoryName",
                HeaderText = "Category",
                DataPropertyName = "CategoryName",
                Width = 110
            });

            dgvTransactionLedger.Columns.Add(new DataGridViewTextBoxColumn {
                Name = "MovementType",
                HeaderText = "Type",
                DataPropertyName = "MovementType",
                Width = 80
            });

            dgvTransactionLedger.Columns.Add(new DataGridViewTextBoxColumn {
                Name = "Quantity",
                HeaderText = "Quantity",
                DataPropertyName = "Quantity",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle {
                    Format = "0.###",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });

            dgvTransactionLedger.Columns.Add(new DataGridViewTextBoxColumn {
                Name = "StorageLocation",
                HeaderText = "Location",
                DataPropertyName = "StorageLocation",
                Width = 95
            });

            dgvTransactionLedger.Columns.Add(new DataGridViewTextBoxColumn {
                Name = "ReferenceNo",
                HeaderText = "Reference No",
                DataPropertyName = "ReferenceNo",
                Width = 110
            });

            dgvTransactionLedger.Columns.Add(new DataGridViewTextBoxColumn {
                Name = "Remarks",
                HeaderText = "Remarks",
                DataPropertyName = "Remarks",
                Width = 130
            });

            dgvTransactionLedger.Columns.Add(new DataGridViewTextBoxColumn {
                Name = "CreatedBy",
                HeaderText = "Created By",
                DataPropertyName = "CreatedBy",
                Width = 110
            });

            // Styling matching project theme
            dgvTransactionLedger.EnableHeadersVisualStyles = false;
            dgvTransactionLedger.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 239, 252);
            dgvTransactionLedger.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(10, 30, 70);
            dgvTransactionLedger.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvTransactionLedger.DefaultCellStyle.SelectionBackColor = Color.FromArgb(65, 145, 225);
            dgvTransactionLedger.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvTransactionLedger.RowHeadersVisible = false;
            dgvTransactionLedger.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTransactionLedger.MultiSelect = false;
        }

        private void LoadFilterOptions()
        {
            _isLoadingFilters = true;

            try {
                // Category filter
                ProdCategory.Items.Clear();
                ProdCategory.Items.Add(new ComboItem("All Categories", 0));
                List<Category> categories = _categoryService.All();
                for (int i = 0; i < categories.Count; i++) {
                    ProdCategory.Items.Add(new ComboItem(categories[i].CategoryName, categories[i].CategoryId));
                }
                ProdCategory.SelectedIndex = 0;

                // Movement Type filter
                Movement.Items.Clear();
                Movement.Items.Add("All Types");
                Movement.Items.Add("In");
                Movement.Items.Add("Out");
                Movement.Items.Add("AdjustIn");
                Movement.Items.Add("AdjustOut");
                Movement.SelectedIndex = 0;

                // Creator filter
                cbxCreatedBy.DropDownStyle = ComboBoxStyle.DropDownList;
                cbxCreatedBy.Items.Clear();
                cbxCreatedBy.Items.Add(new ComboItem("All Users", 0));
                List<User> users = _userService.All();
                for (int i = 0; i < users.Count; i++) {
                    string displayName = !string.IsNullOrWhiteSpace(users[i].FullName) ? users[i].FullName : users[i].Username;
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
            ProductSearch.Clear();
            if (ProdCategory.Items.Count > 0) ProdCategory.SelectedIndex = 0;
            if (Movement.Items.Count > 0) Movement.SelectedIndex = 0;
            if (cbxCreatedBy.Items.Count > 0) cbxCreatedBy.SelectedIndex = 0;

            _currentPage = 0;
            ApplyFilters();
        }

        private void StockHistoryControl_Load(object sender, EventArgs e) {
            SetupLedgerColumns();
            LoadFilterOptions();
            ApplyFilters();
        }

        private void ProductSearch_TextChanged(object sender, EventArgs e) {
            _currentPage = 0;
            ApplyFilters();
        }
    }
}
