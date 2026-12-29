namespace QuanLyNhaThuoc.GUI
{
    partial class ReportTonKho
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnTop = new System.Windows.Forms.Panel();
            this.lblLoc = new System.Windows.Forms.Label();
            this.cboLoc = new System.Windows.Forms.ComboBox();
            this.btnXem = new System.Windows.Forms.Button();
            this.btnIn = new System.Windows.Forms.Button();
            this.btnXuat = new System.Windows.Forms.Button();
            this.pnKpi = new System.Windows.Forms.Panel();
            this.lblTongLo = new System.Windows.Forms.Label();
            this.lblCanhBao = new System.Windows.Forms.Label();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.lblChanTrang = new System.Windows.Forms.Label();
            this.pnTop.SuspendLayout();
            this.pnKpi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // pnTop
            // 
            this.pnTop.Controls.Add(this.lblLoc);
            this.pnTop.Controls.Add(this.cboLoc);
            this.pnTop.Controls.Add(this.btnXem);
            this.pnTop.Controls.Add(this.btnIn);
            this.pnTop.Controls.Add(this.btnXuat);
            this.pnTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnTop.Location = new System.Drawing.Point(0, 0);
            this.pnTop.Name = "pnTop";
            this.pnTop.Size = new System.Drawing.Size(960, 50);
            this.pnTop.TabIndex = 0;
            // 
            // lblLoc
            // 
            this.lblLoc.AutoSize = true;
            this.lblLoc.Location = new System.Drawing.Point(12, 16);
            this.lblLoc.Name = "lblLoc";
            this.lblLoc.Size = new System.Drawing.Size(50, 19);
            this.lblLoc.TabIndex = 0;
            this.lblLoc.Text = "Bộ lọc:";
            // 
            // cboLoc
            // 
            this.cboLoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoc.FormattingEnabled = true;
            this.cboLoc.Items.AddRange(new object[] {
            "Tất cả",
            "Đã hết hạn",
            "Sắp hết hạn",
            "Sắp hết hàng"});
            this.cboLoc.Location = new System.Drawing.Point(68, 12);
            this.cboLoc.Name = "cboLoc";
            this.cboLoc.Size = new System.Drawing.Size(200, 25);
            this.cboLoc.TabIndex = 1;
            this.cboLoc.SelectedIndexChanged += new System.EventHandler(this.cboLoc_SelectedIndexChanged);
            // 
            // btnXem
            // 
            this.btnXem.Location = new System.Drawing.Point(286, 9);
            this.btnXem.Name = "btnXem";
            this.btnXem.Size = new System.Drawing.Size(95, 32);
            this.btnXem.TabIndex = 2;
            this.btnXem.Text = "Làm mới";
            this.btnXem.UseVisualStyleBackColor = true;
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            // 
            // btnIn
            // 
            this.btnIn.Location = new System.Drawing.Point(391, 9);
            this.btnIn.Name = "btnIn";
            this.btnIn.Size = new System.Drawing.Size(120, 32);
            this.btnIn.TabIndex = 3;
            this.btnIn.Text = "Xem trước / In";
            this.btnIn.UseVisualStyleBackColor = true;
            this.btnIn.Click += new System.EventHandler(this.btnIn_Click);
            // 
            // btnXuat
            // 
            this.btnXuat.Location = new System.Drawing.Point(521, 9);
            this.btnXuat.Name = "btnXuat";
            this.btnXuat.Size = new System.Drawing.Size(145, 32);
            this.btnXuat.TabIndex = 4;
            this.btnXuat.Text = "Xuất Excel (CSV)";
            this.btnXuat.UseVisualStyleBackColor = true;
            this.btnXuat.Click += new System.EventHandler(this.btnXuat_Click);
            // 
            // pnKpi
            // 
            this.pnKpi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.pnKpi.Controls.Add(this.lblTongLo);
            this.pnKpi.Controls.Add(this.lblCanhBao);
            this.pnKpi.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnKpi.Location = new System.Drawing.Point(0, 50);
            this.pnKpi.Name = "pnKpi";
            this.pnKpi.Size = new System.Drawing.Size(960, 42);
            this.pnKpi.TabIndex = 1;
            // 
            // lblTongLo
            // 
            this.lblTongLo.AutoSize = true;
            this.lblTongLo.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTongLo.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblTongLo.Location = new System.Drawing.Point(16, 11);
            this.lblTongLo.Name = "lblTongLo";
            this.lblTongLo.Size = new System.Drawing.Size(130, 19);
            this.lblTongLo.TabIndex = 0;
            this.lblTongLo.Text = "Tổng lô hiển thị: 0";
            // 
            // lblCanhBao
            // 
            this.lblCanhBao.AutoSize = true;
            this.lblCanhBao.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCanhBao.ForeColor = System.Drawing.Color.Firebrick;
            this.lblCanhBao.Location = new System.Drawing.Point(210, 11);
            this.lblCanhBao.Name = "lblCanhBao";
            this.lblCanhBao.Size = new System.Drawing.Size(340, 19);
            this.lblCanhBao.TabIndex = 1;
            this.lblCanhBao.Text = "Đã hết hạn: 0  |  Sắp hết hạn: 0  |  Sắp hết hàng (<10): 0";
            // 
            // dgv
            // 
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.BackgroundColor = System.Drawing.Color.White;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv.Location = new System.Drawing.Point(0, 92);
            this.dgv.Name = "dgv";
            this.dgv.ReadOnly = true;
            this.dgv.RowHeadersVisible = false;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Size = new System.Drawing.Size(960, 480);
            this.dgv.TabIndex = 2;
            this.dgv.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgv_CellFormatting);
            // 
            // lblChanTrang
            // 
            this.lblChanTrang.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblChanTrang.ForeColor = System.Drawing.Color.DimGray;
            this.lblChanTrang.Location = new System.Drawing.Point(0, 572);
            this.lblChanTrang.Name = "lblChanTrang";
            this.lblChanTrang.Size = new System.Drawing.Size(960, 28);
            this.lblChanTrang.TabIndex = 3;
            this.lblChanTrang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ReportTonKho
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(960, 600);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.pnKpi);
            this.Controls.Add(this.pnTop);
            this.Controls.Add(this.lblChanTrang);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "ReportTonKho";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo cáo tồn kho & cảnh báo hạn dùng";
            this.Load += new System.EventHandler(this.ReportTonKho_Load);
            this.pnTop.ResumeLayout(false);
            this.pnTop.PerformLayout();
            this.pnKpi.ResumeLayout(false);
            this.pnKpi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnTop;
        private System.Windows.Forms.Label lblLoc;
        private System.Windows.Forms.ComboBox cboLoc;
        private System.Windows.Forms.Button btnXem;
        private System.Windows.Forms.Button btnIn;
        private System.Windows.Forms.Button btnXuat;
        private System.Windows.Forms.Panel pnKpi;
        private System.Windows.Forms.Label lblTongLo;
        private System.Windows.Forms.Label lblCanhBao;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Label lblChanTrang;
    }
}
