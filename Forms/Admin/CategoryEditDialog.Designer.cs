namespace InventorySystem.Forms.Admin {
    partial class CategoryEditDialog {
        private System.ComponentModel.IContainer components;
        private Panel pnlDialogHeader;
        private Label lblDialogTitle;
        private ErrorProvider errorProvider;
        private Label lblCategoryName;
        private TextBox txtCategoryName;
        private Label lblDescription;
        private TextBox txtDescription;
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
            lblCategoryName = new Label();
            txtCategoryName = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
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
            lblDialogTitle.Text = "Add Category";
            lblDialogTitle.AutoSize = true;
            lblDialogTitle.ForeColor = Color.White;
            lblDialogTitle.Location = new Point(15, 7);
            lblDialogTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);

            errorProvider.ContainerControl = this;
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            lblCategoryName.Name = "lblCategoryName";
            lblCategoryName.Text = "Category name";
            lblCategoryName.AutoSize = true;
            lblCategoryName.ForeColor = Color.FromArgb(52, 30, 31);
            lblCategoryName.Location = new Point(24, 64);
            lblCategoryName.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);

            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.ForeColor = Color.FromArgb(52, 30, 31);
            txtCategoryName.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtCategoryName.Location = new Point(24, 85);
            txtCategoryName.Size = new Size(426, 25);
            txtCategoryName.TabIndex = 0;
            txtCategoryName.MaxLength = 100;

            lblDescription.Name = "lblDescription";
            lblDescription.Text = "Description";
            lblDescription.AutoSize = true;
            lblDescription.ForeColor = Color.FromArgb(52, 30, 31);
            lblDescription.Location = new Point(24, 122);
            lblDescription.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);

            txtDescription.Name = "txtDescription";
            txtDescription.ForeColor = Color.FromArgb(52, 30, 31);
            txtDescription.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtDescription.Location = new Point(24, 143);
            txtDescription.Size = new Size(426, 88);
            txtDescription.TabIndex = 1;
            txtDescription.Multiline = true;
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.MaxLength = 255;

            chkIsActive.Name = "chkIsActive";
            chkIsActive.ForeColor = Color.FromArgb(52, 30, 31);
            chkIsActive.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            chkIsActive.AutoSize = true;
            chkIsActive.Text = "Active";
            chkIsActive.Checked = true;
            chkIsActive.Location = new Point(24, 246);
            chkIsActive.TabIndex = 2;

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
            btnSave.Location = new Point(350, 274);
            btnSave.Size = new Size(104, 35);
            btnSave.TabIndex = 4;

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
            btnCancel.Location = new Point(234, 274);
            btnCancel.Size = new Size(104, 35);
            btnCancel.TabIndex = 3;

            pnlDialogHeader.Controls.Add(lblDialogTitle);
            Controls.Add(lblCategoryName);
            Controls.Add(txtCategoryName);
            Controls.Add(lblDescription);
            Controls.Add(txtDescription);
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
            ClientSize = new Size(480, 325);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CategoryEditDialog";
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            Text = "Add Category";
            ((System.ComponentModel.ISupportInitialize) errorProvider).EndInit();
            pnlDialogHeader.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
