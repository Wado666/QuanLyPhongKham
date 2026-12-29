namespace QuanLyNhaThuoc.GUI
{
    partial class FormNhapKho
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grp = new System.Windows.Forms.GroupBox();
            this.lblThuoc = new System.Windows.Forms.Label(); this.cboThuoc = new System.Windows.Forms.ComboBox();
            this.lblNCC = new System.Windows.Forms.Label(); this.cboNCC = new System.Windows.Forms.ComboBox();
            this.lblNN = new System.Windows.Forms.Label(); this.dtpNgayNhap = new System.Windows.Forms.DateTimePicker();
            this.lblHD = new System.Windows.Forms.Label(); this.dtpHanDung = new System.Windows.Forms.DateTimePicker();
            this.lblSL = new System.Windows.Forms.Label(); this.numSoLuong = new System.Windows.Forms.NumericUpDown();
            this.btnNhap = new System.Windows.Forms.Button(); this.btnDong = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.grp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();

            this.grp.Dock = System.Windows.Forms.DockStyle.Left; this.grp.Size = new System.Drawing.Size(320, 520); this.grp.Text = "Nhập lô thuốc mới";
            this.grp.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblThuoc, this.cboThuoc, this.lblNCC, this.cboNCC, this.lblNN, this.dtpNgayNhap,
                this.lblHD, this.dtpHanDung, this.lblSL, this.numSoLuong, this.btnNhap, this.btnDong });
            this.lblThuoc.AutoSize = true; this.lblThuoc.Location = new System.Drawing.Point(16, 36); this.lblThuoc.Text = "Thuốc:";
            this.cboThuoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cboThuoc.Location = new System.Drawing.Point(16, 58); this.cboThuoc.Size = new System.Drawing.Size(284, 25);
            this.lblNCC.AutoSize = true; this.lblNCC.Location = new System.Drawing.Point(16, 98); this.lblNCC.Text = "Nhà cung cấp:";
            this.cboNCC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cboNCC.Location = new System.Drawing.Point(16, 120); this.cboNCC.Size = new System.Drawing.Size(284, 25);
            this.lblNN.AutoSize = true; this.lblNN.Location = new System.Drawing.Point(16, 160); this.lblNN.Text = "Ngày nhập:";
            this.dtpNgayNhap.CustomFormat = "dd/MM/yyyy"; this.dtpNgayNhap.Format = System.Windows.Forms.DateTimePickerFormat.Custom; this.dtpNgayNhap.Location = new System.Drawing.Point(16, 182); this.dtpNgayNhap.Size = new System.Drawing.Size(284, 25);
            this.lblHD.AutoSize = true; this.lblHD.Location = new System.Drawing.Point(16, 222); this.lblHD.Text = "Hạn dùng:";
            this.dtpHanDung.CustomFormat = "dd/MM/yyyy"; this.dtpHanDung.Format = System.Windows.Forms.DateTimePickerFormat.Custom; this.dtpHanDung.Location = new System.Drawing.Point(16, 244); this.dtpHanDung.Size = new System.Drawing.Size(284, 25);
            this.lblSL.AutoSize = true; this.lblSL.Location = new System.Drawing.Point(16, 284); this.lblSL.Text = "Số lượng nhập:";
            this.numSoLuong.Location = new System.Drawing.Point(16, 306); this.numSoLuong.Minimum = 1; this.numSoLuong.Maximum = 100000; this.numSoLuong.Value = 50; this.numSoLuong.Size = new System.Drawing.Size(284, 25);
            this.btnNhap.Location = new System.Drawing.Point(16, 360); this.btnNhap.Size = new System.Drawing.Size(170, 38); this.btnNhap.Text = "Nhập kho"; this.btnNhap.UseVisualStyleBackColor = true;
            this.btnNhap.Click += new System.EventHandler(this.btnNhap_Click);
            this.btnDong.Location = new System.Drawing.Point(196, 360); this.btnDong.Size = new System.Drawing.Size(104, 38); this.btnDong.Text = "Đóng"; this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);

            this.dgv.AllowUserToAddRows = false; this.dgv.AllowUserToDeleteRows = false; this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.BackgroundColor = System.Drawing.Color.White; this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv.ReadOnly = true; this.dgv.RowHeadersVisible = false; this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(960, 520);
            this.Controls.Add(this.dgv); this.Controls.Add(this.grp);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FormNhapKho"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Nhập kho thuốc";
            this.Load += new System.EventHandler(this.FormNhapKho_Load);
            this.grp.ResumeLayout(false); this.grp.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox grp;
        private System.Windows.Forms.Label lblThuoc, lblNCC, lblNN, lblHD, lblSL;
        private System.Windows.Forms.ComboBox cboThuoc, cboNCC;
        private System.Windows.Forms.DateTimePicker dtpNgayNhap, dtpHanDung;
        private System.Windows.Forms.NumericUpDown numSoLuong;
        private System.Windows.Forms.Button btnNhap, btnDong;
        private System.Windows.Forms.DataGridView dgv;
    }
}
