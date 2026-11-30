namespace InventorySystem.Forms.Manager {
    partial class ManagerAddProduct {
        private TextBox txtSku;
        private TextBox txtProductName;
        private TextBox txtDescription;
        private ComboBox cmbCategory;
        private ComboBox cmbUnit;
        private ComboBox cmbSupplier;
        private TextBox txtCostPrice;
        private TextBox txtSellingPrice;
        private TextBox txtReorderLevel;
        private CheckBox chkIsActive;
        private Button btnSave;
        private Button btnCancel;

        private void InitializeComponent()
        {
            SuspendLayout();
            txtSku = new TextBox();
            txtSku.Location = new Point(150, 18);
            txtSku.Width = 280;
            txtSku.TabIndex = 0;
            txtSku.MaxLength = 50;
            Label label1 = new Label();
            label1.Text = "SKU";
            label1.Location = new Point(18, 21);
            label1.AutoSize = true;
            Controls.Add(label1);
            Controls.Add(txtSku);

            txtProductName = new TextBox();
            txtProductName.Location = new Point(150, 54);
            txtProductName.Width = 280;
            txtProductName.TabIndex = 1;
            txtProductName.MaxLength = 150;
            Label label2 = new Label();
            label2.Text = "Product Name";
            label2.Location = new Point(18, 57);
            label2.AutoSize = true;
            Controls.Add(label2);
            Controls.Add(txtProductName);

            txtDescription = new TextBox();
            txtDescription.Location = new Point(150, 90);
            txtDescription.Width = 280;
            txtDescription.TabIndex = 2;
            txtDescription.MaxLength = 500;
            Label label3 = new Label();
            label3.Text = "Description";
            label3.Location = new Point(18, 93);
            label3.AutoSize = true;
            Controls.Add(label3);
            Controls.Add(txtDescription);

            cmbCategory = new ComboBox();
            cmbCategory.Location = new Point(150, 126);
            cmbCategory.Width = 280;
            cmbCategory.TabIndex = 3;
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            Label label4 = new Label();
            label4.Text = "Category";
            label4.Location = new Point(18, 129);
            label4.AutoSize = true;
            Controls.Add(label4);
            Controls.Add(cmbCategory);

            cmbUnit = new ComboBox();
            cmbUnit.Location = new Point(150, 162);
            cmbUnit.Width = 280;
            cmbUnit.TabIndex = 4;
            cmbUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            Label label5 = new Label();
            label5.Text = "Unit";
            label5.Location = new Point(18, 165);
            label5.AutoSize = true;
            Controls.Add(label5);
            Controls.Add(cmbUnit);

            cmbSupplier = new ComboBox();
            cmbSupplier.Location = new Point(150, 198);
            cmbSupplier.Width = 280;
            cmbSupplier.TabIndex = 5;
            cmbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            Label label6 = new Label();
            label6.Text = "Supplier";
            label6.Location = new Point(18, 201);
            label6.AutoSize = true;
            Controls.Add(label6);
            Controls.Add(cmbSupplier);

            txtCostPrice = new TextBox();
            txtCostPrice.Location = new Point(150, 234);
            txtCostPrice.Width = 280;
            txtCostPrice.TabIndex = 6;
            txtCostPrice.MaxLength = 18;
            Label label7 = new Label();
            label7.Text = "Cost Price";
            label7.Location = new Point(18, 237);
            label7.AutoSize = true;
            Controls.Add(label7);
            Controls.Add(txtCostPrice);

            txtSellingPrice = new TextBox();
            txtSellingPrice.Location = new Point(150, 270);
            txtSellingPrice.Width = 280;
            txtSellingPrice.TabIndex = 7;
            txtSellingPrice.MaxLength = 18;
            Label label8 = new Label();
            label8.Text = "Selling Price";
            label8.Location = new Point(18, 273);
            label8.AutoSize = true;
            Controls.Add(label8);
            Controls.Add(txtSellingPrice);

            txtReorderLevel = new TextBox();
            txtReorderLevel.Location = new Point(150, 306);
            txtReorderLevel.Width = 280;
            txtReorderLevel.TabIndex = 8;
            txtReorderLevel.MaxLength = 18;
            Label label9 = new Label();
            label9.Text = "Reorder Level";
            label9.Location = new Point(18, 309);
            label9.AutoSize = true;
            Controls.Add(label9);
            Controls.Add(txtReorderLevel);

            txtCostPrice.Text = "0";
            txtSellingPrice.Text = "0";
            txtReorderLevel.Text = "0";

            chkIsActive = new CheckBox();
            chkIsActive.Text = "Active";
            chkIsActive.Location = new Point(150, 343);
            chkIsActive.Checked = true;
            chkIsActive.TabIndex = 9;

            btnSave = new Button();
            btnSave.Text = "Save";
            btnSave.Location = new Point(269, 384);
            btnSave.TabIndex = 10;
            btnSave.Click += btnSave_Click;

            btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Location = new Point(355, 384);
            btnCancel.TabIndex = 11;
            btnCancel.DialogResult = DialogResult.Cancel;

            Controls.Add(chkIsActive);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            AcceptButton = btnSave;
            CancelButton = btnCancel;
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(450, 426);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add Product";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
