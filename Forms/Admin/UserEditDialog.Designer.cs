namespace InventorySystem.Forms.Admin {
    partial class UserEditDialog {
        private System.ComponentModel.IContainer components;
        private Panel pnlDialogHeader;
        private Label lblDialogTitle;
        private ErrorProvider errorProvider;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblConfirmPassword;
        private TextBox txtConfirmPassword;
        private Label lblUserRole;
        private ComboBox cbxUserRole;
        private CheckBox chkIsActive;
        private Button btnSave;
        private Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing) {
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlDialogHeader = new Panel();
            lblDialogTitle = new Label();
            errorProvider = new ErrorProvider(components);
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblConfirmPassword = new Label();
            txtConfirmPassword = new TextBox();
            lblUserRole = new Label();
            cbxUserRole = new ComboBox();
            chkIsActive = new CheckBox();
            btnSave = new Button();
            btnCancel = new Button();

            SuspendLayout();
            pnlDialogHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize) errorProvider).BeginInit();



            pnlDialogHeader.Name = "pnlDialogHeader";
            pnlDialogHeader.Dock = DockStyle.Top;
            pnlDialogHeader.Height = 45;
            pnlDialogHeader.BackColor = Color.FromArgb(142, 21, 35);

            lblDialogTitle.Name = "lblDialogTitle";
            lblDialogTitle.Text = "Create User";
            lblDialogTitle.AutoSize = true;
            lblDialogTitle.ForeColor = Color.White;
            lblDialogTitle.Location = new Point(15, 7);
            lblDialogTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);

            errorProvider.ContainerControl = this;
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            lblUsername.Name = "lblUsername";
            lblUsername.Text = "Username";
            lblUsername.AutoSize = true;
            lblUsername.ForeColor = Color.FromArgb(52, 30, 31);
            lblUsername.Location = new Point(24, 64);
            lblUsername.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);

            txtUsername.Name = "txtUsername";
            txtUsername.ForeColor = Color.FromArgb(52, 30, 31);
            txtUsername.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtUsername.Location = new Point(24, 85);
            txtUsername.Size = new Size(426, 25);
            txtUsername.TabIndex = 0;
            txtUsername.MaxLength = 50;

            lblFullName.Name = "lblFullName";
            lblFullName.Text = "Full name";
            lblFullName.AutoSize = true;
            lblFullName.ForeColor = Color.FromArgb(52, 30, 31);
            lblFullName.Location = new Point(24, 120);
            lblFullName.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);

            txtFullName.Name = "txtFullName";
            txtFullName.ForeColor = Color.FromArgb(52, 30, 31);
            txtFullName.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtFullName.Location = new Point(24, 141);
            txtFullName.Size = new Size(426, 25);
            txtFullName.TabIndex = 1;
            txtFullName.MaxLength = 120;

            lblPassword.Name = "lblPassword";
            lblPassword.Text = "Password";
            lblPassword.AutoSize = true;
            lblPassword.ForeColor = Color.FromArgb(52, 30, 31);
            lblPassword.Location = new Point(24, 176);
            lblPassword.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);

            txtPassword.Name = "txtPassword";
            txtPassword.ForeColor = Color.FromArgb(52, 30, 31);
            txtPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtPassword.Location = new Point(24, 197);
            txtPassword.Size = new Size(426, 25);
            txtPassword.TabIndex = 2;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.MaxLength = 255;

            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Text = "Confirm password";
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.ForeColor = Color.FromArgb(52, 30, 31);
            lblConfirmPassword.Location = new Point(24, 232);
            lblConfirmPassword.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);

            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.ForeColor = Color.FromArgb(52, 30, 31);
            txtConfirmPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtConfirmPassword.Location = new Point(24, 253);
            txtConfirmPassword.Size = new Size(426, 25);
            txtConfirmPassword.TabIndex = 3;
            txtConfirmPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.MaxLength = 255;

            lblUserRole.Name = "lblUserRole";
            lblUserRole.Text = "User role";
            lblUserRole.AutoSize = true;
            lblUserRole.ForeColor = Color.FromArgb(52, 30, 31);
            lblUserRole.Location = new Point(24, 288);
            lblUserRole.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);

            cbxUserRole.Name = "cbxUserRole";
            cbxUserRole.ForeColor = Color.FromArgb(52, 30, 31);
            cbxUserRole.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            cbxUserRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxUserRole.FlatStyle = FlatStyle.Standard;
            cbxUserRole.Location = new Point(24, 309);
            cbxUserRole.Size = new Size(426, 25);
            cbxUserRole.TabIndex = 4;

            chkIsActive.Name = "chkIsActive";
            chkIsActive.ForeColor = Color.FromArgb(52, 30, 31);
            chkIsActive.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            chkIsActive.AutoSize = true;
            chkIsActive.Text = "Active";
            chkIsActive.Location = new Point(24, 342);
            chkIsActive.Checked = true;
            chkIsActive.TabIndex = 5;

            btnSave.Name = "btnSave";
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.BorderColor = Color.FromArgb(142, 21, 35);
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(166, 55, 37);
            btnSave.BackColor = Color.FromArgb(142, 21, 35);
            btnSave.ForeColor = Color.White;
            btnSave.Cursor = Cursors.Hand;
            btnSave.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnSave.Location = new Point(350, 378);
            btnSave.Size = new Size(104, 35);
            btnSave.TabIndex = 7;

            btnCancel.Name = "btnCancel";
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(221, 171, 161);
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 224, 220);
            btnCancel.BackColor = Color.White;
            btnCancel.ForeColor = Color.FromArgb(142, 21, 35);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnCancel.Location = new Point(234, 378);
            btnCancel.Size = new Size(104, 35);
            btnCancel.TabIndex = 6;

            pnlDialogHeader.Controls.Add(lblDialogTitle);
            Controls.Add(lblUsername);
            Controls.Add(txtUsername);
            Controls.Add(lblFullName);
            Controls.Add(txtFullName);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(lblConfirmPassword);
            Controls.Add(txtConfirmPassword);
            Controls.Add(lblUserRole);
            Controls.Add(cbxUserRole);
            cbxUserRole.Items.AddRange(new object[] { "Admin", "Manager", "Staff" });
            cbxUserRole.SelectedIndex = 2;
            Controls.Add(chkIsActive);
            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(pnlDialogHeader);

            AcceptButton = btnSave;
            CancelButton = btnCancel;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 246);
            ClientSize = new Size(480, 437);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "UserEditDialog";
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            Text = "Create User";
            ((System.ComponentModel.ISupportInitialize) errorProvider).EndInit();
            pnlDialogHeader.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
