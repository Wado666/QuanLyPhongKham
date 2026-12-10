namespace QuanLyNhaThuoc.GUI
{
    partial class FormCapThuoc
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
            this.chkChoCap = new System.Windows.Forms.CheckBox();
            this.grpDon = new System.Windows.Forms.GroupBox();
            this.dgvDon = new System.Windows.Forms.DataGridView();
            this.grpChiTiet = new System.Windows.Forms.GroupBox();
            this.dgvChiTiet = new System.Windows.Forms.DataGridView();
            this.lblKetQua = new System.Windows.Forms.Label();
            this.pnNut = new System.Windows.Forms.Panel();
            this.btnCap = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.lblThongTin = new System.Windows.Forms.Label();
            this.pnTop.SuspendLayout();
            this.grpDon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDon)).BeginInit();
            this.grpChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            this.pnNut.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnTop
            // 
            this.pnTop.Controls.Add(this.chkChoCap);
            this.pnTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnTop.Location = new System.Drawing.Point(0, 0);
            this.pnTop.Name = "pnTop";
            this.pnTop.Size = new System.Drawing.Size(980, 44);
            this.pnTop.TabIndex = 2;
            // 
            // chkChoCap
            // 
            this.chkChoCap.AutoSize = true;
            this.chkChoCap.Checked = true;
            this.chkChoCap.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkChoCap.Location = new System.Drawing.Point(14, 12);
            this.chkChoCap.Name = "chkChoCap";
            this.chkChoCap.Size = new System.Drawing.Size(196, 23);
            this.chkChoCap.TabIndex = 0;
            this.chkChoCap.Text = "Chỉ hiện đơn đang chờ cấp";
            this.chkChoCap.UseVisualStyleBackColor = true;
            this.chkChoCap.CheckedChanged += new System.EventHandler(this.chkChoCap_CheckedChanged);
            // 
            // grpDon
            // 
            this.grpDon.Controls.Add(this.dgvDon);
            this.grpDon.Dock = System.Windows.Forms.DockStyle.Left;
            this.grpDon.Location = new System.Drawing.Point(0, 44);
            this.grpDon.Name = "grpDon";
            this.grpDon.Padding = new System.Windows.Forms.Padding(8, 4, 8, 8);
            this.grpDon.Size = new System.Drawing.Size(400, 506);
            this.grpDon.TabIndex = 1;
            this.grpDon.TabStop = false;
            this.grpDon.Text = "Danh sách đơn thuốc";
            // 
            // dgvDon
            // 
            this.dgvDon.AllowUserToAddRows = false;
            this.dgvDon.AllowUserToDeleteRows = false;
            this.dgvDon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDon.BackgroundColor = System.Drawing.Color.White;
            this.dgvDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDon.Location = new System.Drawing.Point(8, 23);
            this.dgvDon.MultiSelect = false;
            this.dgvDon.Name = "dgvDon";
            this.dgvDon.ReadOnly = true;
            this.dgvDon.RowHeadersVisible = false;
            this.dgvDon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDon.Size = new System.Drawing.Size(384, 475);
            this.dgvDon.TabIndex = 0;
            this.dgvDon.SelectionChanged += new System.EventHandler(this.dgvDon_SelectionChanged);
            // 
            // grpChiTiet
            // 
            this.grpChiTiet.Controls.Add(this.dgvChiTiet);
            this.grpChiTiet.Controls.Add(this.lblKetQua);
            this.grpChiTiet.Controls.Add(this.pnNut);
            this.grpChiTiet.Controls.Add(this.lblThongTin);
            this.grpChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpChiTiet.Location = new System.Drawing.Point(400, 44);
            this.grpChiTiet.Name = "grpChiTiet";
            this.grpChiTiet.Padding = new System.Windows.Forms.Padding(8, 4, 8, 8);
            this.grpChiTiet.Size = new System.Drawing.Size(580, 506);
            this.grpChiTiet.TabIndex = 0;
            this.grpChiTiet.TabStop = false;
            this.grpChiTiet.Text = "Chi tiết đơn thuốc";
            // 
            // dgvChiTiet
            // 
            this.dgvChiTiet.AllowUserToAddRows = false;
            this.dgvChiTiet.AllowUserToDeleteRows = false;
            this.dgvChiTiet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiTiet.BackgroundColor = System.Drawing.Color.White;
            this.dgvChiTiet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChiTiet.Location = new System.Drawing.Point(8, 79);
            this.dgvChiTiet.Name = "dgvChiTiet";
            this.dgvChiTiet.ReadOnly = true;
            this.dgvChiTiet.RowHeadersVisible = false;
            this.dgvChiTiet.Size = new System.Drawing.Size(564, 305);
            this.dgvChiTiet.TabIndex = 0;
            this.dgvChiTiet.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvChiTiet_CellFormatting);
            // 
            // lblKetQua
            // 
            this.lblKetQua.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblKetQua.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKetQua.Location = new System.Drawing.Point(8, 384);
            this.lblKetQua.Name = "lblKetQua";
            this.lblKetQua.Size = new System.Drawing.Size(564, 56);
            this.lblKetQua.TabIndex = 1;
            this.lblKetQua.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnNut
            // 
            this.pnNut.Controls.Add(this.btnCap);
            this.pnNut.Controls.Add(this.btnDong);
            this.pnNut.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnNut.Location = new System.Drawing.Point(8, 440);
            this.pnNut.Name = "pnNut";
            this.pnNut.Size = new System.Drawing.Size(564, 58);
            this.pnNut.TabIndex = 2;
            // 
            // btnCap
            // 
            this.btnCap.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCap.Location = new System.Drawing.Point(294, 10);
            this.btnCap.Name = "btnCap";
            this.btnCap.Size = new System.Drawing.Size(170, 38);
            this.btnCap.TabIndex = 0;
            this.btnCap.Text = "Xác nhận cấp thuốc";
            this.btnCap.UseVisualStyleBackColor = true;
            this.btnCap.Click += new System.EventHandler(this.btnCap_Click);
            // 
            // btnDong
            // 
            this.btnDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDong.Location = new System.Drawing.Point(474, 10);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(82, 38);
            this.btnDong.TabIndex = 1;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // lblThongTin
            // 
            this.lblThongTin.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblThongTin.Location = new System.Drawing.Point(8, 23);
            this.lblThongTin.Name = "lblThongTin";
            this.lblThongTin.Size = new System.Drawing.Size(564, 56);
            this.lblThongTin.TabIndex = 3;
            this.lblThongTin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FormCapThuoc
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(980, 550);
            this.Controls.Add(this.grpChiTiet);
            this.Controls.Add(this.grpDon);
            this.Controls.Add(this.pnTop);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(900, 520);
            this.Name = "FormCapThuoc";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cấp thuốc theo đơn";
            this.pnTop.ResumeLayout(false);
            this.pnTop.PerformLayout();
            this.grpDon.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDon)).EndInit();
            this.grpChiTiet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            this.pnNut.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnTop;
        private System.Windows.Forms.CheckBox chkChoCap;
        private System.Windows.Forms.GroupBox grpDon;
        private System.Windows.Forms.DataGridView dgvDon;
        private System.Windows.Forms.GroupBox grpChiTiet;
        private System.Windows.Forms.DataGridView dgvChiTiet;
        private System.Windows.Forms.Label lblKetQua;
        private System.Windows.Forms.Panel pnNut;
        private System.Windows.Forms.Button btnCap;
        private System.Windows.Forms.Button btnDong;
        private System.Windows.Forms.Label lblThongTin;
    }
}
