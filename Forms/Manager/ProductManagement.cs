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
    public partial class ProductManagement : UserControl
    {
        private readonly ProductService productService = new ProductService();
        private List<Product> products = new List<Product>();
        private List<LookupOption> categories = new List<LookupOption>();
        private List<LookupOption> units = new List<LookupOption>();
        private List<LookupOption> suppliers = new List<LookupOption>();

        public ProductManagement()
        {
            InitializeComponent();
        }

        public void LoadProducts()
        {
            categories = ManagerLookups.Categories();
            units = new List<LookupOption>();
            List<Units> allUnits = new UnitsService().All();
            for (int i = 0; i < allUnits.Count; i++) {
                Units unit = allUnits[i];
                units.Add(new LookupOption(unit.UnitId, unit.UnitName));
            }
            suppliers = new List<LookupOption>();
            List<Supplier> allSuppliers = new SupplierService().All();
            for (int i = 0; i < allSuppliers.Count; i++) {
                Supplier supplier = allSuppliers[i];
                suppliers.Add(new LookupOption(supplier.SupplierId, supplier.SupplierName));
            }
            suppliers.Insert(0, new LookupOption(0, "None"));
            ManagerLookups.Bind(cmbCategory, categories);
            ManagerLookups.Bind(cmbUnit, units);
            ManagerLookups.Bind(cmbSupplier, suppliers);
            products = productService.All();
            products.Sort(delegate(Product left, Product right) {
                int nameResult = left.ProductName.CompareTo(right.ProductName);
                if (nameResult != 0) {
                    return nameResult;
                }
                return left.Sku.CompareTo(right.Sku);
            });
            ShowProducts();
        }

        private void ShowProducts(string selectedSku = "")
        {
            string search = txtProductSearch.Text.Trim();
            dataGridView1.Rows.Clear();
            DataGridViewRow? selectedRow = null;
            foreach (Product product in products) {
                if (!product.Sku.Contains(search, StringComparison.OrdinalIgnoreCase) &&
                    !product.ProductName.Contains(search, StringComparison.OrdinalIgnoreCase)) {
                    continue;
                }
                string status = "Inactive";
                if (product.IsActive) {
                    status = "Active";
                }
                int index = dataGridView1.Rows.Add(product.Sku, product.ProductName, product.Description ?? "",
                    categories.Find(category => category.Id == product.CategoryId)?.Name ?? "",
                    units.Find(unit => unit.Id == product.UnitId)?.Name ?? "",
                    suppliers.Find(supplier => supplier.Id == product.SupplierId)?.Name ?? "",
                    product.CostPrice, product.SellingPrice, product.ReorderLevel, status);
                DataGridViewRow row = dataGridView1.Rows[index];
                row.Tag = product;
                if (product.Sku == selectedSku) {
                    selectedRow = row;
                }
            }
            if (selectedRow != null) {
                dataGridView1.CurrentCell = selectedRow.Cells[0];
            }
            UpdateSelectedProduct();
        }

        private void UpdateSelectedProduct()
        {
            Product? product = dataGridView1.CurrentRow?.Tag as Product;
            txtSku.Text = product?.Sku ?? "";
            txtProductName.Text = product?.ProductName ?? "";
            txtDescription.Text = product?.Description ?? "";
            txtCostPrice.Text = product?.CostPrice.ToString("0.00") ?? "";
            txtSellingPrice.Text = product?.SellingPrice.ToString("0.00") ?? "";
            txtReorderLevel.Text = product?.ReorderLevel.ToString("0.###") ?? "";
            chkIsActive.Checked = product?.IsActive == true;
            btnEdit.Enabled = product != null;
            btnDeactivate.Enabled = product?.IsActive == true;
            cmbCategory.SelectedIndex = -1;
            cmbUnit.SelectedIndex = -1;
            cmbSupplier.SelectedIndex = -1;
            if (product != null) {
                cmbCategory.SelectedValue = product.CategoryId;
                cmbUnit.SelectedValue = (int) product.UnitId;
                cmbSupplier.SelectedValue = product.SupplierId ?? 0;
            }
        }

        public void AddProduct()
        {
            OpenEditor(null);
        }

        public void FocusProductList()
        {
            dataGridView1.Focus();
        }

        private void EditSelectedProduct()
        {
            Product? product = dataGridView1.CurrentRow?.Tag as Product;
            if (product == null) {
                MessageBox.Show(this, "Select a product to edit.");
                return;
            }
            OpenEditor(product);
        }

        private void OpenEditor(Product? product)
        {
            using ManagerAddProduct editor = new ManagerAddProduct(product, categories, units, suppliers);
            if (editor.ShowDialog(this) == DialogResult.OK) {
                try {
                    txtProductSearch.Clear();
                    LoadProducts();
                    ShowProducts(editor.SavedSku);
                }
                catch (Exception ex) {
                    MessageBox.Show(this, "The product was saved. Could not refresh the list. " + ex.Message);
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e) { ShowProducts(); }
        private void btnAdd_Click(object sender, EventArgs e) { AddProduct(); }
        private void btnEdit_Click(object sender, EventArgs e) { EditSelectedProduct(); }
        private void grid_SelectionChanged(object sender, EventArgs e) { UpdateSelectedProduct(); }

        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            Product? product = dataGridView1.CurrentRow?.Tag as Product;
            if (product == null || !product.IsActive) {
                return;
            }
            if (MessageBox.Show(this, $"Deactivate {product.ProductName}?", "Deactivate Product",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) {
                return;
            }
            try {
                productService.Deactivate(product.ProductId);
                LoadProducts();
                ShowProducts(product.Sku);
            }
            catch (Exception ex) {
                MessageBox.Show(this, ex.Message, "Deactivate Product", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
