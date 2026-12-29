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
    public partial class ReportDoanhThu : Form
    {
        static readonly CultureInfo VN = new CultureInfo("vi-VN");
        string dongTongKet = "";

        public ReportDoanhThu()
        {
            InitializeComponent();
        }

        private void ReportDoanhThu_Load(object sender, EventArgs e)
        {
            UiTheme.ApDung(this);
            if (!PhienDangNhap.CoQuyen(PhanQuyen.BaoCaoDoanhThu))
            {
                MessageBox.Show("Bạn không có quyền xem báo cáo doanh thu.", "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            dtpTuNgay.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpDenNgay.Value = DateTime.Today;
            cboCheDo.SelectedIndex = 0;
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
                bool theoThang = cboCheDo.SelectedIndex == 1;
                decimal tongDT, trungBinh;
                int soHD;
                DataTable dt = KhoBaoCao.LayDoanhThu(dtpTuNgay.Value.Date, dtpDenNgay.Value.Date, theoThang, out tongDT, out soHD, out trungBinh);
                dgv.DataSource = dt;
                if (dgv.Columns.Contains("Doanh thu")) dgv.Columns["Doanh thu"].Visible = false;

                lblTongDT.Text = "Tổng doanh thu: " + tongDT.ToString("N0", VN) + " VNĐ";
                lblSoHD.Text = "Số hóa đơn: " + soHD.ToString("N0", VN);
                lblTrungBinh.Text = "TB / hóa đơn: " + trungBinh.ToString("N0", VN) + " VNĐ";
                dongTongKet = lblTongDT.Text + "   |   " + lblSoHD.Text + "   |   " + lblTrungBinh.Text;
                lblChanTrang.Text = "  " + ReportHelper.TenPhongKham + "  |  Người lập: " + ReportHelper.TenNguoiLap() + "  |  Xuất lúc: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");

                chart.Series.Clear();
                var s = new Series(theoThang ? "Doanh thu theo tháng" : "Doanh thu theo ngày")
                {
                    ChartType = SeriesChartType.Column,
                    Color = Color.MediumSeaGreen,
                    IsValueShownAsLabel = true
                };
                foreach (DataRow r in dt.Rows)
                    s.Points.AddXY(Convert.ToString(r["Kỳ"]), Convert.ToDecimal(r["Doanh thu"]));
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
            string cheDo = cboCheDo.SelectedItem == null ? "Theo ngày" : cboCheDo.SelectedItem.ToString();
            return cheDo + " | Từ ngày: " + dtpTuNgay.Value.ToString("dd/MM/yyyy") + " - Đến ngày: " + dtpDenNgay.Value.ToString("dd/MM/yyyy");
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            ReportHelper.XemVaIn(this, "Báo cáo doanh thu", MoTaLoc(), dgv, dongTongKet);
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            ReportHelper.XuatExcelCsv(this, "ReportDoanhThu", "Báo cáo doanh thu", MoTaLoc(), dgv, dongTongKet);
        }
    }
}
