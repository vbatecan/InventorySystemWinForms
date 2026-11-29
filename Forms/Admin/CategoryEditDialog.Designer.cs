namespace InventorySystem.Forms.Admin
{
    partial class CategoryEditDialog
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
            lblCategoryName = new Label();
            txtCategoryName = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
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
            pnlDialogHeader.Size = new Size(400, 42);
            pnlDialogHeader.TabIndex = 0;
            // 
            // lblDialogTitle
            // 
            lblDialogTitle.AutoSize = true;
            lblDialogTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDialogTitle.ForeColor = Color.White;
            lblDialogTitle.Location = new Point(20, 10);
            lblDialogTitle.Name = "lblDialogTitle";
            lblDialogTitle.Size = new Size(135, 21);
            lblDialogTitle.TabIndex = 0;
            lblDialogTitle.Text = "Category Details";
            // 
            // lblCategoryName
            // 
            lblCategoryName.AutoSize = true;
            lblCategoryName.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lblCategoryName.ForeColor = Color.FromArgb(10, 30, 70);
            lblCategoryName.Location = new Point(24, 58);
            lblCategoryName.Name = "lblCategoryName";
            lblCategoryName.Size = new Size(103, 17);
            lblCategoryName.TabIndex = 1;
            lblCategoryName.Text = "Category Name";
            // 
            // txtCategoryName
            // 
            txtCategoryName.Location = new Point(24, 78);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(350, 23);
            txtCategoryName.TabIndex = 2;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lblDescription.ForeColor = Color.FromArgb(10, 30, 70);
            lblDescription.Location = new Point(24, 114);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(76, 17);
            lblDescription.TabIndex = 3;
            lblDescription.Text = "Description";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(24, 134);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(350, 80);
            txtDescription.TabIndex = 4;
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.CheckState = CheckState.Checked;
            chkIsActive.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            chkIsActive.ForeColor = Color.FromArgb(10, 30, 70);
            chkIsActive.Location = new Point(24, 226);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(64, 21);
            chkIsActive.TabIndex = 5;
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
            btnSave.Location = new Point(204, 265);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(80, 30);
            btnSave.TabIndex = 6;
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
            btnCancel.Location = new Point(294, 265);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(80, 30);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // errorProvider
            // 
            errorProvider.ContainerControl = this;
            // 
            // CategoryEditDialog
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 253);
            CancelButton = btnCancel;
            ClientSize = new Size(400, 315);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(chkIsActive);
            Controls.Add(txtDescription);
            Controls.Add(lblDescription);
            Controls.Add(txtCategoryName);
            Controls.Add(lblCategoryName);
            Controls.Add(pnlDialogHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CategoryEditDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Category";
            pnlDialogHeader.ResumeLayout(false);
            pnlDialogHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlDialogHeader;
        private Label lblDialogTitle;
        private Label lblCategoryName;
        private TextBox txtCategoryName;
        private Label lblDescription;
        private TextBox txtDescription;
        private CheckBox chkIsActive;
        private Button btnSave;
        private Button btnCancel;
        private ErrorProvider errorProvider;
    }
}
