namespace QuanLyNhaThuoc.GUI
{
    partial class FormHoaDon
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
            this.dgvHD = new System.Windows.Forms.DataGridView();
            this.dgvChiTiet = new System.Windows.Forms.DataGridView();
            this.pnBottom = new System.Windows.Forms.Panel();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnHuyHD = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.split)).BeginInit();
            this.split.Panel1.SuspendLayout(); this.split.Panel2.SuspendLayout(); this.split.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHD)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            this.pnBottom.SuspendLayout(); this.SuspendLayout();

            this.split.Dock = System.Windows.Forms.DockStyle.Fill;
            this.split.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.split.Panel1.Controls.Add(this.dgvHD);
            this.split.Panel2.Controls.Add(this.dgvChiTiet);
            this.split.SplitterDistance = 260;

            this.dgvHD.AllowUserToAddRows = false; this.dgvHD.AllowUserToDeleteRows = false; this.dgvHD.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHD.BackgroundColor = System.Drawing.Color.White; this.dgvHD.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHD.MultiSelect = false; this.dgvHD.ReadOnly = true; this.dgvHD.RowHeadersVisible = false;
            this.dgvHD.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHD.SelectionChanged += new System.EventHandler(this.dgvHD_SelectionChanged);

            this.dgvChiTiet.AllowUserToAddRows = false; this.dgvChiTiet.AllowUserToDeleteRows = false; this.dgvChiTiet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiTiet.BackgroundColor = System.Drawing.Color.White; this.dgvChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChiTiet.ReadOnly = true; this.dgvChiTiet.RowHeadersVisible = false;

            this.pnBottom.Controls.Add(this.btnLamMoi); this.pnBottom.Controls.Add(this.btnHuyHD); this.pnBottom.Controls.Add(this.btnDong);
            this.pnBottom.Dock = System.Windows.Forms.DockStyle.Bottom; this.pnBottom.Size = new System.Drawing.Size(960, 56);
            this.btnLamMoi.Location = new System.Drawing.Point(500, 10); this.btnLamMoi.Size = new System.Drawing.Size(120, 36); this.btnLamMoi.Text = "Làm mới"; this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            this.btnHuyHD.Location = new System.Drawing.Point(630, 10); this.btnHuyHD.Size = new System.Drawing.Size(200, 36); this.btnHuyHD.Text = "Hủy hóa đơn & Hoàn kho"; this.btnHuyHD.UseVisualStyleBackColor = true;
            this.btnHuyHD.Click += new System.EventHandler(this.btnHuyHD_Click);
            this.btnDong.Location = new System.Drawing.Point(840, 10); this.btnDong.Size = new System.Drawing.Size(100, 36); this.btnDong.Text = "Đóng"; this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(960, 560);
            this.Controls.Add(this.split); this.Controls.Add(this.pnBottom);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FormHoaDon"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Quản lý & Hủy hóa đơn";
            this.Load += new System.EventHandler(this.FormHoaDon_Load);
            this.split.Panel1.ResumeLayout(false); this.split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.split)).EndInit(); this.split.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHD)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            this.pnBottom.ResumeLayout(false); this.ResumeLayout(false);
        }

        private System.Windows.Forms.SplitContainer split;
        private System.Windows.Forms.DataGridView dgvHD, dgvChiTiet;
        private System.Windows.Forms.Panel pnBottom;
        private System.Windows.Forms.Button btnLamMoi, btnHuyHD, btnDong;
    }
}
