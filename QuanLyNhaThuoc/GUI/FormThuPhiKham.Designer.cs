namespace QuanLyNhaThuoc.GUI
{
    partial class FormThuPhiKham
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
            this.chkChuaThu = new System.Windows.Forms.CheckBox();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.pnBottom = new System.Windows.Forms.Panel();
            this.btnThuPhi = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.pnTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.pnBottom.SuspendLayout();
            this.SuspendLayout();

            this.pnTop.Controls.Add(this.chkChuaThu);
            this.pnTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnTop.Size = new System.Drawing.Size(920, 44);
            this.chkChuaThu.AutoSize = true; this.chkChuaThu.Checked = true; this.chkChuaThu.Location = new System.Drawing.Point(14, 12);
            this.chkChuaThu.Text = "Chỉ hiện phiếu chưa thu phí"; this.chkChuaThu.UseVisualStyleBackColor = true;
            this.chkChuaThu.CheckedChanged += new System.EventHandler(this.chkChuaThu_CheckedChanged);

            this.dgv.AllowUserToAddRows = false; this.dgv.AllowUserToDeleteRows = false; this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.BackgroundColor = System.Drawing.Color.White; this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv.MultiSelect = false; this.dgv.ReadOnly = true; this.dgv.RowHeadersVisible = false;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.pnBottom.Controls.Add(this.btnThuPhi);
            this.pnBottom.Controls.Add(this.btnDong);
            this.pnBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnBottom.Size = new System.Drawing.Size(920, 56);
            this.btnThuPhi.Location = new System.Drawing.Point(620, 10); this.btnThuPhi.Size = new System.Drawing.Size(160, 36); this.btnThuPhi.Text = "Xác nhận thu phí"; this.btnThuPhi.UseVisualStyleBackColor = true;
            this.btnThuPhi.Click += new System.EventHandler(this.btnThuPhi_Click);
            this.btnDong.Location = new System.Drawing.Point(790, 10); this.btnDong.Size = new System.Drawing.Size(110, 36); this.btnDong.Text = "Đóng"; this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(920, 520);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.pnBottom);
            this.Controls.Add(this.pnTop);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FormThuPhiKham";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thu phí khám bệnh";
            this.Load += new System.EventHandler(this.FormThuPhiKham_Load);
            this.pnTop.ResumeLayout(false);
            this.pnTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.pnBottom.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnTop;
        private System.Windows.Forms.CheckBox chkChuaThu;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Panel pnBottom;
        private System.Windows.Forms.Button btnThuPhi;
        private System.Windows.Forms.Button btnDong;
    }
}
