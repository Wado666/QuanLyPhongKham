namespace QuanLyNhaThuoc.GUI
{
    partial class FormPhieuKham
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
            this.grpNhap = new System.Windows.Forms.GroupBox();
            this.lblBN = new System.Windows.Forms.Label();
            this.cboBenhNhan = new System.Windows.Forms.ComboBox();
            this.lblBS = new System.Windows.Forms.Label();
            this.cboBacSi = new System.Windows.Forms.ComboBox();
            this.lblDV = new System.Windows.Forms.Label();
            this.cboDichVu = new System.Windows.Forms.ComboBox();
            this.lblNgay = new System.Windows.Forms.Label();
            this.dtpNgayKham = new System.Windows.Forms.DateTimePicker();
            this.lblTC = new System.Windows.Forms.Label();
            this.txtTrieuChung = new System.Windows.Forms.TextBox();
            this.lblCD = new System.Windows.Forms.Label();
            this.txtChanDoan = new System.Windows.Forms.TextBox();
            this.btnLap = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.dgvPhieu = new System.Windows.Forms.DataGridView();
            this.grpNhap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieu)).BeginInit();
            this.SuspendLayout();
            // grpNhap
            this.grpNhap.Controls.Add(this.lblBN);
            this.grpNhap.Controls.Add(this.cboBenhNhan);
            this.grpNhap.Controls.Add(this.lblBS);
            this.grpNhap.Controls.Add(this.cboBacSi);
            this.grpNhap.Controls.Add(this.lblDV);
            this.grpNhap.Controls.Add(this.cboDichVu);
            this.grpNhap.Controls.Add(this.lblNgay);
            this.grpNhap.Controls.Add(this.dtpNgayKham);
            this.grpNhap.Controls.Add(this.lblTC);
            this.grpNhap.Controls.Add(this.txtTrieuChung);
            this.grpNhap.Controls.Add(this.lblCD);
            this.grpNhap.Controls.Add(this.txtChanDoan);
            this.grpNhap.Controls.Add(this.btnLap);
            this.grpNhap.Controls.Add(this.btnDong);
            this.grpNhap.Dock = System.Windows.Forms.DockStyle.Left;
            this.grpNhap.Location = new System.Drawing.Point(0, 0);
            this.grpNhap.Name = "grpNhap";
            this.grpNhap.Size = new System.Drawing.Size(340, 560);
            this.grpNhap.TabIndex = 0;
            this.grpNhap.TabStop = false;
            this.grpNhap.Text = "Thông tin phiếu khám";
            // lblBN
            this.lblBN.AutoSize = true; this.lblBN.Location = new System.Drawing.Point(16, 36); this.lblBN.Name = "lblBN"; this.lblBN.Text = "Bệnh nhân:";
            this.cboBenhNhan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cboBenhNhan.Location = new System.Drawing.Point(16, 58); this.cboBenhNhan.Name = "cboBenhNhan"; this.cboBenhNhan.Size = new System.Drawing.Size(304, 25);
            // lblBS
            this.lblBS.AutoSize = true; this.lblBS.Location = new System.Drawing.Point(16, 98); this.lblBS.Name = "lblBS"; this.lblBS.Text = "Bác sĩ khám:";
            this.cboBacSi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cboBacSi.Location = new System.Drawing.Point(16, 120); this.cboBacSi.Name = "cboBacSi"; this.cboBacSi.Size = new System.Drawing.Size(304, 25);
            // lblDV
            this.lblDV.AutoSize = true; this.lblDV.Location = new System.Drawing.Point(16, 160); this.lblDV.Name = "lblDV"; this.lblDV.Text = "Dịch vụ khám:";
            this.cboDichVu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cboDichVu.Location = new System.Drawing.Point(16, 182); this.cboDichVu.Name = "cboDichVu"; this.cboDichVu.Size = new System.Drawing.Size(304, 25);
            // lblNgay
            this.lblNgay.AutoSize = true; this.lblNgay.Location = new System.Drawing.Point(16, 222); this.lblNgay.Name = "lblNgay"; this.lblNgay.Text = "Ngày khám:";
            this.dtpNgayKham.CustomFormat = "dd/MM/yyyy"; this.dtpNgayKham.Format = System.Windows.Forms.DateTimePickerFormat.Custom; this.dtpNgayKham.Location = new System.Drawing.Point(16, 244); this.dtpNgayKham.Name = "dtpNgayKham"; this.dtpNgayKham.Size = new System.Drawing.Size(304, 25);
            // lblTC
            this.lblTC.AutoSize = true; this.lblTC.Location = new System.Drawing.Point(16, 284); this.lblTC.Name = "lblTC"; this.lblTC.Text = "Triệu chứng:";
            this.txtTrieuChung.Location = new System.Drawing.Point(16, 306); this.txtTrieuChung.Multiline = true; this.txtTrieuChung.Name = "txtTrieuChung"; this.txtTrieuChung.Size = new System.Drawing.Size(304, 60);
            // lblCD
            this.lblCD.AutoSize = true; this.lblCD.Location = new System.Drawing.Point(16, 378); this.lblCD.Name = "lblCD"; this.lblCD.Text = "Chẩn đoán ban đầu:";
            this.txtChanDoan.Location = new System.Drawing.Point(16, 400); this.txtChanDoan.Multiline = true; this.txtChanDoan.Name = "txtChanDoan"; this.txtChanDoan.Size = new System.Drawing.Size(304, 60);
            // btnLap
            this.btnLap.Location = new System.Drawing.Point(16, 480); this.btnLap.Name = "btnLap"; this.btnLap.Size = new System.Drawing.Size(180, 38); this.btnLap.Text = "Lập phiếu khám"; this.btnLap.UseVisualStyleBackColor = true;
            this.btnLap.Click += new System.EventHandler(this.btnLap_Click);
            // btnDong
            this.btnDong.Location = new System.Drawing.Point(210, 480); this.btnDong.Name = "btnDong"; this.btnDong.Size = new System.Drawing.Size(110, 38); this.btnDong.Text = "Đóng"; this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // dgvPhieu
            this.dgvPhieu.AllowUserToAddRows = false; this.dgvPhieu.AllowUserToDeleteRows = false; this.dgvPhieu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPhieu.BackgroundColor = System.Drawing.Color.White; this.dgvPhieu.Dock = System.Windows.Forms.DockStyle.Fill; this.dgvPhieu.Location = new System.Drawing.Point(340, 0);
            this.dgvPhieu.Name = "dgvPhieu"; this.dgvPhieu.ReadOnly = true; this.dgvPhieu.RowHeadersVisible = false; this.dgvPhieu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPhieu.Size = new System.Drawing.Size(640, 560);
            // FormPhieuKham
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(980, 560);
            this.Controls.Add(this.dgvPhieu);
            this.Controls.Add(this.grpNhap);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FormPhieuKham";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Lập phiếu khám";
            this.Load += new System.EventHandler(this.FormPhieuKham_Load);
            this.grpNhap.ResumeLayout(false);
            this.grpNhap.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieu)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpNhap;
        private System.Windows.Forms.Label lblBN;
        private System.Windows.Forms.ComboBox cboBenhNhan;
        private System.Windows.Forms.Label lblBS;
        private System.Windows.Forms.ComboBox cboBacSi;
        private System.Windows.Forms.Label lblDV;
        private System.Windows.Forms.ComboBox cboDichVu;
        private System.Windows.Forms.Label lblNgay;
        private System.Windows.Forms.DateTimePicker dtpNgayKham;
        private System.Windows.Forms.Label lblTC;
        private System.Windows.Forms.TextBox txtTrieuChung;
        private System.Windows.Forms.Label lblCD;
        private System.Windows.Forms.TextBox txtChanDoan;
        private System.Windows.Forms.Button btnLap;
        private System.Windows.Forms.Button btnDong;
        private System.Windows.Forms.DataGridView dgvPhieu;
    }
}
