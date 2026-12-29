namespace QuanLyNhaThuoc.GUI
{
    partial class FormNhatKy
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
            this.lblTu = new System.Windows.Forms.Label(); this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDen = new System.Windows.Forms.Label(); this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.lblTim = new System.Windows.Forms.Label(); this.txtTim = new System.Windows.Forms.TextBox();
            this.btnXem = new System.Windows.Forms.Button(); this.btnDong = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.lblTong = new System.Windows.Forms.Label();
            this.pnTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();

            this.pnTop.Dock = System.Windows.Forms.DockStyle.Top; this.pnTop.Size = new System.Drawing.Size(960, 50);
            this.pnTop.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTu, this.dtpTuNgay, this.lblDen, this.dtpDenNgay, this.lblTim, this.txtTim, this.btnXem, this.btnDong });
            this.lblTu.AutoSize = true; this.lblTu.Location = new System.Drawing.Point(12, 16); this.lblTu.Text = "Từ ngày:";
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy"; this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(78, 12); this.dtpTuNgay.Size = new System.Drawing.Size(120, 25);
            this.lblDen.AutoSize = true; this.lblDen.Location = new System.Drawing.Point(210, 16); this.lblDen.Text = "Đến ngày:";
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy"; this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(284, 12); this.dtpDenNgay.Size = new System.Drawing.Size(120, 25);
            this.lblTim.AutoSize = true; this.lblTim.Location = new System.Drawing.Point(416, 16); this.lblTim.Text = "Từ khóa:";
            this.txtTim.Location = new System.Drawing.Point(480, 12); this.txtTim.Size = new System.Drawing.Size(220, 25);
            this.btnXem.Location = new System.Drawing.Point(716, 9); this.btnXem.Size = new System.Drawing.Size(110, 32); this.btnXem.Text = "Lọc nhật ký"; this.btnXem.UseVisualStyleBackColor = true;
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            this.btnDong.Location = new System.Drawing.Point(836, 9); this.btnDong.Size = new System.Drawing.Size(100, 32); this.btnDong.Text = "Đóng"; this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);

            this.dgv.AllowUserToAddRows = false; this.dgv.AllowUserToDeleteRows = false;
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.BackgroundColor = System.Drawing.Color.White; this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv.ReadOnly = true; this.dgv.RowHeadersVisible = false; this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.lblTong.Dock = System.Windows.Forms.DockStyle.Bottom; this.lblTong.Height = 28;
            this.lblTong.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; this.lblTong.Text = "Tổng bản ghi hiển thị: 0";

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(960, 540);
            this.Controls.Add(this.dgv); this.Controls.Add(this.lblTong); this.Controls.Add(this.pnTop);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FormNhatKy"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Nhật ký hoạt động (Audit Log)";
            this.Load += new System.EventHandler(this.FormNhatKy_Load);
            this.pnTop.ResumeLayout(false); this.pnTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnTop;
        private System.Windows.Forms.Label lblTu, lblDen, lblTim, lblTong;
        private System.Windows.Forms.DateTimePicker dtpTuNgay, dtpDenNgay;
        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.Button btnXem, btnDong;
        private System.Windows.Forms.DataGridView dgv;
    }
}
