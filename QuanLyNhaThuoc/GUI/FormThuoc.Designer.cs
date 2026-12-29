namespace QuanLyNhaThuoc.GUI
{
    partial class FormThuoc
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
            this.lblTim = new System.Windows.Forms.Label();
            this.txtTim = new System.Windows.Forms.TextBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.grp = new System.Windows.Forms.GroupBox();
            this.lblMa = new System.Windows.Forms.Label(); this.txtMa = new System.Windows.Forms.TextBox();
            this.lblTen = new System.Windows.Forms.Label(); this.txtTen = new System.Windows.Forms.TextBox();
            this.lblHL = new System.Windows.Forms.Label(); this.txtHamLuong = new System.Windows.Forms.TextBox();
            this.lblGia = new System.Windows.Forms.Label(); this.numGia = new System.Windows.Forms.NumericUpDown();
            this.lblNhom = new System.Windows.Forms.Label(); this.cboNhom = new System.Windows.Forms.ComboBox();
            this.lblDVT = new System.Windows.Forms.Label(); this.cboDVT = new System.Windows.Forms.ComboBox();
            this.btnThem = new System.Windows.Forms.Button(); this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button(); this.btnMoi = new System.Windows.Forms.Button();
            this.pnTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.grp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGia)).BeginInit();
            this.SuspendLayout();

            this.pnTop.Controls.Add(this.lblTim); this.pnTop.Controls.Add(this.txtTim); this.pnTop.Controls.Add(this.btnTim);
            this.pnTop.Dock = System.Windows.Forms.DockStyle.Top; this.pnTop.Size = new System.Drawing.Size(960, 48);
            this.lblTim.AutoSize = true; this.lblTim.Location = new System.Drawing.Point(12, 15); this.lblTim.Text = "Tìm thuốc:";
            this.txtTim.Location = new System.Drawing.Point(92, 11); this.txtTim.Size = new System.Drawing.Size(260, 25);
            this.btnTim.Location = new System.Drawing.Point(366, 8); this.btnTim.Size = new System.Drawing.Size(90, 32); this.btnTim.Text = "Tìm"; this.btnTim.UseVisualStyleBackColor = true;
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);

            this.grp.Dock = System.Windows.Forms.DockStyle.Right; this.grp.Size = new System.Drawing.Size(320, 500); this.grp.Text = "Thông tin thuốc";
            this.grp.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblMa, this.txtMa, this.lblTen, this.txtTen, this.lblHL, this.txtHamLuong,
                this.lblGia, this.numGia, this.lblNhom, this.cboNhom, this.lblDVT, this.cboDVT,
                this.btnThem, this.btnSua, this.btnXoa, this.btnMoi });
            this.lblMa.AutoSize = true; this.lblMa.Location = new System.Drawing.Point(16, 36); this.lblMa.Text = "Mã thuốc:";
            this.txtMa.Location = new System.Drawing.Point(16, 58); this.txtMa.ReadOnly = true; this.txtMa.Size = new System.Drawing.Size(284, 25);
            this.lblTen.AutoSize = true; this.lblTen.Location = new System.Drawing.Point(16, 94); this.lblTen.Text = "Tên thuốc:";
            this.txtTen.Location = new System.Drawing.Point(16, 116); this.txtTen.Size = new System.Drawing.Size(284, 25);
            this.lblHL.AutoSize = true; this.lblHL.Location = new System.Drawing.Point(16, 152); this.lblHL.Text = "Hàm lượng:";
            this.txtHamLuong.Location = new System.Drawing.Point(16, 174); this.txtHamLuong.Size = new System.Drawing.Size(284, 25);
            this.lblGia.AutoSize = true; this.lblGia.Location = new System.Drawing.Point(16, 210); this.lblGia.Text = "Giá bán (VNĐ):";
            this.numGia.Location = new System.Drawing.Point(16, 232); this.numGia.Maximum = 100000000; this.numGia.Increment = 500; this.numGia.Size = new System.Drawing.Size(284, 25);
            this.lblNhom.AutoSize = true; this.lblNhom.Location = new System.Drawing.Point(16, 268); this.lblNhom.Text = "Nhóm thuốc:";
            this.cboNhom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cboNhom.Location = new System.Drawing.Point(16, 290); this.cboNhom.Size = new System.Drawing.Size(284, 25);
            this.lblDVT.AutoSize = true; this.lblDVT.Location = new System.Drawing.Point(16, 326); this.lblDVT.Text = "Đơn vị tính:";
            this.cboDVT.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cboDVT.Location = new System.Drawing.Point(16, 348); this.cboDVT.Size = new System.Drawing.Size(284, 25);
            this.btnThem.Location = new System.Drawing.Point(16, 392); this.btnThem.Size = new System.Drawing.Size(136, 36); this.btnThem.Text = "Thêm mới"; this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            this.btnSua.Location = new System.Drawing.Point(164, 392); this.btnSua.Size = new System.Drawing.Size(136, 36); this.btnSua.Text = "Cập nhật"; this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            this.btnXoa.Location = new System.Drawing.Point(16, 438); this.btnXoa.Size = new System.Drawing.Size(136, 36); this.btnXoa.Text = "Xóa"; this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            this.btnMoi.Location = new System.Drawing.Point(164, 438); this.btnMoi.Size = new System.Drawing.Size(136, 36); this.btnMoi.Text = "Làm mới"; this.btnMoi.UseVisualStyleBackColor = true;
            this.btnMoi.Click += new System.EventHandler(this.btnMoi_Click);

            this.dgv.AllowUserToAddRows = false; this.dgv.AllowUserToDeleteRows = false; this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.BackgroundColor = System.Drawing.Color.White; this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv.MultiSelect = false; this.dgv.ReadOnly = true; this.dgv.RowHeadersVisible = false;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.SelectionChanged += new System.EventHandler(this.dgv_SelectionChanged);

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(960, 548);
            this.Controls.Add(this.dgv); this.Controls.Add(this.grp); this.Controls.Add(this.pnTop);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FormThuoc"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Danh mục thuốc";
            this.Load += new System.EventHandler(this.FormThuoc_Load);
            this.pnTop.ResumeLayout(false); this.pnTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.grp.ResumeLayout(false); this.grp.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGia)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnTop; private System.Windows.Forms.Label lblTim; private System.Windows.Forms.TextBox txtTim; private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.DataGridView dgv; private System.Windows.Forms.GroupBox grp;
        private System.Windows.Forms.Label lblMa, lblTen, lblHL, lblGia, lblNhom, lblDVT;
        private System.Windows.Forms.TextBox txtMa, txtTen, txtHamLuong; private System.Windows.Forms.NumericUpDown numGia;
        private System.Windows.Forms.ComboBox cboNhom, cboDVT;
        private System.Windows.Forms.Button btnThem, btnSua, btnXoa, btnMoi;
    }
}
