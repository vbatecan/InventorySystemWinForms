namespace InventorySystem {
    partial class Login {
        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private Panel pnlSignIn;
        private Label lblTitle;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnLogin;

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblHeaderTitle = new Label();
            pnlSignIn = new Panel();
            lblTitle = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            btnLogin = new Button();

            SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlSignIn.SuspendLayout();

            pnlHeader.Name = "pnlHeader";
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 45;
            pnlHeader.BackColor = Color.FromArgb(6, 38, 75);

            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Text = "Inventory System";
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.ForeColor = Color.White;
            lblHeaderTitle.Location = new Point(12, 7);
            lblHeaderTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);

            pnlSignIn.Name = "pnlSignIn";
            pnlSignIn.Location = new Point(24, 69);
            pnlSignIn.Size = new Size(384, 300);
            pnlSignIn.BorderStyle = BorderStyle.FixedSingle;
            pnlSignIn.BackColor = Color.White;

            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Sign in";
            lblTitle.AutoSize = true;
            lblTitle.ForeColor = Color.FromArgb(10, 39, 93);
            lblTitle.Location = new Point(22, 17);
            lblTitle.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);

            lblUsername.Name = "lblUsername";
            lblUsername.Text = "Username";
            lblUsername.AutoSize = true;
            lblUsername.ForeColor = Color.FromArgb(10, 30, 70);
            lblUsername.Location = new Point(23, 78);
            lblUsername.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUsername.TabIndex = 0;

            txtUsername.Name = "txtUsername";
            txtUsername.ForeColor = Color.FromArgb(10, 30, 70);
            txtUsername.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtUsername.Location = new Point(24, 103);
            txtUsername.Size = new Size(334, 25);
            txtUsername.TabIndex = 1;
            txtUsername.MaxLength = 50;

            lblPassword.Name = "lblPassword";
            lblPassword.Text = "Password";
            lblPassword.AutoSize = true;
            lblPassword.ForeColor = Color.FromArgb(10, 30, 70);
            lblPassword.Location = new Point(23, 151);
            lblPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPassword.TabIndex = 2;

            txtPassword.Name = "txtPassword";
            txtPassword.ForeColor = Color.FromArgb(10, 30, 70);
            txtPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtPassword.Location = new Point(24, 176);
            txtPassword.Size = new Size(334, 25);
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.TabIndex = 3;

            btnLogin.Name = "btnLogin";
            btnLogin.Text = "Sign in";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.BorderColor = Color.FromArgb(15, 75, 145);
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 92, 120);
            btnLogin.BackColor = Color.FromArgb(15, 75, 145);
            btnLogin.ForeColor = Color.White;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnLogin.Location = new Point(24, 227);
            btnLogin.Size = new Size(334, 40);
            btnLogin.TabIndex = 4;

            pnlHeader.Controls.Add(lblHeaderTitle);
            btnLogin.Click += btnLogin_Click;
            pnlSignIn.Controls.Add(lblTitle);
            pnlSignIn.Controls.Add(lblUsername);
            pnlSignIn.Controls.Add(txtUsername);
            pnlSignIn.Controls.Add(lblPassword);
            pnlSignIn.Controls.Add(txtPassword);
            pnlSignIn.Controls.Add(btnLogin);
            Controls.Add(pnlSignIn);
            Controls.Add(pnlHeader);

            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 253);
            ClientSize = new Size(432, 393);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Inventory System - Sign in";
            pnlSignIn.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
