namespace InventorySystem.Forms.Admin {
    partial class UnitEditDialog {
        private System.ComponentModel.IContainer components;
        private Panel pnlDialogHeader;
        private Label lblDialogTitle;
        private ErrorProvider errorProvider;
        private Label lblUnitName;
        private TextBox txtUnitName;
        private Label lblUnitSymbol;
        private TextBox txtUnitSymbol;
        private CheckBox chkAllowsFraction;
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
            lblUnitName = new Label();
            txtUnitName = new TextBox();
            lblUnitSymbol = new Label();
            txtUnitSymbol = new TextBox();
            chkAllowsFraction = new CheckBox();
            btnSave = new Button();
            btnCancel = new Button();

            SuspendLayout();
            pnlDialogHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize) errorProvider).BeginInit();



            pnlDialogHeader.Name = "pnlDialogHeader";
            pnlDialogHeader.Dock = DockStyle.Top;
            pnlDialogHeader.Height = 45;
            pnlDialogHeader.BackColor = Color.FromArgb(6, 38, 75);

            lblDialogTitle.Name = "lblDialogTitle";
            lblDialogTitle.Text = "Add Unit";
            lblDialogTitle.AutoSize = true;
            lblDialogTitle.ForeColor = Color.White;
            lblDialogTitle.Location = new Point(15, 7);
            lblDialogTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);

            errorProvider.ContainerControl = this;
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            lblUnitName.Name = "lblUnitName";
            lblUnitName.Text = "Unit name";
            lblUnitName.AutoSize = true;
            lblUnitName.ForeColor = Color.FromArgb(10, 30, 70);
            lblUnitName.Location = new Point(24, 64);
            lblUnitName.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);

            txtUnitName.Name = "txtUnitName";
            txtUnitName.ForeColor = Color.FromArgb(10, 30, 70);
            txtUnitName.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtUnitName.Location = new Point(24, 85);
            txtUnitName.Size = new Size(426, 25);
            txtUnitName.TabIndex = 0;
            txtUnitName.MaxLength = 50;

            lblUnitSymbol.Name = "lblUnitSymbol";
            lblUnitSymbol.Text = "Symbol";
            lblUnitSymbol.AutoSize = true;
            lblUnitSymbol.ForeColor = Color.FromArgb(10, 30, 70);
            lblUnitSymbol.Location = new Point(24, 120);
            lblUnitSymbol.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);

            txtUnitSymbol.Name = "txtUnitSymbol";
            txtUnitSymbol.ForeColor = Color.FromArgb(10, 30, 70);
            txtUnitSymbol.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtUnitSymbol.Location = new Point(24, 141);
            txtUnitSymbol.Size = new Size(426, 25);
            txtUnitSymbol.TabIndex = 1;
            txtUnitSymbol.MaxLength = 15;

            chkAllowsFraction.Name = "chkAllowsFraction";
            chkAllowsFraction.ForeColor = Color.FromArgb(10, 30, 70);
            chkAllowsFraction.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            chkAllowsFraction.AutoSize = true;
            chkAllowsFraction.Text = "Allows fractional quantities";
            chkAllowsFraction.Location = new Point(24, 178);
            chkAllowsFraction.TabIndex = 2;

            btnSave.Name = "btnSave";
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.BorderColor = Color.FromArgb(15, 75, 145);
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 92, 120);
            btnSave.BackColor = Color.FromArgb(15, 75, 145);
            btnSave.ForeColor = Color.White;
            btnSave.Cursor = Cursors.Hand;
            btnSave.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnSave.Location = new Point(350, 218);
            btnSave.Size = new Size(104, 35);
            btnSave.TabIndex = 4;

            btnCancel.Name = "btnCancel";
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(215, 226, 242);
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(230, 239, 252);
            btnCancel.BackColor = Color.White;
            btnCancel.ForeColor = Color.FromArgb(15, 75, 145);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnCancel.Location = new Point(234, 218);
            btnCancel.Size = new Size(104, 35);
            btnCancel.TabIndex = 3;

            pnlDialogHeader.Controls.Add(lblDialogTitle);
            Controls.Add(lblUnitName);
            Controls.Add(txtUnitName);
            Controls.Add(lblUnitSymbol);
            Controls.Add(txtUnitSymbol);
            Controls.Add(chkAllowsFraction);
            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(pnlDialogHeader);

            AcceptButton = btnSave;
            CancelButton = btnCancel;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 253);
            ClientSize = new Size(480, 268);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "UnitEditDialog";
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            Text = "Add Unit";
            ((System.ComponentModel.ISupportInitialize) errorProvider).EndInit();
            pnlDialogHeader.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
