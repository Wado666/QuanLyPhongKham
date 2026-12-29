using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using QuanLyNhaThuoc.BLL;

namespace QuanLyNhaThuoc.GUI
{
    public partial class ReportLuotKham : Form
    {
        string dongTongKet = "";

        public ReportLuotKham()
        {
            InitializeComponent();
        }

        private void ReportLuotKham_Load(object sender, EventArgs e)
        {
            UiTheme.ApDung(this);
            if (!PhienDangNhap.CoQuyen(PhanQuyen.BaoCaoLuotKham))
            {
                MessageBox.Show("Bạn không có quyền xem báo cáo lượt khám.", "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            dtpTuNgay.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpDenNgay.Value = DateTime.Today;
            lblChanTrang.Text = "  " + ReportHelper.TenPhongKham + "  |  Người lập: " + ReportHelper.TenNguoiLap() + "  |  Xuất lúc: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");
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
                int tong, hoanTat;
                decimal tyLe;
                DataTable dt = KhoBaoCao.LayLuotKham(dtpTuNgay.Value.Date, dtpDenNgay.Value.Date, out tong, out hoanTat, out tyLe);
                dgv.DataSource = dt;
                if (dgv.Columns.Contains("Ngay")) dgv.Columns["Ngay"].Visible = false;

                lblTongLuot.Text = "Tổng lượt: " + tong;
                lblHoanTat.Text = "Hoàn tất: " + hoanTat;
                lblTyLe.Text = "Tỷ lệ hoàn tất: " + tyLe.ToString("0.0") + "%";
                dongTongKet = lblTongLuot.Text + "   |   " + lblHoanTat.Text + "   |   " + lblTyLe.Text;
                lblChanTrang.Text = "  " + ReportHelper.TenPhongKham + "  |  Người lập: " + ReportHelper.TenNguoiLap() + "  |  Xuất lúc: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");

                chart.Series.Clear();
                var sTong = new Series("Tổng lượt") { ChartType = SeriesChartType.Column, Color = Color.SteelBlue, IsValueShownAsLabel = true };
                var sHt = new Series("Hoàn tất") { ChartType = SeriesChartType.Column, Color = Color.SeaGreen, IsValueShownAsLabel = true };
                foreach (DataRow r in dt.Rows)
                {
                    string nhan = Convert.ToString(r["Ngày khám"]);
                    sTong.Points.AddXY(nhan, Convert.ToInt32(r["Tổng lượt"]));
                    sHt.Points.AddXY(nhan, Convert.ToInt32(r["Hoàn tất"]));
                }
                chart.Series.Add(sTong);
                chart.Series.Add(sHt);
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
            return "Từ ngày: " + dtpTuNgay.Value.ToString("dd/MM/yyyy") + " - Đến ngày: " + dtpDenNgay.Value.ToString("dd/MM/yyyy");
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            ReportHelper.XemVaIn(this, "Báo cáo lượt khám bệnh", MoTaLoc(), dgv, dongTongKet);
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            ReportHelper.XuatExcelCsv(this, "ReportLuotKham", "Báo cáo lượt khám bệnh", MoTaLoc(), dgv, dongTongKet);
        }
    }
}
