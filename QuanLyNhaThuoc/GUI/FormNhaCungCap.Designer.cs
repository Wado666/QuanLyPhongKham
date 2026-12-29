namespace QuanLyNhaThuoc.GUI
{
    partial class FormNhaCungCap
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgv = new System.Windows.Forms.DataGridView();
            this.grp = new System.Windows.Forms.GroupBox();
            this.lblMa = new System.Windows.Forms.Label(); this.txtMa = new System.Windows.Forms.TextBox();
            this.lblTen = new System.Windows.Forms.Label(); this.txtTen = new System.Windows.Forms.TextBox();
            this.lblSDT = new System.Windows.Forms.Label(); this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblDC = new System.Windows.Forms.Label(); this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.btnThem = new System.Windows.Forms.Button(); this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button(); this.btnMoi = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.grp.SuspendLayout();
            this.SuspendLayout();

            this.grp.Dock = System.Windows.Forms.DockStyle.Right; this.grp.Size = new System.Drawing.Size(320, 500); this.grp.Text = "Thông tin nhà cung cấp";
            this.grp.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblMa, this.txtMa, this.lblTen, this.txtTen, this.lblSDT, this.txtSDT, this.lblDC, this.txtDiaChi,
                this.btnThem, this.btnSua, this.btnXoa, this.btnMoi });
            this.lblMa.AutoSize = true; this.lblMa.Location = new System.Drawing.Point(16, 36); this.lblMa.Text = "Mã NCC:";
            this.txtMa.Location = new System.Drawing.Point(16, 58); this.txtMa.ReadOnly = true; this.txtMa.Size = new System.Drawing.Size(284, 25);
            this.lblTen.AutoSize = true; this.lblTen.Location = new System.Drawing.Point(16, 98); this.lblTen.Text = "Tên nhà cung cấp:";
            this.txtTen.Location = new System.Drawing.Point(16, 120); this.txtTen.Size = new System.Drawing.Size(284, 25);
            this.lblSDT.AutoSize = true; this.lblSDT.Location = new System.Drawing.Point(16, 160); this.lblSDT.Text = "Số điện thoại:";
            this.txtSDT.Location = new System.Drawing.Point(16, 182); this.txtSDT.MaxLength = 10; this.txtSDT.Size = new System.Drawing.Size(284, 25);
            this.lblDC.AutoSize = true; this.lblDC.Location = new System.Drawing.Point(16, 222); this.lblDC.Text = "Địa chỉ:";
            this.txtDiaChi.Location = new System.Drawing.Point(16, 244); this.txtDiaChi.Multiline = true; this.txtDiaChi.Size = new System.Drawing.Size(284, 70);
            this.btnThem.Location = new System.Drawing.Point(16, 336); this.btnThem.Size = new System.Drawing.Size(136, 36); this.btnThem.Text = "Thêm mới"; this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            this.btnSua.Location = new System.Drawing.Point(164, 336); this.btnSua.Size = new System.Drawing.Size(136, 36); this.btnSua.Text = "Cập nhật"; this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            this.btnXoa.Location = new System.Drawing.Point(16, 382); this.btnXoa.Size = new System.Drawing.Size(136, 36); this.btnXoa.Text = "Xóa"; this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            this.btnMoi.Location = new System.Drawing.Point(164, 382); this.btnMoi.Size = new System.Drawing.Size(136, 36); this.btnMoi.Text = "Làm mới"; this.btnMoi.UseVisualStyleBackColor = true;
            this.btnMoi.Click += new System.EventHandler(this.btnMoi_Click);

            this.dgv.AllowUserToAddRows = false; this.dgv.AllowUserToDeleteRows = false; this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.BackgroundColor = System.Drawing.Color.White; this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv.MultiSelect = false; this.dgv.ReadOnly = true; this.dgv.RowHeadersVisible = false;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.SelectionChanged += new System.EventHandler(this.dgv_SelectionChanged);

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(920, 500);
            this.Controls.Add(this.dgv); this.Controls.Add(this.grp);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FormNhaCungCap"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Quản lý nhà cung cấp";
            this.Load += new System.EventHandler(this.FormNhaCungCap_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.grp.ResumeLayout(false); this.grp.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView dgv; private System.Windows.Forms.GroupBox grp;
        private System.Windows.Forms.Label lblMa, lblTen, lblSDT, lblDC;
        private System.Windows.Forms.TextBox txtMa, txtTen, txtSDT, txtDiaChi;
        private System.Windows.Forms.Button btnThem, btnSua, btnXoa, btnMoi;
    }
}
