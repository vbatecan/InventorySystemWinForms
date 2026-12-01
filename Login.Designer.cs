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
            pnlHeader.SuspendLayout();
            pnlSignIn.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(142, 21, 35);
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(432, 51);
            pnlHeader.TabIndex = 1;
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.FromArgb(226, 155, 106);
            lblHeaderTitle.Location = new Point(12, 8);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(184, 30);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "Inventory System";
            // 
            // pnlSignIn
            // 
            pnlSignIn.BackColor = Color.White;
            pnlSignIn.BorderStyle = BorderStyle.FixedSingle;
            pnlSignIn.Controls.Add(lblTitle);
            pnlSignIn.Controls.Add(lblUsername);
            pnlSignIn.Controls.Add(txtUsername);
            pnlSignIn.Controls.Add(lblPassword);
            pnlSignIn.Controls.Add(txtPassword);
            pnlSignIn.Controls.Add(btnLogin);
            pnlSignIn.Location = new Point(24, 78);
            pnlSignIn.Name = "pnlSignIn";
            pnlSignIn.Size = new Size(384, 340);
            pnlSignIn.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(206, 79, 47);
            lblTitle.Location = new Point(22, 19);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(104, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Sign in";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUsername.ForeColor = Color.FromArgb(56, 32, 32);
            lblUsername.Location = new Point(23, 88);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(76, 19);
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 10F);
            txtUsername.ForeColor = Color.FromArgb(56, 32, 32);
            txtUsername.Location = new Point(24, 117);
            txtUsername.MaxLength = 50;
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(334, 25);
            txtUsername.TabIndex = 1;
            txtUsername.TextChanged += txtUsername_TextChanged;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(56, 32, 32);
            lblPassword.Location = new Point(23, 171);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(73, 19);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.ForeColor = Color.FromArgb(56, 32, 32);
            txtPassword.Location = new Point(24, 199);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(334, 25);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(142, 21, 35);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderColor = Color.FromArgb(142, 21, 35);
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(196, 73, 43);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(24, 257);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(334, 45);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Sign in";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // Login
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 182, 182);
            ClientSize = new Size(432, 445);
            Controls.Add(pnlSignIn);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Inventory System - Sign in";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlSignIn.ResumeLayout(false);
            pnlSignIn.PerformLayout();
            ResumeLayout(false);
        }
    }
}
