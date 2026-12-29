namespace QuanLyNhaThuoc.GUI
{
    partial class FormKeDon
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnTop = new System.Windows.Forms.Panel();
            this.lblPK = new System.Windows.Forms.Label();
            this.cboPhieuKham = new System.Windows.Forms.ComboBox();
            this.lblThuoc = new System.Windows.Forms.Label();
            this.cboThuoc = new System.Windows.Forms.ComboBox();
            this.lblSL = new System.Windows.Forms.Label();
            this.numSoLuong = new System.Windows.Forms.NumericUpDown();
            this.lblLD = new System.Windows.Forms.Label();
            this.txtLieuDung = new System.Windows.Forms.TextBox();
            this.btnThemThuoc = new System.Windows.Forms.Button();
            this.btnXoaDong = new System.Windows.Forms.Button();
            this.dgvChiTiet = new System.Windows.Forms.DataGridView();
            this.pnBottom = new System.Windows.Forms.Panel();
            this.btnLuuDon = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.pnTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            this.pnBottom.SuspendLayout();
            this.SuspendLayout();

            this.pnTop.Controls.Add(this.lblPK);
            this.pnTop.Controls.Add(this.cboPhieuKham);
            this.pnTop.Controls.Add(this.lblThuoc);
            this.pnTop.Controls.Add(this.cboThuoc);
            this.pnTop.Controls.Add(this.lblSL);
            this.pnTop.Controls.Add(this.numSoLuong);
            this.pnTop.Controls.Add(this.lblLD);
            this.pnTop.Controls.Add(this.txtLieuDung);
            this.pnTop.Controls.Add(this.btnThemThuoc);
            this.pnTop.Controls.Add(this.btnXoaDong);
            this.pnTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnTop.Size = new System.Drawing.Size(920, 120);

            this.lblPK.AutoSize = true; this.lblPK.Location = new System.Drawing.Point(14, 18); this.lblPK.Text = "Phiếu khám (chưa kê đơn):";
            this.cboPhieuKham.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cboPhieuKham.Location = new System.Drawing.Point(200, 14); this.cboPhieuKham.Size = new System.Drawing.Size(420, 25);

            this.lblThuoc.AutoSize = true; this.lblThuoc.Location = new System.Drawing.Point(14, 58); this.lblThuoc.Text = "Thuốc:";
            this.cboThuoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cboThuoc.Location = new System.Drawing.Point(72, 54); this.cboThuoc.Size = new System.Drawing.Size(280, 25);

            this.lblSL.AutoSize = true; this.lblSL.Location = new System.Drawing.Point(368, 58); this.lblSL.Text = "SL:";
            this.numSoLuong.Location = new System.Drawing.Point(400, 54); this.numSoLuong.Minimum = 1; this.numSoLuong.Maximum = 999; this.numSoLuong.Value = 1; this.numSoLuong.Size = new System.Drawing.Size(80, 25);

            this.lblLD.AutoSize = true; this.lblLD.Location = new System.Drawing.Point(496, 58); this.lblLD.Text = "Liều dùng:";
            this.txtLieuDung.Location = new System.Drawing.Point(576, 54); this.txtLieuDung.Size = new System.Drawing.Size(320, 25);

            this.btnThemThuoc.Location = new System.Drawing.Point(14, 84); this.btnThemThuoc.Size = new System.Drawing.Size(140, 30); this.btnThemThuoc.Text = "Thêm vào đơn"; this.btnThemThuoc.UseVisualStyleBackColor = true;
            this.btnThemThuoc.Click += new System.EventHandler(this.btnThemThuoc_Click);

            this.btnXoaDong.Location = new System.Drawing.Point(166, 84); this.btnXoaDong.Size = new System.Drawing.Size(120, 30); this.btnXoaDong.Text = "Xóa dòng chọn"; this.btnXoaDong.UseVisualStyleBackColor = true;
            this.btnXoaDong.Click += new System.EventHandler(this.btnXoaDong_Click);

            this.dgvChiTiet.AllowUserToAddRows = false; this.dgvChiTiet.AllowUserToDeleteRows = false; this.dgvChiTiet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiTiet.BackgroundColor = System.Drawing.Color.White; this.dgvChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChiTiet.ReadOnly = true; this.dgvChiTiet.RowHeadersVisible = false; this.dgvChiTiet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.pnBottom.Controls.Add(this.btnLuuDon);
            this.pnBottom.Controls.Add(this.btnDong);
            this.pnBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnBottom.Size = new System.Drawing.Size(920, 56);

            this.btnLuuDon.Location = new System.Drawing.Point(620, 10); this.btnLuuDon.Size = new System.Drawing.Size(160, 36); this.btnLuuDon.Text = "Lưu đơn thuốc"; this.btnLuuDon.UseVisualStyleBackColor = true;
            this.btnLuuDon.Click += new System.EventHandler(this.btnLuuDon_Click);
            this.btnDong.Location = new System.Drawing.Point(790, 10); this.btnDong.Size = new System.Drawing.Size(110, 36); this.btnDong.Text = "Đóng"; this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(920, 540);
            this.Controls.Add(this.dgvChiTiet);
            this.Controls.Add(this.pnBottom);
            this.Controls.Add(this.pnTop);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FormKeDon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Kê đơn thuốc";
            this.Load += new System.EventHandler(this.FormKeDon_Load);
            this.pnTop.ResumeLayout(false);
            this.pnTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            this.pnBottom.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnTop;
        private System.Windows.Forms.Label lblPK;
        private System.Windows.Forms.ComboBox cboPhieuKham;
        private System.Windows.Forms.Label lblThuoc;
        private System.Windows.Forms.ComboBox cboThuoc;
        private System.Windows.Forms.Label lblSL;
        private System.Windows.Forms.NumericUpDown numSoLuong;
        private System.Windows.Forms.Label lblLD;
        private System.Windows.Forms.TextBox txtLieuDung;
        private System.Windows.Forms.Button btnThemThuoc;
        private System.Windows.Forms.Button btnXoaDong;
        private System.Windows.Forms.DataGridView dgvChiTiet;
        private System.Windows.Forms.Panel pnBottom;
        private System.Windows.Forms.Button btnLuuDon;
        private System.Windows.Forms.Button btnDong;
    }
}
