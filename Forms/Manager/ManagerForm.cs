using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using InventorySystem.Services;

namespace InventorySystem.Forms.Manager {
    public partial class ManagerForm : Form {
        private readonly Login? login;

        public ManagerForm() {
            InitializeComponent();
        }

        public ManagerForm(Login login) : this()
        {
            this.login = login;
        }

        private void LoadScreen()
        {
            try {
                if (tabControl1.SelectedTab == tabDashboard) {
                    dashboard.LoadDashboard();
                }
                else if (tabControl1.SelectedTab == tabProducts) {
                    products.LoadProducts();
                }
                else if (tabControl1.SelectedTab == tabStock) {
                    monitoring.LoadInventory();
                }
                else if (tabControl1.SelectedTab == tabReports) {
                    reports.LoadCategories();
                }
                else {
                    LoadLookups();
                }
            }
            catch (Exception ex) {
                MessageBox.Show(this, "Could not load the manager screen. " + ex.Message, "Manager", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadLookups()
        {
            if (tabControl1.SelectedTab == tabSuppliers) {
                dgvSuppliers.DataSource = new SupplierService().All().Select(supplier => new {
                    Supplier = supplier.SupplierName, Contact = supplier.ContactPerson, supplier.Phone, supplier.Email, supplier.Address, Active = supplier.IsActive
                }).ToList();
            }
            else if (tabControl1.SelectedTab == tabCategories) {
                dgvCategories.DataSource = new CategoryService().All().Select(category => new {
                    Category = category.CategoryName, category.Description, Active = category.IsActive
                }).ToList();
            }
            else if (tabControl1.SelectedTab == tabUnits) {
                dgvUnits.DataSource = new UnitsService().All().Select(unit => new {
                    Unit = unit.UnitName, Symbol = unit.UnitSymbol, Fractional = unit.AllowsFraction
                }).ToList();
            }
        }

        private void ShowActivity()
        {
            try {
                using ManagerActivityDialog window = new ManagerActivityDialog("Stock Movement Activity", new InventoryService().GetActivity());
                window.ShowDialog(this);
            }
            catch (Exception ex) {
                MessageBox.Show(this, "Could not load activity. " + ex.Message);
            }
        }

        private void ManagerForm_Shown(object sender, EventArgs e) { LoadScreen(); }
        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e) { LoadScreen(); }
        private void btnLogout_Click(object sender, EventArgs e) { Close(); }
        private void ManagerForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing) {
                login?.ShowAfterManagerLogout();
            }
        }
        private void dashboard_AddProduct(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabProducts;
            products.AddProduct();
        }

        private void dashboard_EditProduct(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabProducts;
            products.FocusProductList();
        }
        private void dashboard_ViewReports(object sender, EventArgs e) { tabControl1.SelectedTab = tabReports; }
        private void dashboard_ViewActivity(object sender, EventArgs e) { ShowActivity(); }

        private void dashboard_SearchInventory(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabStock;
            monitoring.FocusSearch();
        }
    }
}
