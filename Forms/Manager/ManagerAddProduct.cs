using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using InventorySystem.Models;
using InventorySystem.Services;

namespace InventorySystem.Forms.Manager {
    public partial class ManagerAddProduct : Form {
        private readonly ProductService productService = new ProductService();
        private long productId;

        public string SavedSku { get; private set; } = "";

        public ManagerAddProduct() {
            InitializeComponent();
        }

        public ManagerAddProduct(Product? product, List<LookupOption> categories, List<LookupOption> units, List<LookupOption> suppliers) : this()
        {
            ManagerLookups.Bind(cmbCategory, categories);
            ManagerLookups.Bind(cmbUnit, units);
            ManagerLookups.Bind(cmbSupplier, suppliers);
            cmbSupplier.SelectedValue = 0;
            if (product == null) {
                return;
            }

            Text = "Edit Product";
            lblDialogTitle.Text = "Edit Product";
            productId = product.ProductId;
            txtSku.Text = product.Sku;
            txtProductName.Text = product.ProductName;
            txtDescription.Text = product.Description;
            cmbCategory.SelectedValue = product.CategoryId;
            cmbUnit.SelectedValue = (int) product.UnitId;
            cmbSupplier.SelectedValue = product.SupplierId ?? 0;
            txtCostPrice.Text = product.CostPrice.ToString("0.00");
            txtSellingPrice.Text = product.SellingPrice.ToString("0.00");
            txtReorderLevel.Text = product.ReorderLevel.ToString("0.###");
            chkIsActive.Checked = product.IsActive;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try {
                string? error = SaveProduct();
                if (error != null) {
                    MessageBox.Show(this, error, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) {
                MessageBox.Show(this, "Could not save the product. " + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string? SaveProduct()
        {
            string sku = txtSku.Text.Trim();
            string productName = txtProductName.Text.Trim();
            if (sku.Length == 0 || productName.Length == 0) {
                return "Enter a SKU and product name.";
            }
            if (cmbCategory.SelectedValue is not int categoryId || cmbUnit.SelectedValue is not int unitId) {
                return "Select a category and unit.";
            }
            if (!decimal.TryParse(txtCostPrice.Text, out decimal costPrice) ||
                !decimal.TryParse(txtSellingPrice.Text, out decimal sellingPrice) ||
                costPrice < 0 || sellingPrice < 0 || costPrice > 9999999999.99m || sellingPrice > 9999999999.99m ||
                decimal.Round(costPrice, 2) != costPrice || decimal.Round(sellingPrice, 2) != sellingPrice) {
                return "Enter valid nonnegative prices with up to two decimal places.";
            }
            if (!decimal.TryParse(txtReorderLevel.Text, out decimal reorderLevel) || reorderLevel < 0 ||
                reorderLevel > 999999999.999m || decimal.Round(reorderLevel, 3) != reorderLevel) {
                return "Enter a valid nonnegative reorder level with up to three decimal places.";
            }
            if (productService.SkuExists(sku, productId)) {
                return "This SKU already belongs to another product.";
            }

            Product product = new Product();
            product.ProductId = productId;
            product.Sku = sku;
            product.ProductName = productName;
            product.Description = txtDescription.Text.Trim();
            product.CategoryId = categoryId;
            product.UnitId = Convert.ToInt16(unitId);
            product.CostPrice = costPrice;
            product.SellingPrice = sellingPrice;
            product.ReorderLevel = reorderLevel;
            product.IsActive = chkIsActive.Checked;
            if (cmbSupplier.SelectedValue is int supplierId && supplierId > 0) {
                product.SupplierId = supplierId;
            }

            if (productId == 0) {
                productService.Save(product);
            }
            else {
                productService.Update(product);
            }
            SavedSku = product.Sku;
            return null;
        }
    }
}
