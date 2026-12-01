namespace InventorySystem.Forms.Admin {
    partial class CreateUserForm {
        private System.ComponentModel.IContainer components;
        private Panel pnlDialogHeader;
        private Label lblDialogTitle;
        private ErrorProvider errorProvider1;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblUserRole;
        private ComboBox cbxUserRole;
        private Label lblActive;
        private ComboBox cbxActive;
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
            errorProvider1 = new ErrorProvider(components);
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblUserRole = new Label();
            cbxUserRole = new ComboBox();
            lblActive = new Label();
            cbxActive = new ComboBox();
            btnSave = new Button();
            btnCancel = new Button();

            SuspendLayout();
            pnlDialogHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize) errorProvider1).BeginInit();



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

            errorProvider1.ContainerControl = this;
            errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;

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

            lblPassword.Name = "lblPassword";
            lblPassword.Text = "Password";
            lblPassword.AutoSize = true;
            lblPassword.ForeColor = Color.FromArgb(52, 30, 31);
            lblPassword.Location = new Point(24, 120);
            lblPassword.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);

            txtPassword.Name = "txtPassword";
            txtPassword.ForeColor = Color.FromArgb(52, 30, 31);
            txtPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtPassword.Location = new Point(24, 141);
            txtPassword.Size = new Size(426, 25);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.MaxLength = 255;

            lblFullName.Name = "lblFullName";
            lblFullName.Text = "Full name";
            lblFullName.AutoSize = true;
            lblFullName.ForeColor = Color.FromArgb(52, 30, 31);
            lblFullName.Location = new Point(24, 176);
            lblFullName.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);

            txtFullName.Name = "txtFullName";
            txtFullName.ForeColor = Color.FromArgb(52, 30, 31);
            txtFullName.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtFullName.Location = new Point(24, 197);
            txtFullName.Size = new Size(426, 25);
            txtFullName.TabIndex = 2;
            txtFullName.MaxLength = 120;

            lblUserRole.Name = "lblUserRole";
            lblUserRole.Text = "User role";
            lblUserRole.AutoSize = true;
            lblUserRole.ForeColor = Color.FromArgb(52, 30, 31);
            lblUserRole.Location = new Point(24, 232);
            lblUserRole.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);

            cbxUserRole.Name = "cbxUserRole";
            cbxUserRole.ForeColor = Color.FromArgb(52, 30, 31);
            cbxUserRole.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            cbxUserRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxUserRole.FlatStyle = FlatStyle.Standard;
            cbxUserRole.Location = new Point(24, 253);
            cbxUserRole.Size = new Size(210, 25);
            cbxUserRole.TabIndex = 3;

            lblActive.Name = "lblActive";
            lblActive.Text = "Active";
            lblActive.AutoSize = true;
            lblActive.ForeColor = Color.FromArgb(52, 30, 31);
            lblActive.Location = new Point(250, 232);
            lblActive.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);

            cbxActive.Name = "cbxActive";
            cbxActive.ForeColor = Color.FromArgb(52, 30, 31);
            cbxActive.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            cbxActive.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxActive.FlatStyle = FlatStyle.Standard;
            cbxActive.Location = new Point(250, 253);
            cbxActive.Size = new Size(200, 25);
            cbxActive.TabIndex = 4;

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
            btnSave.Location = new Point(350, 313);
            btnSave.Size = new Size(104, 35);
            btnSave.TabIndex = 6;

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
            btnCancel.Location = new Point(234, 313);
            btnCancel.Size = new Size(104, 35);
            btnCancel.TabIndex = 5;

            pnlDialogHeader.Controls.Add(lblDialogTitle);
            Controls.Add(lblUsername);
            Controls.Add(txtUsername);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(lblFullName);
            Controls.Add(txtFullName);
            Controls.Add(lblUserRole);
            Controls.Add(cbxUserRole);
            Controls.Add(lblActive);
            Controls.Add(cbxActive);
            cbxUserRole.Items.AddRange(new object[] { "Manager", "Staff", "Admin" });
            cbxActive.Items.AddRange(new object[] { "True", "False" });
            cbxUserRole.SelectedIndex = 1;
            cbxActive.SelectedIndex = 0;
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
            ClientSize = new Size(480, 378);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CreateUserForm";
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            Text = "Create User";
            ((System.ComponentModel.ISupportInitialize) errorProvider1).EndInit();
            pnlDialogHeader.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
