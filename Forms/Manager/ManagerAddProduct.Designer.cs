namespace InventorySystem.Forms.Manager {
    partial class ManagerAddProduct {
        private Panel pnlDialogHeader;
        private Label lblDialogTitle;
        private Label lblSku;
        private TextBox txtSku;
        private Label lblProductName;
        private TextBox txtProductName;
        private Label lblDescription;
        private TextBox txtDescription;
        private Label lblCategory;
        private ComboBox cmbCategory;
        private Label lblUnit;
        private ComboBox cmbUnit;
        private Label lblSupplier;
        private ComboBox cmbSupplier;
        private Label lblCostPrice;
        private TextBox txtCostPrice;
        private Label lblSellingPrice;
        private TextBox txtSellingPrice;
        private Label lblReorderLevel;
        private TextBox txtReorderLevel;
        private CheckBox chkIsActive;
        private Button btnSave;
        private Button btnCancel;

        private void InitializeComponent()
        {
            pnlDialogHeader = new Panel();
            lblDialogTitle = new Label();
            lblSku = new Label();
            txtSku = new TextBox();
            lblProductName = new Label();
            txtProductName = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            lblCategory = new Label();
            cmbCategory = new ComboBox();
            lblUnit = new Label();
            cmbUnit = new ComboBox();
            lblSupplier = new Label();
            cmbSupplier = new ComboBox();
            lblCostPrice = new Label();
            txtCostPrice = new TextBox();
            lblSellingPrice = new Label();
            txtSellingPrice = new TextBox();
            lblReorderLevel = new Label();
            txtReorderLevel = new TextBox();
            chkIsActive = new CheckBox();
            btnSave = new Button();
            btnCancel = new Button();

            SuspendLayout();
            pnlDialogHeader.SuspendLayout();

            pnlDialogHeader.Name = "pnlDialogHeader";
            pnlDialogHeader.Dock = DockStyle.Top;
            pnlDialogHeader.Height = 45;
            pnlDialogHeader.BackColor = Color.FromArgb(142, 21, 35);

            lblDialogTitle.Name = "lblDialogTitle";
            lblDialogTitle.Text = "Add Product";
            lblDialogTitle.AutoSize = true;
            lblDialogTitle.ForeColor = Color.White;
            lblDialogTitle.Location = new Point(15, 7);
            lblDialogTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);

            lblSku.Name = "lblSku";
            lblSku.Text = "SKU";
            lblSku.AutoSize = true;
            lblSku.ForeColor = Color.FromArgb(52, 30, 31);
            lblSku.Location = new Point(24, 64);
            lblSku.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);

            txtSku.Name = "txtSku";
            txtSku.ForeColor = Color.FromArgb(52, 30, 31);
            txtSku.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtSku.Location = new Point(24, 85);
            txtSku.Size = new Size(137, 25);
            txtSku.TabIndex = 0;
            txtSku.MaxLength = 50;

            lblProductName.Name = "lblProductName";
            lblProductName.Text = "Product name";
            lblProductName.AutoSize = true;
            lblProductName.ForeColor = Color.FromArgb(52, 30, 31);
            lblProductName.Location = new Point(175, 64);
            lblProductName.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);

            txtProductName.Name = "txtProductName";
            txtProductName.ForeColor = Color.FromArgb(52, 30, 31);
            txtProductName.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtProductName.Location = new Point(175, 85);
            txtProductName.Size = new Size(337, 25);
            txtProductName.TabIndex = 1;
            txtProductName.MaxLength = 150;

            lblDescription.Name = "lblDescription";
            lblDescription.Text = "Description";
            lblDescription.AutoSize = true;
            lblDescription.ForeColor = Color.FromArgb(52, 30, 31);
            lblDescription.Location = new Point(24, 120);
            lblDescription.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);

            txtDescription.Name = "txtDescription";
            txtDescription.ForeColor = Color.FromArgb(52, 30, 31);
            txtDescription.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtDescription.Location = new Point(24, 141);
            txtDescription.Size = new Size(488, 56);
            txtDescription.TabIndex = 2;
            txtDescription.Multiline = true;
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.MaxLength = 500;

            lblCategory.Name = "lblCategory";
            lblCategory.Text = "Category";
            lblCategory.AutoSize = true;
            lblCategory.ForeColor = Color.FromArgb(52, 30, 31);
            lblCategory.Location = new Point(24, 216);
            lblCategory.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);

            cmbCategory.Name = "cmbCategory";
            cmbCategory.ForeColor = Color.FromArgb(52, 30, 31);
            cmbCategory.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FlatStyle = FlatStyle.Standard;
            cmbCategory.Location = new Point(24, 237);
            cmbCategory.Size = new Size(150, 25);
            cmbCategory.TabIndex = 3;

            lblUnit.Name = "lblUnit";
            lblUnit.Text = "Unit";
            lblUnit.AutoSize = true;
            lblUnit.ForeColor = Color.FromArgb(52, 30, 31);
            lblUnit.Location = new Point(188, 216);
            lblUnit.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);

            cmbUnit.Name = "cmbUnit";
            cmbUnit.ForeColor = Color.FromArgb(52, 30, 31);
            cmbUnit.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            cmbUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUnit.FlatStyle = FlatStyle.Standard;
            cmbUnit.Location = new Point(188, 237);
            cmbUnit.Size = new Size(150, 25);
            cmbUnit.TabIndex = 4;

            lblSupplier.Name = "lblSupplier";
            lblSupplier.Text = "Supplier";
            lblSupplier.AutoSize = true;
            lblSupplier.ForeColor = Color.FromArgb(52, 30, 31);
            lblSupplier.Location = new Point(352, 216);
            lblSupplier.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);

            cmbSupplier.Name = "cmbSupplier";
            cmbSupplier.ForeColor = Color.FromArgb(52, 30, 31);
            cmbSupplier.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            cmbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSupplier.FlatStyle = FlatStyle.Standard;
            cmbSupplier.Location = new Point(352, 237);
            cmbSupplier.Size = new Size(160, 25);
            cmbSupplier.TabIndex = 5;

            lblCostPrice.Name = "lblCostPrice";
            lblCostPrice.Text = "Cost price";
            lblCostPrice.AutoSize = true;
            lblCostPrice.ForeColor = Color.FromArgb(52, 30, 31);
            lblCostPrice.Location = new Point(24, 272);
            lblCostPrice.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);

            txtCostPrice.Name = "txtCostPrice";
            txtCostPrice.ForeColor = Color.FromArgb(52, 30, 31);
            txtCostPrice.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtCostPrice.Location = new Point(24, 293);
            txtCostPrice.Size = new Size(150, 25);
            txtCostPrice.TabIndex = 6;
            txtCostPrice.Text = "0";
            txtCostPrice.MaxLength = 18;

            lblSellingPrice.Name = "lblSellingPrice";
            lblSellingPrice.Text = "Selling price";
            lblSellingPrice.AutoSize = true;
            lblSellingPrice.ForeColor = Color.FromArgb(52, 30, 31);
            lblSellingPrice.Location = new Point(188, 272);
            lblSellingPrice.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);

            txtSellingPrice.Name = "txtSellingPrice";
            txtSellingPrice.ForeColor = Color.FromArgb(52, 30, 31);
            txtSellingPrice.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtSellingPrice.Location = new Point(188, 293);
            txtSellingPrice.Size = new Size(150, 25);
            txtSellingPrice.TabIndex = 7;
            txtSellingPrice.Text = "0";
            txtSellingPrice.MaxLength = 18;

            lblReorderLevel.Name = "lblReorderLevel";
            lblReorderLevel.Text = "Reorder level";
            lblReorderLevel.AutoSize = true;
            lblReorderLevel.ForeColor = Color.FromArgb(52, 30, 31);
            lblReorderLevel.Location = new Point(352, 272);
            lblReorderLevel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);

            txtReorderLevel.Name = "txtReorderLevel";
            txtReorderLevel.ForeColor = Color.FromArgb(52, 30, 31);
            txtReorderLevel.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtReorderLevel.Location = new Point(352, 293);
            txtReorderLevel.Size = new Size(160, 25);
            txtReorderLevel.TabIndex = 8;
            txtReorderLevel.Text = "0";
            txtReorderLevel.MaxLength = 18;

            chkIsActive.Name = "chkIsActive";
            chkIsActive.ForeColor = Color.FromArgb(52, 30, 31);
            chkIsActive.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            chkIsActive.AutoSize = true;
            chkIsActive.Text = "Active";
            chkIsActive.Location = new Point(24, 329);
            chkIsActive.Checked = true;
            chkIsActive.TabIndex = 9;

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
            btnSave.Location = new Point(410, 377);
            btnSave.Size = new Size(104, 35);
            btnSave.TabIndex = 11;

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
            btnCancel.Location = new Point(294, 377);
            btnCancel.Size = new Size(104, 35);
            btnCancel.TabIndex = 10;
            btnCancel.DialogResult = DialogResult.Cancel;

            pnlDialogHeader.Controls.Add(lblDialogTitle);
            Controls.Add(lblSku);
            Controls.Add(txtSku);
            Controls.Add(lblProductName);
            Controls.Add(txtProductName);
            Controls.Add(lblDescription);
            Controls.Add(txtDescription);
            Controls.Add(lblCategory);
            Controls.Add(cmbCategory);
            Controls.Add(lblUnit);
            Controls.Add(cmbUnit);
            Controls.Add(lblSupplier);
            Controls.Add(cmbSupplier);
            Controls.Add(lblCostPrice);
            Controls.Add(txtCostPrice);
            Controls.Add(lblSellingPrice);
            Controls.Add(txtSellingPrice);
            Controls.Add(lblReorderLevel);
            Controls.Add(txtReorderLevel);
            Controls.Add(chkIsActive);
            btnSave.Click += btnSave_Click;
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(pnlDialogHeader);

            AcceptButton = btnSave;
            CancelButton = btnCancel;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 246);
            ClientSize = new Size(540, 436);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ManagerAddProduct";
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            Text = "Add Product";
            pnlDialogHeader.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
