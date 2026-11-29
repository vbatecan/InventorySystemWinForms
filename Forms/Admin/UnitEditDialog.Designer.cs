namespace InventorySystem.Forms.Admin
{
    partial class UnitEditDialog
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
            lblUnitName = new Label();
            txtUnitName = new TextBox();
            lblUnitSymbol = new Label();
            txtUnitSymbol = new TextBox();
            chkAllowsFraction = new CheckBox();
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
            pnlDialogHeader.Size = new Size(380, 42);
            pnlDialogHeader.TabIndex = 0;
            // 
            // lblDialogTitle
            // 
            lblDialogTitle.AutoSize = true;
            lblDialogTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDialogTitle.ForeColor = Color.White;
            lblDialogTitle.Location = new Point(20, 10);
            lblDialogTitle.Name = "lblDialogTitle";
            lblDialogTitle.Size = new Size(100, 21);
            lblDialogTitle.TabIndex = 0;
            lblDialogTitle.Text = "Unit Details";
            // 
            // lblUnitName
            // 
            lblUnitName.AutoSize = true;
            lblUnitName.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lblUnitName.ForeColor = Color.FromArgb(10, 30, 70);
            lblUnitName.Location = new Point(24, 58);
            lblUnitName.Name = "lblUnitName";
            lblUnitName.Size = new Size(73, 17);
            lblUnitName.TabIndex = 1;
            lblUnitName.Text = "Unit Name";
            // 
            // txtUnitName
            // 
            txtUnitName.Location = new Point(24, 78);
            txtUnitName.Name = "txtUnitName";
            txtUnitName.Size = new Size(330, 23);
            txtUnitName.TabIndex = 2;
            // 
            // lblUnitSymbol
            // 
            lblUnitSymbol.AutoSize = true;
            lblUnitSymbol.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lblUnitSymbol.ForeColor = Color.FromArgb(10, 30, 70);
            lblUnitSymbol.Location = new Point(24, 114);
            lblUnitSymbol.Name = "lblUnitSymbol";
            lblUnitSymbol.Size = new Size(81, 17);
            lblUnitSymbol.TabIndex = 3;
            lblUnitSymbol.Text = "Unit Symbol";
            // 
            // txtUnitSymbol
            // 
            txtUnitSymbol.Location = new Point(24, 134);
            txtUnitSymbol.Name = "txtUnitSymbol";
            txtUnitSymbol.Size = new Size(160, 23);
            txtUnitSymbol.TabIndex = 4;
            // 
            // chkAllowsFraction
            // 
            chkAllowsFraction.AutoSize = true;
            chkAllowsFraction.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            chkAllowsFraction.ForeColor = Color.FromArgb(10, 30, 70);
            chkAllowsFraction.Location = new Point(24, 170);
            chkAllowsFraction.Name = "chkAllowsFraction";
            chkAllowsFraction.Size = new Size(119, 21);
            chkAllowsFraction.TabIndex = 5;
            chkAllowsFraction.Text = "Allows Fraction";
            chkAllowsFraction.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(15, 75, 145);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(184, 210);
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
            btnCancel.Location = new Point(274, 210);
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
            // UnitEditDialog
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 253);
            CancelButton = btnCancel;
            ClientSize = new Size(380, 260);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(chkAllowsFraction);
            Controls.Add(txtUnitSymbol);
            Controls.Add(lblUnitSymbol);
            Controls.Add(txtUnitName);
            Controls.Add(lblUnitName);
            Controls.Add(pnlDialogHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "UnitEditDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Unit";
            pnlDialogHeader.ResumeLayout(false);
            pnlDialogHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlDialogHeader;
        private Label lblDialogTitle;
        private Label lblUnitName;
        private TextBox txtUnitName;
        private Label lblUnitSymbol;
        private TextBox txtUnitSymbol;
        private CheckBox chkAllowsFraction;
        private Button btnSave;
        private Button btnCancel;
        private ErrorProvider errorProvider;
    }
}
