namespace InventorySystem.Forms.Admin
{
    partial class CreateUserForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlHeader = new Panel();
            lblHeaderTitle = new Label();
            pnlFormCard = new Panel();
            txtUsername = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtPassword = new TextBox();
            label3 = new Label();
            label4 = new Label();
            txtFullName = new TextBox();
            cbxUserRole = new ComboBox();
            cbxActive = new ComboBox();
            label5 = new Label();
            btnSave = new Button();
            btnCancel = new Button();
            errorProvider1 = new ErrorProvider(components);
            pnlHeader.SuspendLayout();
            pnlFormCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(6, 38, 75);
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(400, 44);
            pnlHeader.TabIndex = 0;
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeaderTitle.ForeColor = Color.White;
            lblHeaderTitle.Location = new Point(16, 11);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(100, 21);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "Create User";
            // 
            // pnlFormCard
            // 
            pnlFormCard.BackColor = Color.White;
            pnlFormCard.BorderStyle = BorderStyle.FixedSingle;
            pnlFormCard.Controls.Add(btnCancel);
            pnlFormCard.Controls.Add(btnSave);
            pnlFormCard.Controls.Add(cbxActive);
            pnlFormCard.Controls.Add(label5);
            pnlFormCard.Controls.Add(cbxUserRole);
            pnlFormCard.Controls.Add(label3);
            pnlFormCard.Controls.Add(txtFullName);
            pnlFormCard.Controls.Add(label4);
            pnlFormCard.Controls.Add(txtPassword);
            pnlFormCard.Controls.Add(label2);
            pnlFormCard.Controls.Add(txtUsername);
            pnlFormCard.Controls.Add(label1);
            pnlFormCard.Location = new Point(14, 58);
            pnlFormCard.Name = "pnlFormCard";
            pnlFormCard.Size = new Size(372, 290);
            pnlFormCard.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(10, 30, 70);
            label1.Location = new Point(20, 16);
            label1.Name = "label1";
            label1.Size = new Size(71, 17);
            label1.TabIndex = 0;
            label1.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(20, 36);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(328, 23);
            txtUsername.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(10, 30, 70);
            label2.Location = new Point(20, 68);
            label2.Name = "label2";
            label2.Size = new Size(67, 17);
            label2.TabIndex = 2;
            label2.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(20, 88);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.Size = new Size(328, 23);
            txtPassword.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(10, 30, 70);
            label4.Location = new Point(20, 120);
            label4.Name = "label4";
            label4.Size = new Size(71, 17);
            label4.TabIndex = 4;
            label4.Text = "Full Name";
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(20, 140);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(328, 23);
            txtFullName.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(10, 30, 70);
            label3.Location = new Point(20, 174);
            label3.Name = "label3";
            label3.Size = new Size(67, 17);
            label3.TabIndex = 6;
            label3.Text = "User Role";
            // 
            // cbxUserRole
            // 
            cbxUserRole.BackColor = Color.White;
            cbxUserRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxUserRole.FormattingEnabled = true;
            cbxUserRole.Items.AddRange(new object[] { "Manager", "Staff", "Admin" });
            cbxUserRole.SelectedIndex = 1;
            cbxUserRole.Location = new Point(20, 194);
            cbxUserRole.Name = "cbxUserRole";
            cbxUserRole.Size = new Size(156, 23);
            cbxUserRole.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(10, 30, 70);
            label5.Location = new Point(192, 174);
            label5.Name = "label5";
            label5.Size = new Size(55, 17);
            label5.TabIndex = 8;
            label5.Text = "IsActive";
            // 
            // cbxActive
            // 
            cbxActive.BackColor = Color.White;
            cbxActive.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxActive.FormattingEnabled = true;
            cbxActive.Items.AddRange(new object[] { "True", "False" });
            cbxActive.SelectedIndex = 0;
            cbxActive.Location = new Point(192, 194);
            cbxActive.Name = "cbxActive";
            cbxActive.Size = new Size(156, 23);
            cbxActive.TabIndex = 9;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(15, 75, 145);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(178, 240);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(80, 32);
            btnSave.TabIndex = 10;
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
            btnCancel.Location = new Point(268, 240);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(80, 32);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // CreateUserForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 253);
            CancelButton = btnCancel;
            ClientSize = new Size(400, 364);
            Controls.Add(pnlFormCard);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CreateUserForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Create User";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlFormCard.ResumeLayout(false);
            pnlFormCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private Panel pnlFormCard;
        private TextBox txtUsername;
        private Label label1;
        private Label label2;
        private TextBox txtPassword;
        private Label label3;
        private Label label4;
        private TextBox txtFullName;
        private ComboBox cbxUserRole;
        private ComboBox cbxActive;
        private Label label5;
        private Button btnSave;
        private Button btnCancel;
        private ErrorProvider errorProvider1;
    }
}
