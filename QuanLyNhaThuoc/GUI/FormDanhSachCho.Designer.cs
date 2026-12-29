namespace QuanLyNhaThuoc.GUI
{
    partial class FormDanhSachCho
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnTop = new System.Windows.Forms.Panel();
            this.lblTT = new System.Windows.Forms.Label();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.chkLocNgay = new System.Windows.Forms.CheckBox();
            this.dtpNgay = new System.Windows.Forms.DateTimePicker();
            this.btnLoc = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.pnBottom = new System.Windows.Forms.Panel();
            this.lblCD = new System.Windows.Forms.Label();
            this.txtChanDoan = new System.Windows.Forms.TextBox();
            this.btnHoanTat = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.pnTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.pnBottom.SuspendLayout();
            this.SuspendLayout();
            // pnTop
            this.pnTop.Controls.Add(this.lblTT);
            this.pnTop.Controls.Add(this.cboTrangThai);
            this.pnTop.Controls.Add(this.chkLocNgay);
            this.pnTop.Controls.Add(this.dtpNgay);
            this.pnTop.Controls.Add(this.btnLoc);
            this.pnTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnTop.Size = new System.Drawing.Size(960, 48);
            this.lblTT.AutoSize = true; this.lblTT.Location = new System.Drawing.Point(12, 15); this.lblTT.Text = "Trạng thái:";
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.Items.AddRange(new object[] { "Tất cả", "Đang khám", "Hoàn tất", "Đã hủy" });
            this.cboTrangThai.Location = new System.Drawing.Point(92, 11); this.cboTrangThai.Size = new System.Drawing.Size(140, 25);
            this.chkLocNgay.AutoSize = true; this.chkLocNgay.Location = new System.Drawing.Point(252, 13); this.chkLocNgay.Text = "Lọc ngày:";
            this.dtpNgay.CustomFormat = "dd/MM/yyyy"; this.dtpNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgay.Location = new System.Drawing.Point(340, 11); this.dtpNgay.Size = new System.Drawing.Size(130, 25);
            this.btnLoc.Location = new System.Drawing.Point(486, 8); this.btnLoc.Size = new System.Drawing.Size(95, 32); this.btnLoc.Text = "Lọc / Tải lại"; this.btnLoc.UseVisualStyleBackColor = true;
            this.btnLoc.Click += new System.EventHandler(this.btnLoc_Click);
            // dgv
            this.dgv.AllowUserToAddRows = false; this.dgv.AllowUserToDeleteRows = false; this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.BackgroundColor = System.Drawing.Color.White; this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv.MultiSelect = false; this.dgv.ReadOnly = true; this.dgv.RowHeadersVisible = false;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // pnBottom
            this.pnBottom.Controls.Add(this.lblCD);
            this.pnBottom.Controls.Add(this.txtChanDoan);
            this.pnBottom.Controls.Add(this.btnHoanTat);
            this.pnBottom.Controls.Add(this.btnHuy);
            this.pnBottom.Controls.Add(this.btnDong);
            this.pnBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnBottom.Size = new System.Drawing.Size(960, 56);
            this.lblCD.AutoSize = true; this.lblCD.Location = new System.Drawing.Point(12, 18); this.lblCD.Text = "Chẩn đoán cập nhật:";
            this.txtChanDoan.Location = new System.Drawing.Point(155, 14); this.txtChanDoan.Size = new System.Drawing.Size(340, 25);
            this.btnHoanTat.Location = new System.Drawing.Point(515, 10); this.btnHoanTat.Size = new System.Drawing.Size(150, 36); this.btnHoanTat.Text = "Đánh dấu Hoàn tất"; this.btnHoanTat.UseVisualStyleBackColor = true;
            this.btnHoanTat.Click += new System.EventHandler(this.btnHoanTat_Click);
            this.btnHuy.Location = new System.Drawing.Point(675, 10); this.btnHuy.Size = new System.Drawing.Size(130, 36); this.btnHuy.Text = "Hủy phiếu"; this.btnHuy.UseVisualStyleBackColor = true;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            this.btnDong.Location = new System.Drawing.Point(815, 10); this.btnDong.Size = new System.Drawing.Size(120, 36); this.btnDong.Text = "Đóng"; this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // FormDanhSachCho
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(960, 540);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.pnBottom);
            this.Controls.Add(this.pnTop);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FormDanhSachCho";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Danh sách chờ khám";
            this.Load += new System.EventHandler(this.FormDanhSachCho_Load);
            this.pnTop.ResumeLayout(false);
            this.pnTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.pnBottom.ResumeLayout(false);
            this.pnBottom.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnTop;
        private System.Windows.Forms.Label lblTT;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.CheckBox chkLocNgay;
        private System.Windows.Forms.DateTimePicker dtpNgay;
        private System.Windows.Forms.Button btnLoc;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Panel pnBottom;
        private System.Windows.Forms.Label lblCD;
        private System.Windows.Forms.TextBox txtChanDoan;
        private System.Windows.Forms.Button btnHoanTat;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnDong;
    }
}
