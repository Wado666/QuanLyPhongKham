using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;
using QuanLyNhaThuoc.BLL;

namespace QuanLyNhaThuoc.GUI
{
    public partial class FormThuPhiKham : Form
    {
        static readonly CultureInfo VN = new CultureInfo("vi-VN");

        public FormThuPhiKham()
        {
            InitializeComponent();
        }

        private void FormThuPhiKham_Load(object sender, EventArgs e)
        {
            UiTheme.ApDung(this);
            if (!PhienDangNhap.CoQuyen(PhanQuyen.ThuPhi))
            {
                MessageBox.Show("Chỉ lễ tân mới có quyền thu phí khám.", "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }
            TaiDanhSach();
        }

        void TaiDanhSach()
        {
            try
            {
                dgv.DataSource = KhoPhieuKham.LayChoThuPhi(chkChuaThu.Checked);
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

        private void chkChuaThu_CheckedChanged(object sender, EventArgs e)
        {
            if (IsHandleCreated && Visible) TaiDanhSach();
        }

        private void btnThuPhi_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn phiếu khám cần thu phí.", "Lưu ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string maPK = Convert.ToString(dgv.SelectedRows[0].Cells["MaPK"].Value).Trim();
            decimal gia = dgv.SelectedRows[0].Cells["GiaKham"].Value == DBNull.Value ? 0m : Convert.ToDecimal(dgv.SelectedRows[0].Cells["GiaKham"].Value);
            if (MessageBox.Show("Xác nhận thu phí " + gia.ToString("N0", VN) + " VNĐ cho phiếu " + maPK + "?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                string loi = KhoPhieuKham.ThuPhi(maPK);
                if (loi != null)
                {
                    MessageBox.Show(loi, "Không thể thu phí", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("Đã thu phí khám cho phiếu " + maPK + ".", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
