namespace QuanLyNhaThuoc.GUI
{
    partial class FormInDonThuoc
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
            this.dgvDon = new System.Windows.Forms.DataGridView();
            this.dgvChiTiet = new System.Windows.Forms.DataGridView();
            this.lblThongTin = new System.Windows.Forms.Label();
            this.pnBottom = new System.Windows.Forms.Panel();
            this.btnIn = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.split)).BeginInit();
            this.split.Panel1.SuspendLayout();
            this.split.Panel2.SuspendLayout();
            this.split.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            this.pnBottom.SuspendLayout();
            this.SuspendLayout();

            this.split.Dock = System.Windows.Forms.DockStyle.Fill;
            this.split.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.split.Panel1.Controls.Add(this.dgvDon);
            this.split.Panel2.Controls.Add(this.dgvChiTiet);
            this.split.Panel2.Controls.Add(this.lblThongTin);
            this.split.SplitterDistance = 240;

            this.dgvDon.AllowUserToAddRows = false; this.dgvDon.AllowUserToDeleteRows = false; this.dgvDon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDon.BackgroundColor = System.Drawing.Color.White; this.dgvDon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDon.MultiSelect = false; this.dgvDon.ReadOnly = true; this.dgvDon.RowHeadersVisible = false;
            this.dgvDon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDon.SelectionChanged += new System.EventHandler(this.dgvDon_SelectionChanged);

            this.lblThongTin.Dock = System.Windows.Forms.DockStyle.Top; this.lblThongTin.Height = 32; this.lblThongTin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblThongTin.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);

            this.dgvChiTiet.AllowUserToAddRows = false; this.dgvChiTiet.AllowUserToDeleteRows = false; this.dgvChiTiet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiTiet.BackgroundColor = System.Drawing.Color.White; this.dgvChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChiTiet.ReadOnly = true; this.dgvChiTiet.RowHeadersVisible = false;

            this.pnBottom.Controls.Add(this.btnIn);
            this.pnBottom.Controls.Add(this.btnDong);
            this.pnBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnBottom.Size = new System.Drawing.Size(920, 56);

            this.btnIn.Location = new System.Drawing.Point(620, 10); this.btnIn.Size = new System.Drawing.Size(160, 36); this.btnIn.Text = "Xem trước / In đơn"; this.btnIn.UseVisualStyleBackColor = true;
            this.btnIn.Click += new System.EventHandler(this.btnIn_Click);
            this.btnDong.Location = new System.Drawing.Point(790, 10); this.btnDong.Size = new System.Drawing.Size(110, 36); this.btnDong.Text = "Đóng"; this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(920, 560);
            this.Controls.Add(this.split);
            this.Controls.Add(this.pnBottom);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FormInDonThuoc";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Xem và in đơn thuốc";
            this.Load += new System.EventHandler(this.FormInDonThuoc_Load);
            this.split.Panel1.ResumeLayout(false);
            this.split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.split)).EndInit();
            this.split.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            this.pnBottom.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.SplitContainer split;
        private System.Windows.Forms.DataGridView dgvDon;
        private System.Windows.Forms.DataGridView dgvChiTiet;
        private System.Windows.Forms.Label lblThongTin;
        private System.Windows.Forms.Panel pnBottom;
        private System.Windows.Forms.Button btnIn;
        private System.Windows.Forms.Button btnDong;
    }
}
