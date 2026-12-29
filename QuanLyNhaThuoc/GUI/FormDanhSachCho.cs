using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyNhaThuoc.BLL;

namespace QuanLyNhaThuoc.GUI
{
    public partial class FormDanhSachCho : Form
    {
        public FormDanhSachCho()
        {
            InitializeComponent();
        }

        private void FormDanhSachCho_Load(object sender, EventArgs e)
        {
            UiTheme.ApDung(this);
            if (!PhienDangNhap.CoQuyen(PhanQuyen.BenhNhan))
            {
                MessageBox.Show("Bạn không có quyền xem danh sách chờ khám.", "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }
            cboTrangThai.SelectedIndex = 0;
            TaiDanhSach();
        }

        void TaiDanhSach()
        {
            try
            {
                string tt = cboTrangThai.SelectedItem == null ? "Tất cả" : cboTrangThai.SelectedItem.ToString();
                DateTime? ngay = chkLocNgay.Checked ? (DateTime?)dtpNgay.Value.Date : null;
                dgv.DataSource = KhoPhieuKham.LayPhieuKham(tt, ngay);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL:\n" + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        string MaDangChon()
        {
            if (dgv.SelectedRows.Count == 0) return null;
            return Convert.ToString(dgv.SelectedRows[0].Cells["MaPK"].Value).Trim();
        }

        void DoiTrangThai(string ttMoi)
        {
            string maPK = MaDangChon();
            if (maPK == null)
            {
                MessageBox.Show("Vui lòng chọn một phiếu khám.", "Lưu ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                string loi = KhoPhieuKham.CapNhatTrangThai(maPK, ttMoi, txtChanDoan.Text);
                if (loi != null)
                {
                    MessageBox.Show(loi, "Không thể cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("Đã cập nhật phiếu " + maPK + " sang \"" + ttMoi + "\".", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void btnLoc_Click(object sender, EventArgs e)
        {
            TaiDanhSach();
        }

        private void btnHoanTat_Click(object sender, EventArgs e)
        {
            DoiTrangThai("Hoàn tất");
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xác nhận hủy phiếu khám đã chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                DoiTrangThai("Đã hủy");
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
