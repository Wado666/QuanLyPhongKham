using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;
using QuanLyNhaThuoc.BLL;

namespace QuanLyNhaThuoc.GUI
{
    public partial class FormBanLe : Form
    {
        static readonly CultureInfo VN = new CultureInfo("vi-VN");
        DataTable gioHang;

        public FormBanLe()
        {
            InitializeComponent();
        }

        private void FormBanLe_Load(object sender, EventArgs e)
        {
            UiTheme.ApDung(this);
            if (!PhienDangNhap.CoQuyen(PhanQuyen.BanThuoc))
            {
                MessageBox.Show("Chỉ dược sĩ mới có quyền bán lẻ thuốc.", "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }
            KhoiTaoGioHang();
            TaiThuoc();
        }

        void KhoiTaoGioHang()
        {
            gioHang = new DataTable();
            gioHang.Columns.Add("MaThuoc", typeof(string));
            gioHang.Columns.Add("TenThuoc", typeof(string));
            gioHang.Columns.Add("DonGia", typeof(decimal));
            gioHang.Columns.Add("SoLuong", typeof(int));
            gioHang.Columns.Add("ThanhTien", typeof(decimal));
            dgvGio.DataSource = gioHang;
            CapNhatTong();
        }

        void TaiThuoc()
        {
            try
            {
                dgvThuoc.DataSource = KhoHoaDon.LayThuocBanLe();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL:\n" + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void CapNhatTong()
        {
            decimal tong = 0m;
            foreach (DataRow r in gioHang.Rows) tong += Convert.ToDecimal(r["ThanhTien"]);
            lblTong.Text = "Tổng tiền: " + tong.ToString("N0", VN) + " VNĐ";
        }

        private void btnThemVaoGio_Click(object sender, EventArgs e)
        {
            if (dgvThuoc.SelectedRows.Count == 0) return;
            var r = dgvThuoc.SelectedRows[0];
            string ma = Convert.ToString(r.Cells["MaThuoc"].Value).Trim();
            string ten = Convert.ToString(r.Cells["TenThuoc"].Value);
            decimal gia = Convert.ToDecimal(r.Cells["GiaBan"].Value);
            int ton = Convert.ToInt32(r.Cells["TonConHan"].Value);
            int them = (int)numSL.Value;

            foreach (DataRow g in gioHang.Rows)
            {
                if (Convert.ToString(g["MaThuoc"]) == ma)
                {
                    int slMoi = Convert.ToInt32(g["SoLuong"]) + them;
                    if (slMoi > ton)
                    {
                        MessageBox.Show("Không đủ tồn còn hạn cho " + ten + " (tồn: " + ton + ", tổng cần: " + slMoi + ").", "Vượt tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    g["SoLuong"] = slMoi;
                    g["ThanhTien"] = slMoi * gia;
                    CapNhatTong();
                    return;
                }
            }

            if (them > ton)
            {
                MessageBox.Show("Không đủ tồn còn hạn cho " + ten + " (tồn: " + ton + ", cần: " + them + ").", "Vượt tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            gioHang.Rows.Add(ma, ten, gia, them, them * gia);
            CapNhatTong();
        }

        private void btnXoaGio_Click(object sender, EventArgs e)
        {
            if (dgvGio.SelectedRows.Count == 0) return;
            int idx = dgvGio.SelectedRows[0].Index;
            if (idx >= 0 && idx < gioHang.Rows.Count) gioHang.Rows.RemoveAt(idx);
            CapNhatTong();
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (gioHang.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống.", "Lưu ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string maHD;
                decimal tong;
                string user = PhienDangNhap.HienTai != null ? PhienDangNhap.HienTai.TenDangNhap : "";
                string loi = KhoHoaDon.BanLe(user, gioHang, out maHD, out tong);
                if (loi != null)
                {
                    MessageBox.Show(loi, "Không thể lập hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("Đã lập hóa đơn bán lẻ " + maHD + "\nTổng tiền: " + tong.ToString("N0", VN) + " VNĐ.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                gioHang.Clear();
                CapNhatTong();
                TaiThuoc();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL:\n" + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
