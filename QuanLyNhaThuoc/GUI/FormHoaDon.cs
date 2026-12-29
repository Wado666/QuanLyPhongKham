using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyNhaThuoc.BLL;

namespace QuanLyNhaThuoc.GUI
{
    public partial class FormHoaDon : Form
    {
        public FormHoaDon()
        {
            InitializeComponent();
        }

        private void FormHoaDon_Load(object sender, EventArgs e)
        {
            UiTheme.ApDung(this);
            if (!PhienDangNhap.CoQuyen(PhanQuyen.BanThuoc) && !PhienDangNhap.CoQuyen(PhanQuyen.QuanTri))
            {
                MessageBox.Show("Bạn không có quyền xem hóa đơn.", "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }
            TaiDanhSach();
        }

        void TaiDanhSach()
        {
            try
            {
                dgvHD.DataSource = KhoHoaDon.LayDanhSachHoaDon();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL:\n" + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvHD_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvHD.SelectedRows.Count == 0) return;
            try
            {
                string maHD = Convert.ToString(dgvHD.SelectedRows[0].Cells["MaHD"].Value).Trim();
                dgvChiTiet.DataSource = KhoHoaDon.LayChiTietHoaDon(maHD);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL:\n" + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuyHD_Click(object sender, EventArgs e)
        {
            if (dgvHD.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần hủy.", "Lưu ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string maHD = Convert.ToString(dgvHD.SelectedRows[0].Cells["MaHD"].Value).Trim();
            if (MessageBox.Show("Xác nhận hủy hóa đơn " + maHD + " và hoàn kho đúng lô (nếu có XuatLo)?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                string loi = KhoHoaDon.HuyHoaDon(maHD);
                if (loi != null) { MessageBox.Show(loi, "Không thể hủy", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                MessageBox.Show("Đã hủy hóa đơn " + maHD + ".", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSach();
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

        private void btnLamMoi_Click(object sender, EventArgs e) { TaiDanhSach(); }
        private void btnDong_Click(object sender, EventArgs e) { Close(); }
    }
}
