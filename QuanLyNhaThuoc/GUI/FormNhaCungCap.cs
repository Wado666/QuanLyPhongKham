using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyNhaThuoc.BLL;

namespace QuanLyNhaThuoc.GUI
{
    public partial class FormNhaCungCap : Form
    {
        public FormNhaCungCap()
        {
            InitializeComponent();
        }

        private void FormNhaCungCap_Load(object sender, EventArgs e)
        {
            UiTheme.ApDung(this);
            if (!PhienDangNhap.CoQuyen(PhanQuyen.Kho))
            {
                MessageBox.Show("Bạn không có quyền quản lý nhà cung cấp.", "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }
            TaiDanhSach();
        }

        void TaiDanhSach()
        {
            try
            {
                dgv.DataSource = KhoThuoc.LayNhaCungCap();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL:\n" + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) return;
            var r = dgv.SelectedRows[0];
            txtMa.Text = Convert.ToString(r.Cells["MaNCC"].Value).Trim();
            txtTen.Text = Convert.ToString(r.Cells["TenNCC"].Value);
            txtSDT.Text = Convert.ToString(r.Cells["SDT"].Value).Trim();
            txtDiaChi.Text = Convert.ToString(r.Cells["DiaChi"].Value);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                string ma;
                string loi = KhoThuoc.ThemNCC(txtTen.Text, txtSDT.Text, txtDiaChi.Text, out ma);
                if (loi != null) { MessageBox.Show(loi, "Lưu ý", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                MessageBox.Show("Đã thêm nhà cung cấp " + ma + ".", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSach();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL:\n" + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                string loi = KhoThuoc.SuaNCC(txtMa.Text, txtTen.Text, txtSDT.Text, txtDiaChi.Text);
                if (loi != null) { MessageBox.Show(loi, "Lưu ý", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                MessageBox.Show("Đã cập nhật nhà cung cấp " + txtMa.Text + ".", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSach();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL:\n" + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMa.Text)) return;
            if (MessageBox.Show("Xóa nhà cung cấp " + txtMa.Text + "?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            string loi = KhoThuoc.XoaNCC(txtMa.Text);
            if (loi != null) { MessageBox.Show(loi, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            MessageBox.Show("Đã xóa nhà cung cấp " + txtMa.Text + ".", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtMa.Clear(); txtTen.Clear(); txtSDT.Clear(); txtDiaChi.Clear();
            TaiDanhSach();
        }

        private void btnMoi_Click(object sender, EventArgs e)
        {
            txtMa.Clear(); txtTen.Clear(); txtSDT.Clear(); txtDiaChi.Clear(); txtTen.Focus();
        }
    }
}
