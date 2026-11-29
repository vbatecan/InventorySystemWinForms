#nullable disable

using InventorySystem.Models;
using InventorySystem.Models.Enums;
using InventorySystem.Services;
using System;
using System.Windows.Forms;

namespace InventorySystem.Forms.Admin
{
    public partial class CreateUserForm : Form
    {
        private UserService userService = new UserService();

        public CreateUserForm()
        {
            InitializeComponent();
            cbxUserRole.SelectedIndex = 1; // Default to Staff
            cbxActive.SelectedIndex = 0;   // Default to True
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string fullName = txtFullName.Text.Trim();
            string selectedRole = cbxUserRole.Text;
            string selectedActive = cbxActive.Text;

            if (username == "")
            {
                errorProvider1.SetError(txtUsername, "Username is required.");
                return;
            }

            if (userService.UsernameExists(username))
            {
                errorProvider1.SetError(txtUsername, "Username already exists.");
                return;
            }

            if (password == "")
            {
                errorProvider1.SetError(txtPassword, "Password is required.");
                return;
            }

            if (password.Length < 8)
            {
                errorProvider1.SetError(txtPassword, "Password must be at least 8 characters.");
                return;
            }

            if (fullName == "")
            {
                errorProvider1.SetError(txtFullName, "Full name is required.");
                return;
            }

            if (selectedRole == "")
            {
                errorProvider1.SetError(cbxUserRole, "Please select a role.");
                return;
            }

            UserRole role = UserRole.Staff;
            if (selectedRole == "Admin")
            {
                role = UserRole.Admin;
            }
            else if (selectedRole == "Manager")
            {
                role = UserRole.Manager;
            }

            bool isActive = selectedActive == "True";

            User userForm = new User(
                username,
                password,
                fullName,
                role,
                isActive
            );

            try
            {
                userService.SaveUser(userForm);
                MessageBox.Show("User successfully created.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to create user: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
