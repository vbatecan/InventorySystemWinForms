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
        private readonly Color activeNavColor;
        private readonly Color inactiveNavColor;
        private Panel? currentView;
        private Button? currentButton;

        public ManagerForm() {
            InitializeComponent();
            activeNavColor = btnNavDashboard.BackColor;
            inactiveNavColor = btnNavProducts.BackColor;
        }

        public ManagerForm(Login login) : this()
        {
            this.login = login;
        }

        private bool ShowView(Panel view, Button button, Action load)
        {
            if (currentView != null) {
                currentView.Hide();
            }
            if (currentButton != null) {
                currentButton.BackColor = inactiveNavColor;
            }

            currentView = view;
            currentButton = button;
            view.Show();
            view.BringToFront();
            button.BackColor = activeNavColor;

            try {
                load();
                return true;
            }
            catch (Exception ex) {
                MessageBox.Show(this, "Could not load the manager screen. " + ex.Message, "Manager", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void LoadSuppliers()
        {
            dgvSuppliers.DataSource = new SupplierService().All().Select(supplier => new {
                Supplier = supplier.SupplierName, Contact = supplier.ContactPerson, supplier.Phone, supplier.Email, supplier.Address, Active = supplier.IsActive
            }).ToList();
        }

        private void LoadCategories()
        {
            dgvCategories.DataSource = new CategoryService().All().Select(category => new {
                Category = category.CategoryName, category.Description, Active = category.IsActive
            }).ToList();
        }

        private void LoadUnits()
        {
            dgvUnits.DataSource = new UnitsService().All().Select(unit => new {
                Unit = unit.UnitName, Symbol = unit.UnitSymbol, Fractional = unit.AllowsFraction
            }).ToList();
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

        private void ManagerForm_Shown(object sender, EventArgs e)
        {
            ShowView(pnlDashboardView, btnNavDashboard, dashboard.LoadDashboard);
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            ShowView(pnlDashboardView, btnNavDashboard, dashboard.LoadDashboard);
        }

        private void btnNavProducts_Click(object sender, EventArgs e)
        {
            ShowView(pnlProductsView, btnNavProducts, products.LoadProducts);
        }

        private void btnNavInventory_Click(object sender, EventArgs e)
        {
            ShowView(pnlInventoryView, btnNavInventory, monitoring.LoadInventory);
        }

        private void btnNavReports_Click(object sender, EventArgs e)
        {
            ShowView(pnlReportsView, btnNavReports, reports.LoadCategories);
        }

        private void btnNavSuppliers_Click(object sender, EventArgs e)
        {
            ShowView(pnlSuppliersView, btnNavSuppliers, LoadSuppliers);
        }

        private void btnNavCategories_Click(object sender, EventArgs e)
        {
            ShowView(pnlCategoriesView, btnNavCategories, LoadCategories);
        }

        private void btnNavUnits_Click(object sender, EventArgs e)
        {
            ShowView(pnlUnitsView, btnNavUnits, LoadUnits);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ManagerForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing) {
                login?.ShowAfterLogout();
            }
        }

        private void dashboard_AddProduct(object sender, EventArgs e)
        {
            if (ShowView(pnlProductsView, btnNavProducts, products.LoadProducts)) {
                products.AddProduct();
            }
        }

        private void dashboard_EditProduct(object sender, EventArgs e)
        {
            if (ShowView(pnlProductsView, btnNavProducts, products.LoadProducts)) {
                products.FocusProductList();
            }
        }

        private void dashboard_ViewReports(object sender, EventArgs e)
        {
            ShowView(pnlReportsView, btnNavReports, reports.LoadCategories);
        }

        private void dashboard_ViewActivity(object sender, EventArgs e)
        {
            ShowActivity();
        }

        private void dashboard_SearchInventory(object sender, EventArgs e)
        {
            if (ShowView(pnlInventoryView, btnNavInventory, monitoring.LoadInventory)) {
                monitoring.FocusSearch();
            }
        }
    }
}
