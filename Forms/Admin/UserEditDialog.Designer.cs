namespace InventorySystem.Forms.Admin
{
    partial class UserEditDialog
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlDialogHeader = new Panel();
            lblDialogTitle = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblConfirmPassword = new Label();
            txtConfirmPassword = new TextBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblUserRole = new Label();
            cbxUserRole = new ComboBox();
            chkIsActive = new CheckBox();
            btnSave = new Button();
            btnCancel = new Button();
            errorProvider = new ErrorProvider(components);
            pnlDialogHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();
            // 
            // pnlDialogHeader
            // 
            pnlDialogHeader.BackColor = Color.FromArgb(6, 38, 75);
            pnlDialogHeader.Controls.Add(lblDialogTitle);
            pnlDialogHeader.Dock = DockStyle.Top;
            pnlDialogHeader.Location = new Point(0, 0);
            pnlDialogHeader.Name = "pnlDialogHeader";
            pnlDialogHeader.Size = new Size(390, 42);
            pnlDialogHeader.TabIndex = 0;
            // 
            // lblDialogTitle
            // 
            lblDialogTitle.AutoSize = true;
            lblDialogTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDialogTitle.ForeColor = Color.White;
            lblDialogTitle.Location = new Point(20, 10);
            lblDialogTitle.Name = "lblDialogTitle";
            lblDialogTitle.Size = new Size(102, 21);
            lblDialogTitle.TabIndex = 0;
            lblDialogTitle.Text = "Create User";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lblUsername.ForeColor = Color.FromArgb(10, 30, 70);
            lblUsername.Location = new Point(24, 58);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(71, 17);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(24, 78);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(340, 23);
            txtUsername.TabIndex = 2;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(10, 30, 70);
            lblPassword.Location = new Point(24, 110);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(67, 17);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(24, 130);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.Size = new Size(340, 23);
            txtPassword.TabIndex = 4;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lblConfirmPassword.ForeColor = Color.FromArgb(10, 30, 70);
            lblConfirmPassword.Location = new Point(24, 162);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(118, 17);
            lblConfirmPassword.TabIndex = 5;
            lblConfirmPassword.Text = "Confirm Password";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Location = new Point(24, 182);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PasswordChar = '●';
            txtConfirmPassword.Size = new Size(340, 23);
            txtConfirmPassword.TabIndex = 6;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lblFullName.ForeColor = Color.FromArgb(10, 30, 70);
            lblFullName.Location = new Point(24, 214);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(71, 17);
            lblFullName.TabIndex = 7;
            lblFullName.Text = "Full Name";
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(24, 234);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(340, 23);
            txtFullName.TabIndex = 8;
            // 
            // lblUserRole
            // 
            lblUserRole.AutoSize = true;
            lblUserRole.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lblUserRole.ForeColor = Color.FromArgb(10, 30, 70);
            lblUserRole.Location = new Point(24, 268);
            lblUserRole.Name = "lblUserRole";
            lblUserRole.Size = new Size(67, 17);
            lblUserRole.TabIndex = 9;
            lblUserRole.Text = "User Role";
            // 
            // cbxUserRole
            // 
            cbxUserRole.BackColor = Color.White;
            cbxUserRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxUserRole.Items.AddRange(new object[] { "Admin", "Manager", "Staff" });
            cbxUserRole.SelectedIndex = 2;
            cbxUserRole.FormattingEnabled = true;
            cbxUserRole.Location = new Point(24, 288);
            cbxUserRole.Name = "cbxUserRole";
            cbxUserRole.Size = new Size(160, 23);
            cbxUserRole.TabIndex = 10;
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.CheckState = CheckState.Checked;
            chkIsActive.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            chkIsActive.ForeColor = Color.FromArgb(10, 30, 70);
            chkIsActive.Location = new Point(206, 290);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(64, 21);
            chkIsActive.TabIndex = 11;
            chkIsActive.Text = "Active";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(15, 75, 145);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(194, 338);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(80, 30);
            btnSave.TabIndex = 12;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(10, 39, 93);
            btnCancel.Location = new Point(284, 338);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(80, 30);
            btnCancel.TabIndex = 13;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // errorProvider
            // 
            errorProvider.ContainerControl = this;
            // 
            // UserEditDialog
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 253);
            CancelButton = btnCancel;
            ClientSize = new Size(390, 386);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(chkIsActive);
            Controls.Add(cbxUserRole);
            Controls.Add(lblUserRole);
            Controls.Add(txtFullName);
            Controls.Add(lblFullName);
            Controls.Add(txtConfirmPassword);
            Controls.Add(lblConfirmPassword);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Controls.Add(pnlDialogHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "UserEditDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Create User";
            pnlDialogHeader.ResumeLayout(false);
            pnlDialogHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlDialogHeader;
        private Label lblDialogTitle;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblConfirmPassword;
        private TextBox txtConfirmPassword;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblUserRole;
        private ComboBox cbxUserRole;
        private CheckBox chkIsActive;
        private Button btnSave;
        private Button btnCancel;
        private ErrorProvider errorProvider;
    }
}
