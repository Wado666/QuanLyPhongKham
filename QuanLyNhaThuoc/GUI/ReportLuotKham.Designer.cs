namespace QuanLyNhaThuoc.GUI
{
    partial class ReportLuotKham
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            this.pnTop = new System.Windows.Forms.Panel();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.btnXem = new System.Windows.Forms.Button();
            this.btnIn = new System.Windows.Forms.Button();
            this.btnXuat = new System.Windows.Forms.Button();
            this.pnKpi = new System.Windows.Forms.Panel();
            this.lblTongLuot = new System.Windows.Forms.Label();
            this.lblHoanTat = new System.Windows.Forms.Label();
            this.lblTyLe = new System.Windows.Forms.Label();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.chart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblChanTrang = new System.Windows.Forms.Label();
            this.pnTop.SuspendLayout();
            this.pnKpi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart)).BeginInit();
            this.SuspendLayout();
            // 
            // pnTop
            // 
            this.pnTop.Controls.Add(this.lblTuNgay);
            this.pnTop.Controls.Add(this.dtpTuNgay);
            this.pnTop.Controls.Add(this.lblDenNgay);
            this.pnTop.Controls.Add(this.dtpDenNgay);
            this.pnTop.Controls.Add(this.btnXem);
            this.pnTop.Controls.Add(this.btnIn);
            this.pnTop.Controls.Add(this.btnXuat);
            this.pnTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnTop.Location = new System.Drawing.Point(0, 0);
            this.pnTop.Name = "pnTop";
            this.pnTop.Size = new System.Drawing.Size(960, 50);
            this.pnTop.TabIndex = 0;
            // 
            // lblTuNgay
            // 
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Location = new System.Drawing.Point(12, 16);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Size = new System.Drawing.Size(61, 19);
            this.lblTuNgay.TabIndex = 0;
            this.lblTuNgay.Text = "Từ ngày:";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(79, 12);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(130, 25);
            this.dtpTuNgay.TabIndex = 1;
            // 
            // lblDenNgay
            // 
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Location = new System.Drawing.Point(225, 16);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Size = new System.Drawing.Size(70, 19);
            this.lblDenNgay.TabIndex = 2;
            this.lblDenNgay.Text = "Đến ngày:";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(301, 12);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(130, 25);
            this.dtpDenNgay.TabIndex = 3;
            // 
            // btnXem
            // 
            this.btnXem.Location = new System.Drawing.Point(450, 9);
            this.btnXem.Name = "btnXem";
            this.btnXem.Size = new System.Drawing.Size(95, 32);
            this.btnXem.TabIndex = 4;
            this.btnXem.Text = "Xem";
            this.btnXem.UseVisualStyleBackColor = true;
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            // 
            // btnIn
            // 
            this.btnIn.Location = new System.Drawing.Point(555, 9);
            this.btnIn.Name = "btnIn";
            this.btnIn.Size = new System.Drawing.Size(120, 32);
            this.btnIn.TabIndex = 5;
            this.btnIn.Text = "Xem trước / In";
            this.btnIn.UseVisualStyleBackColor = true;
            this.btnIn.Click += new System.EventHandler(this.btnIn_Click);
            // 
            // btnXuat
            // 
            this.btnXuat.Location = new System.Drawing.Point(685, 9);
            this.btnXuat.Name = "btnXuat";
            this.btnXuat.Size = new System.Drawing.Size(145, 32);
            this.btnXuat.TabIndex = 6;
            this.btnXuat.Text = "Xuất Excel (CSV)";
            this.btnXuat.UseVisualStyleBackColor = true;
            this.btnXuat.Click += new System.EventHandler(this.btnXuat_Click);
            // 
            // pnKpi
            // 
            this.pnKpi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(246)))), ((int)(((byte)(252)))));
            this.pnKpi.Controls.Add(this.lblTongLuot);
            this.pnKpi.Controls.Add(this.lblHoanTat);
            this.pnKpi.Controls.Add(this.lblTyLe);
            this.pnKpi.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnKpi.Location = new System.Drawing.Point(0, 50);
            this.pnKpi.Name = "pnKpi";
            this.pnKpi.Size = new System.Drawing.Size(960, 42);
            this.pnKpi.TabIndex = 1;
            // 
            // lblTongLuot
            // 
            this.lblTongLuot.AutoSize = true;
            this.lblTongLuot.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTongLuot.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblTongLuot.Location = new System.Drawing.Point(16, 11);
            this.lblTongLuot.Name = "lblTongLuot";
            this.lblTongLuot.Size = new System.Drawing.Size(95, 19);
            this.lblTongLuot.TabIndex = 0;
            this.lblTongLuot.Text = "Tổng lượt: 0";
            // 
            // lblHoanTat
            // 
            this.lblHoanTat.AutoSize = true;
            this.lblHoanTat.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblHoanTat.ForeColor = System.Drawing.Color.SeaGreen;
            this.lblHoanTat.Location = new System.Drawing.Point(210, 11);
            this.lblHoanTat.Name = "lblHoanTat";
            this.lblHoanTat.Size = new System.Drawing.Size(85, 19);
            this.lblHoanTat.TabIndex = 1;
            this.lblHoanTat.Text = "Hoàn tất: 0";
            // 
            // lblTyLe
            // 
            this.lblTyLe.AutoSize = true;
            this.lblTyLe.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTyLe.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblTyLe.Location = new System.Drawing.Point(390, 11);
            this.lblTyLe.Name = "lblTyLe";
            this.lblTyLe.Size = new System.Drawing.Size(145, 19);
            this.lblTyLe.TabIndex = 2;
            this.lblTyLe.Text = "Tỷ lệ hoàn tất: 0.0%";
            // 
            // splitMain
            // 
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(0, 92);
            this.splitMain.Name = "splitMain";
            this.splitMain.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitMain.Panel1.Controls.Add(this.dgv);
            this.splitMain.Panel2.Controls.Add(this.chart);
            this.splitMain.Size = new System.Drawing.Size(960, 480);
            this.splitMain.SplitterDistance = 240;
            this.splitMain.TabIndex = 2;
            // 
            // dgv
            // 
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.BackgroundColor = System.Drawing.Color.White;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv.Location = new System.Drawing.Point(0, 0);
            this.dgv.Name = "dgv";
            this.dgv.ReadOnly = true;
            this.dgv.RowHeadersVisible = false;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Size = new System.Drawing.Size(960, 240);
            this.dgv.TabIndex = 0;
            // 
            // chart
            // 
            chartArea1.Name = "ChartArea1";
            this.chart.ChartAreas.Add(chartArea1);
            this.chart.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Top;
            legend1.Name = "Legend1";
            this.chart.Legends.Add(legend1);
            this.chart.Location = new System.Drawing.Point(0, 0);
            this.chart.Name = "chart";
            this.chart.Size = new System.Drawing.Size(960, 236);
            this.chart.TabIndex = 0;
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
            // ReportLuotKham
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(960, 600);
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.pnKpi);
            this.Controls.Add(this.pnTop);
            this.Controls.Add(this.lblChanTrang);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "ReportLuotKham";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo cáo lượt khám bệnh";
            this.Load += new System.EventHandler(this.ReportLuotKham_Load);
            this.pnTop.ResumeLayout(false);
            this.pnTop.PerformLayout();
            this.pnKpi.ResumeLayout(false);
            this.pnKpi.PerformLayout();
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnTop;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Button btnXem;
        private System.Windows.Forms.Button btnIn;
        private System.Windows.Forms.Button btnXuat;
        private System.Windows.Forms.Panel pnKpi;
        private System.Windows.Forms.Label lblTongLuot;
        private System.Windows.Forms.Label lblHoanTat;
        private System.Windows.Forms.Label lblTyLe;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart;
        private System.Windows.Forms.Label lblChanTrang;
    }
}
