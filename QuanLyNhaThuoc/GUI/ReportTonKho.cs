using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using QuanLyNhaThuoc.BLL;

namespace QuanLyNhaThuoc.GUI
{
    public partial class ReportTonKho : Form
    {
        string dongTongKet = "";

        public ReportTonKho()
        {
            InitializeComponent();
        }

        private void ReportTonKho_Load(object sender, EventArgs e)
        {
            UiTheme.ApDung(this);
            if (!PhienDangNhap.CoQuyen(PhanQuyen.BaoCaoTonKho))
            {
                MessageBox.Show("Bạn không có quyền xem báo cáo tồn kho.", "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            cboLoc.SelectedIndex = 0;
            TaiDuLieu();
        }

        void TaiDuLieu()
        {
            try
            {
                string cheDo = cboLoc.SelectedItem == null ? "Tất cả" : cboLoc.SelectedItem.ToString();
                DataTable dt = KhoBaoCao.LayTonKho(cheDo);
                dgv.DataSource = dt;

                int hetHan = 0, sapHetHan = 0, sapHetHang = 0;
                foreach (DataRow r in dt.Rows)
                {
                    string cb = Convert.ToString(r["Cảnh báo"]);
                    if (cb == "Đã hết hạn") hetHan++;
                    else if (cb == "Sắp hết hạn") sapHetHan++;
                    else if (cb == "Sắp hết hàng") sapHetHang++;
                }

                lblTongLo.Text = "Tổng lô hiển thị: " + dt.Rows.Count;
                lblCanhBao.Text = "Đã hết hạn: " + hetHan + "  |  Sắp hết hạn: " + sapHetHan + "  |  Sắp hết hàng (<10): " + sapHetHang;
                dongTongKet = lblTongLo.Text + "   |   " + lblCanhBao.Text;
                lblChanTrang.Text = "  " + ReportHelper.TenPhongKham + "  |  Người lập: " + ReportHelper.TenNguoiLap() + "  |  Xuất lúc: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");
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

        private void dgv_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !dgv.Columns.Contains("Cảnh báo")) return;
            string cb = Convert.ToString(dgv.Rows[e.RowIndex].Cells["Cảnh báo"].Value);
            if (cb == "Đã hết hạn")
            {
                e.CellStyle.BackColor = Color.MistyRose;
                e.CellStyle.ForeColor = Color.Firebrick;
            }
            else if (cb == "Sắp hết hạn")
            {
                e.CellStyle.BackColor = Color.LemonChiffon;
                e.CellStyle.ForeColor = Color.DarkGoldenrod;
            }
            else if (cb == "Sắp hết hàng")
            {
                e.CellStyle.BackColor = Color.PapayaWhip;
                e.CellStyle.ForeColor = Color.Chocolate;
            }
        }

        string MoTaLoc()
        {
            string cheDo = cboLoc.SelectedItem == null ? "Tất cả" : cboLoc.SelectedItem.ToString();
            return "Bộ lọc: " + cheDo + " (Sắp hết hạn <= 30 ngày | Sắp hết hàng < 10)";
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void cboLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsHandleCreated && Visible) TaiDuLieu();
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            ReportHelper.XemVaIn(this, "Báo cáo tồn kho hiện tại", MoTaLoc(), dgv, dongTongKet);
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            ReportHelper.XuatExcelCsv(this, "ReportTonKho", "Báo cáo tồn kho hiện tại", MoTaLoc(), dgv, dongTongKet);
        }
    }
}
