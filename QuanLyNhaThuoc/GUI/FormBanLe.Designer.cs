namespace QuanLyNhaThuoc.GUI
{
    partial class FormBanLe
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.split = new System.Windows.Forms.SplitContainer();
            this.grpThuoc = new System.Windows.Forms.GroupBox(); this.dgvThuoc = new System.Windows.Forms.DataGridView();
            this.pnAdd = new System.Windows.Forms.Panel(); this.lblSL = new System.Windows.Forms.Label();
            this.numSL = new System.Windows.Forms.NumericUpDown(); this.btnThemVaoGio = new System.Windows.Forms.Button();
            this.grpGio = new System.Windows.Forms.GroupBox(); this.dgvGio = new System.Windows.Forms.DataGridView();
            this.pnBottom = new System.Windows.Forms.Panel(); this.lblTong = new System.Windows.Forms.Label();
            this.btnXoaGio = new System.Windows.Forms.Button(); this.btnThanhToan = new System.Windows.Forms.Button(); this.btnDong = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.split)).BeginInit();
            this.split.Panel1.SuspendLayout(); this.split.Panel2.SuspendLayout(); this.split.SuspendLayout();
            this.grpThuoc.SuspendLayout(); ((System.ComponentModel.ISupportInitialize)(this.dgvThuoc)).BeginInit();
            this.pnAdd.SuspendLayout(); ((System.ComponentModel.ISupportInitialize)(this.numSL)).BeginInit();
            this.grpGio.SuspendLayout(); ((System.ComponentModel.ISupportInitialize)(this.dgvGio)).BeginInit();
            this.pnBottom.SuspendLayout(); this.SuspendLayout();

            this.split.Dock = System.Windows.Forms.DockStyle.Fill;
            this.split.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.split.Panel1.Controls.Add(this.grpThuoc);
            this.split.Panel2.Controls.Add(this.grpGio);
            this.split.SplitterDistance = 260;

            this.grpThuoc.Controls.Add(this.dgvThuoc); this.grpThuoc.Controls.Add(this.pnAdd);
            this.grpThuoc.Dock = System.Windows.Forms.DockStyle.Fill; this.grpThuoc.Text = "Danh sách thuốc (tồn còn hạn)";
            this.dgvThuoc.AllowUserToAddRows = false; this.dgvThuoc.AllowUserToDeleteRows = false; this.dgvThuoc.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvThuoc.BackgroundColor = System.Drawing.Color.White; this.dgvThuoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvThuoc.MultiSelect = false; this.dgvThuoc.ReadOnly = true; this.dgvThuoc.RowHeadersVisible = false;
            this.dgvThuoc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.pnAdd.Controls.Add(this.lblSL); this.pnAdd.Controls.Add(this.numSL); this.pnAdd.Controls.Add(this.btnThemVaoGio);
            this.pnAdd.Dock = System.Windows.Forms.DockStyle.Bottom; this.pnAdd.Size = new System.Drawing.Size(960, 44);
            this.lblSL.AutoSize = true; this.lblSL.Location = new System.Drawing.Point(12, 13); this.lblSL.Text = "Số lượng:";
            this.numSL.Location = new System.Drawing.Point(88, 9); this.numSL.Minimum = 1; this.numSL.Maximum = 9999; this.numSL.Value = 1; this.numSL.Size = new System.Drawing.Size(90, 25);
            this.btnThemVaoGio.Location = new System.Drawing.Point(194, 6); this.btnThemVaoGio.Size = new System.Drawing.Size(160, 32); this.btnThemVaoGio.Text = "Thêm vào giỏ hàng"; this.btnThemVaoGio.UseVisualStyleBackColor = true;
            this.btnThemVaoGio.Click += new System.EventHandler(this.btnThemVaoGio_Click);

            this.grpGio.Controls.Add(this.dgvGio);
            this.grpGio.Dock = System.Windows.Forms.DockStyle.Fill; this.grpGio.Text = "Giỏ hàng bán lẻ (tự cộng dồn khi chọn trùng)";
            this.dgvGio.AllowUserToAddRows = false; this.dgvGio.AllowUserToDeleteRows = false; this.dgvGio.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGio.BackgroundColor = System.Drawing.Color.White; this.dgvGio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvGio.MultiSelect = false; this.dgvGio.ReadOnly = true; this.dgvGio.RowHeadersVisible = false;
            this.dgvGio.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.pnBottom.Controls.Add(this.lblTong); this.pnBottom.Controls.Add(this.btnXoaGio);
            this.pnBottom.Controls.Add(this.btnThanhToan); this.pnBottom.Controls.Add(this.btnDong);
            this.pnBottom.Dock = System.Windows.Forms.DockStyle.Bottom; this.pnBottom.Size = new System.Drawing.Size(960, 56);
            this.lblTong.AutoSize = true; this.lblTong.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTong.ForeColor = System.Drawing.Color.DarkGreen; this.lblTong.Location = new System.Drawing.Point(14, 16); this.lblTong.Text = "Tổng tiền: 0 VNĐ";
            this.btnXoaGio.Location = new System.Drawing.Point(490, 10); this.btnXoaGio.Size = new System.Drawing.Size(140, 36); this.btnXoaGio.Text = "Xóa dòng giỏ"; this.btnXoaGio.UseVisualStyleBackColor = true;
            this.btnXoaGio.Click += new System.EventHandler(this.btnXoaGio_Click);
            this.btnThanhToan.Location = new System.Drawing.Point(640, 10); this.btnThanhToan.Size = new System.Drawing.Size(190, 36); this.btnThanhToan.Text = "Thanh toán & Lập HĐ"; this.btnThanhToan.UseVisualStyleBackColor = true;
            this.btnThanhToan.Click += new System.EventHandler(this.btnThanhToan_Click);
            this.btnDong.Location = new System.Drawing.Point(840, 10); this.btnDong.Size = new System.Drawing.Size(100, 36); this.btnDong.Text = "Đóng"; this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(960, 580);
            this.Controls.Add(this.split); this.Controls.Add(this.pnBottom);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FormBanLe"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Bán lẻ thuốc (trừ lô FEFO)";
            this.Load += new System.EventHandler(this.FormBanLe_Load);
            this.split.Panel1.ResumeLayout(false); this.split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.split)).EndInit(); this.split.ResumeLayout(false);
            this.grpThuoc.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.dgvThuoc)).EndInit();
            this.pnAdd.ResumeLayout(false); this.pnAdd.PerformLayout(); ((System.ComponentModel.ISupportInitialize)(this.numSL)).EndInit();
            this.grpGio.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.dgvGio)).EndInit();
            this.pnBottom.ResumeLayout(false); this.pnBottom.PerformLayout(); this.ResumeLayout(false);
        }

        private System.Windows.Forms.SplitContainer split;
        private System.Windows.Forms.GroupBox grpThuoc, grpGio;
        private System.Windows.Forms.DataGridView dgvThuoc, dgvGio;
        private System.Windows.Forms.Panel pnAdd, pnBottom;
        private System.Windows.Forms.Label lblSL, lblTong;
        private System.Windows.Forms.NumericUpDown numSL;
        private System.Windows.Forms.Button btnThemVaoGio, btnXoaGio, btnThanhToan, btnDong;
    }
}
