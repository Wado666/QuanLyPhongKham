using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using QuanLyNhaThuoc.BLL;

namespace QuanLyNhaThuoc.GUI
{
    public partial class ReportThuocBanChay : Form
    {
        static readonly CultureInfo VN = new CultureInfo("vi-VN");
        string dongTongKet = "";

        public ReportThuocBanChay()
        {
            InitializeComponent();
        }

        private void ReportThuocBanChay_Load(object sender, EventArgs e)
        {
            UiTheme.ApDung(this);
            if (!PhienDangNhap.CoQuyen(PhanQuyen.BaoCaoThuocBanChay))
            {
                MessageBox.Show("Bạn không có quyền xem báo cáo thuốc bán chạy.", "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            dtpTuNgay.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpDenNgay.Value = DateTime.Today;
            TaiDuLieu();
        }

        void TaiDuLieu()
        {
            if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                MessageBox.Show("Từ ngày không được lớn hơn Đến ngày.", "Lưu ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int tongSL;
                decimal tongDT;
                DataTable dt = KhoBaoCao.LayThuocBanChay(dtpTuNgay.Value.Date, dtpDenNgay.Value.Date, out tongSL, out tongDT);
                dgv.DataSource = dt;
                if (dgv.Columns.Contains("Doanh thu")) dgv.Columns["Doanh thu"].Visible = false;

                lblTongSL.Text = "Tổng SL bán (Top 10): " + tongSL.ToString("N0", VN);
                lblTongDT.Text = "Tổng doanh thu (Top 10): " + tongDT.ToString("N0", VN) + " VNĐ";
                dongTongKet = lblTongSL.Text + "   |   " + lblTongDT.Text;
                lblChanTrang.Text = "  " + ReportHelper.TenPhongKham + "  |  Người lập: " + ReportHelper.TenNguoiLap() + "  |  Xuất lúc: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");

                chart.Series.Clear();
                var s = new Series("Số lượng bán") { ChartType = SeriesChartType.Column, Color = Color.DarkOrange, IsValueShownAsLabel = true };
                foreach (DataRow r in dt.Rows)
                    s.Points.AddXY(Convert.ToString(r["Thuốc"]), Convert.ToInt32(r["Số lượng bán"]));
                chart.Series.Add(s);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi truy vấn CSDL:\n" + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        string MoTaLoc()
        {
            return "Top 10 thuốc bán chạy | Từ ngày: " + dtpTuNgay.Value.ToString("dd/MM/yyyy") + " - Đến ngày: " + dtpDenNgay.Value.ToString("dd/MM/yyyy");
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            ReportHelper.XemVaIn(this, "Báo cáo thuốc bán chạy", MoTaLoc(), dgv, dongTongKet);
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            ReportHelper.XuatExcelCsv(this, "ReportThuocBanChay", "Báo cáo thuốc bán chạy", MoTaLoc(), dgv, dongTongKet);
        }
    }
}
