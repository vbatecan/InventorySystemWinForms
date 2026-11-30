#nullable disable

using InventorySystem.Models;
using InventorySystem.Services;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace InventorySystem.Forms.Admin
{
    public partial class AdminForm : Form
    {
        private UserService userService = new UserService();
        private CategoryService categoryService = new CategoryService();
        private UnitsService unitsService = new UnitsService();
        private readonly Color activeNavColor;
        private readonly Color inactiveNavColor;

        public AdminForm()
        {
            InitializeComponent();
            activeNavColor = btnNavDashboard.BackColor;
            inactiveNavColor = btnNavUsers.BackColor;
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            ShowView(pnlDashboardView, btnNavDashboard);
            LoadDashboard();
            LoadUsers();
            LoadCategories();
            LoadUnits();
        }

        private void ShowView(Panel activePanel, Button activeButton)
        {
            pnlDashboardView.Visible = false;
            pnlUsersView.Visible = false;
            pnlCategoriesView.Visible = false;
            pnlUnitsView.Visible = false;

            btnNavDashboard.BackColor = inactiveNavColor;
            btnNavUsers.BackColor = inactiveNavColor;
            btnNavCategories.BackColor = inactiveNavColor;
            btnNavUnits.BackColor = inactiveNavColor;

            activePanel.Visible = true;
            activePanel.BringToFront();
            activeButton.BackColor = activeNavColor;
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            ShowView(pnlDashboardView, btnNavDashboard);
            LoadDashboard();
        }

        private void btnNavUsers_Click(object sender, EventArgs e)
        {
            ShowView(pnlUsersView, btnNavUsers);
            LoadUsers();
        }

        private void btnNavCategories_Click(object sender, EventArgs e)
        {
            ShowView(pnlCategoriesView, btnNavCategories);
            LoadCategories();
        }

        private void btnNavUnits_Click(object sender, EventArgs e)
        {
            ShowView(pnlUnitsView, btnNavUnits);
            LoadUnits();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to logout?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                Form loginForm = Application.OpenForms["Login"];
                if (loginForm != null)
                {
                    loginForm.Show();
                }
                else
                {
                    Login newLogin = new Login();
                    newLogin.Show();
                }

                Close();
            }
        }

        private void LoadDashboard()
        {
            try
            {
                DataTable allUsers = userService.SearchUsers("", "All Roles", "All Status");
                DataTable allCategories = categoryService.SearchCategories("", "All Status");
                DataTable allUnits = unitsService.SearchUnits("");

                int totalUsers = allUsers.Rows.Count;
                int activeUsers = 0;
                int adminCount = 0;
                int managerCount = 0;
                int staffCount = 0;

                foreach (DataRow row in allUsers.Rows)
                {
                    bool isActive = Convert.ToBoolean(row["IsActive"]);
                    if (isActive == true)
                    {
                        activeUsers++;
                    }

                    string role = row["UserRole"].ToString();
                    if (role == "Admin")
                    {
                        adminCount++;
                    }
                    else if (role == "Manager")
                    {
                        managerCount++;
                    }
                    else if (role == "Staff")
                    {
                        staffCount++;
                    }
                }

                lblNumTotalUsers.Text = totalUsers.ToString();
                lblNumActiveUsers.Text = activeUsers.ToString();
                lblNumTotalCategories.Text = allCategories.Rows.Count.ToString();
                lblNumTotalUnits.Text = allUnits.Rows.Count.ToString();

                chartOverview.Series["Counts"].Points.Clear();
                chartOverview.Series["Counts"].Points.AddXY("Admins", adminCount);
                chartOverview.Series["Counts"].Points.AddXY("Managers", managerCount);
                chartOverview.Series["Counts"].Points.AddXY("Staff", staffCount);
                chartOverview.Series["Counts"].Points.AddXY("Categories", allCategories.Rows.Count);
                chartOverview.Series["Counts"].Points.AddXY("Units", allUnits.Rows.Count);

                DataTable recentUsers = allUsers.Clone();
                int maxRows = 5;
                if (allUsers.Rows.Count < maxRows)
                {
                    maxRows = allUsers.Rows.Count;
                }

                for (int i = 0; i < maxRows; i++)
                {
                    recentUsers.ImportRow(allUsers.Rows[i]);
                }

                dgvRecentUsers.DataSource = recentUsers;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnQuickCreateUser_Click(object sender, EventArgs e)
        {
            UserEditDialog dialog = new UserEditDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                LoadDashboard();
                LoadUsers();
            }
        }

        private void btnQuickAddCategory_Click(object sender, EventArgs e)
        {
            CategoryEditDialog dialog = new CategoryEditDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                LoadDashboard();
                LoadCategories();
            }
        }

        private void btnQuickAddUnit_Click(object sender, EventArgs e)
        {
            UnitEditDialog dialog = new UnitEditDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                LoadDashboard();
                LoadUnits();
            }
        }

        private void btnQuickManageUsers_Click(object sender, EventArgs e)
        {
            ShowView(pnlUsersView, btnNavUsers);
            LoadUsers();
        }

        private void btnViewAllUsers_Click(object sender, EventArgs e)
        {
            ShowView(pnlUsersView, btnNavUsers);
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                string search = txtSearchUser.Text.Trim();
                string role = cbxRoleFilter.Text;
                string status = cbxStatusFilter.Text;

                DataTable table = userService.SearchUsers(search, role, status);
                dgvUsers.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading users: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearchUser_Click(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void txtSearchUser_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoadUsers();
            }
        }

        private void cbxRoleFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void cbxStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            UserEditDialog dialog = new UserEditDialog();
            DialogResult result = dialog.ShowDialog();

            if (result == DialogResult.OK)
            {
                LoadUsers();
                LoadDashboard();
            }
        }

        private void btnEditUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Please select a user to edit.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int userId = Convert.ToInt32(dgvUsers.CurrentRow.Cells[colUserId.Index].Value);
                User user = userService.GetById(userId);

                UserEditDialog dialog = new UserEditDialog(user);
                DialogResult result = dialog.ShowDialog();

                if (result == DialogResult.OK)
                {
                    LoadUsers();
                    LoadDashboard();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load user: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnToggleUserStatus_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Please select a user.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int userId = Convert.ToInt32(dgvUsers.CurrentRow.Cells[colUserId.Index].Value);
                string username = dgvUsers.CurrentRow.Cells[colUsername.Index].Value.ToString();
                string role = dgvUsers.CurrentRow.Cells[colUserRole.Index].Value.ToString();
                bool currentStatus = Convert.ToBoolean(dgvUsers.CurrentRow.Cells[colUserActive.Index].Value);

                if (currentStatus == true && role == "Admin" && userService.CountActiveAdmins() <= 1)
                {
                    MessageBox.Show("Cannot deactivate the only active Admin.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string action = "activate";
                if (currentStatus == true)
                {
                    action = "deactivate";
                }

                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to " + action + " user " + username + "?",
                    "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm == DialogResult.Yes)
                {
                    userService.ToggleUserStatus(userId, !currentStatus);
                    LoadUsers();
                    LoadDashboard();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update user status: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCategories()
        {
            try
            {
                string search = txtSearchCategory.Text.Trim();
                string status = cbxCategoryStatusFilter.Text;

                DataTable table = categoryService.SearchCategories(search, status);
                dgvCategories.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading categories: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearchCategory_Click(object sender, EventArgs e)
        {
            LoadCategories();
        }

        private void txtSearchCategory_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoadCategories();
            }
        }

        private void cbxCategoryStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCategories();
        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            CategoryEditDialog dialog = new CategoryEditDialog();
            DialogResult result = dialog.ShowDialog();

            if (result == DialogResult.OK)
            {
                LoadCategories();
                LoadDashboard();
            }
        }

        private void btnEditCategory_Click(object sender, EventArgs e)
        {
            if (dgvCategories.CurrentRow == null)
            {
                MessageBox.Show("Please select a category to edit.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int categoryId = Convert.ToInt32(dgvCategories.CurrentRow.Cells[colCategoryId.Index].Value);
                Category category = categoryService.Get(categoryId);

                CategoryEditDialog dialog = new CategoryEditDialog(category);
                DialogResult result = dialog.ShowDialog();

                if (result == DialogResult.OK)
                {
                    LoadCategories();
                    LoadDashboard();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load category: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnToggleCategoryStatus_Click(object sender, EventArgs e)
        {
            if (dgvCategories.CurrentRow == null)
            {
                MessageBox.Show("Please select a category.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int categoryId = Convert.ToInt32(dgvCategories.CurrentRow.Cells[colCategoryId.Index].Value);
                string categoryName = dgvCategories.CurrentRow.Cells[colCategoryName.Index].Value.ToString();
                bool currentStatus = Convert.ToBoolean(dgvCategories.CurrentRow.Cells[colCategoryActive.Index].Value);

                string action = "activate";
                if (currentStatus == true)
                {
                    action = "deactivate";
                }

                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to " + action + " category " + categoryName + "?",
                    "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm == DialogResult.Yes)
                {
                    categoryService.ToggleStatus(categoryId, !currentStatus);
                    LoadCategories();
                    LoadDashboard();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update category status: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteCategory_Click(object sender, EventArgs e)
        {
            if (dgvCategories.CurrentRow == null)
            {
                MessageBox.Show("Please select a category to delete.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int categoryId = Convert.ToInt32(dgvCategories.CurrentRow.Cells[colCategoryId.Index].Value);
                string categoryName = dgvCategories.CurrentRow.Cells[colCategoryName.Index].Value.ToString();

                if (categoryService.HasAssociatedProducts(categoryId))
                {
                    MessageBox.Show(
                        "Category " + categoryName + " has products. Please deactivate it instead of deleting.",
                        "Cannot Delete",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to delete category " + categoryName + "?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (confirm == DialogResult.Yes)
                {
                    categoryService.Delete(categoryId);
                    LoadCategories();
                    LoadDashboard();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to delete category: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadUnits()
        {
            try
            {
                string search = txtSearchUnit.Text.Trim();

                DataTable table = unitsService.SearchUnits(search);
                dgvUnits.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading units: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearchUnit_Click(object sender, EventArgs e)
        {
            LoadUnits();
        }

        private void txtSearchUnit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoadUnits();
            }
        }

        private void btnAddUnit_Click(object sender, EventArgs e)
        {
            UnitEditDialog dialog = new UnitEditDialog();
            DialogResult result = dialog.ShowDialog();

            if (result == DialogResult.OK)
            {
                LoadUnits();
                LoadDashboard();
            }
        }

        private void btnEditUnit_Click(object sender, EventArgs e)
        {
            if (dgvUnits.CurrentRow == null)
            {
                MessageBox.Show("Please select a unit to edit.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                short unitId = Convert.ToInt16(dgvUnits.CurrentRow.Cells[colUnitId.Index].Value);
                Units unit = unitsService.Get(unitId);

                UnitEditDialog dialog = new UnitEditDialog(unit);
                DialogResult result = dialog.ShowDialog();

                if (result == DialogResult.OK)
                {
                    LoadUnits();
                    LoadDashboard();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load unit: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteUnit_Click(object sender, EventArgs e)
        {
            if (dgvUnits.CurrentRow == null)
            {
                MessageBox.Show("Please select a unit to delete.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                short unitId = Convert.ToInt16(dgvUnits.CurrentRow.Cells[colUnitId.Index].Value);
                string unitName = dgvUnits.CurrentRow.Cells[colUnitName.Index].Value.ToString();

                if (unitsService.HasAssociatedProducts(unitId))
                {
                    MessageBox.Show(
                        "Unit " + unitName + " is used by products and cannot be deleted.",
                        "Cannot Delete",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to delete unit " + unitName + "?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (confirm == DialogResult.Yes)
                {
                    unitsService.Delete(unitId);
                    LoadUnits();
                    LoadDashboard();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to delete unit: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
