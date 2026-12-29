using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyNhaThuoc.BLL;

namespace QuanLyNhaThuoc.GUI
{
    public partial class FormThuoc : Form
    {
        public FormThuoc()
        {
            InitializeComponent();
        }

        private void FormThuoc_Load(object sender, EventArgs e)
        {
            UiTheme.ApDung(this);
            if (!PhienDangNhap.CoQuyen(PhanQuyen.Kho))
            {
                MessageBox.Show("Bạn không có quyền quản lý danh mục thuốc.", "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }
            TaiDanhMuc();
            TaiDanhSach();
        }

        void TaiDanhMuc()
        {
            try
            {
                cboNhom.DataSource = KhoThuoc.LayNhomThuoc();
                cboNhom.DisplayMember = "TenNhom";
                cboNhom.ValueMember = "MaNhom";

                cboDVT.DataSource = KhoThuoc.LayDonViTinh();
                cboDVT.DisplayMember = "TenDVT";
                cboDVT.ValueMember = "MaDVT";
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL:\n" + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void TaiDanhSach()
        {
            try
            {
                dgv.DataSource = KhoThuoc.TimThuoc(txtTim.Text);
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
            txtMa.Text = Convert.ToString(r.Cells["MaThuoc"].Value).Trim();
            txtTen.Text = Convert.ToString(r.Cells["TenThuoc"].Value);
            txtHamLuong.Text = Convert.ToString(r.Cells["HamLuong"].Value);
            numGia.Value = r.Cells["GiaBan"].Value == DBNull.Value ? 0 : Convert.ToDecimal(r.Cells["GiaBan"].Value);
            cboNhom.SelectedValue = Convert.ToString(r.Cells["MaNhom"].Value).Trim();
            cboDVT.SelectedValue = Convert.ToString(r.Cells["MaDVT"].Value).Trim();
        }

        private void btnTim_Click(object sender, EventArgs e) { TaiDanhSach(); }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                string ma;
                string loi = KhoThuoc.ThemThuoc(txtTen.Text, txtHamLuong.Text, numGia.Value,
                    Convert.ToString(cboNhom.SelectedValue), Convert.ToString(cboDVT.SelectedValue), out ma);
                if (loi != null) { MessageBox.Show(loi, "Lưu ý", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                MessageBox.Show("Đã thêm thuốc " + ma + ".", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                string loi = KhoThuoc.SuaThuoc(txtMa.Text, txtTen.Text, txtHamLuong.Text, numGia.Value,
                    Convert.ToString(cboNhom.SelectedValue), Convert.ToString(cboDVT.SelectedValue));
                if (loi != null) { MessageBox.Show(loi, "Lưu ý", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                MessageBox.Show("Đã cập nhật thuốc " + txtMa.Text + ".", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (MessageBox.Show("Xóa thuốc " + txtMa.Text + "?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            string loi = KhoThuoc.XoaThuoc(txtMa.Text);
            if (loi != null) { MessageBox.Show(loi, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            MessageBox.Show("Đã xóa thuốc " + txtMa.Text + ".", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtMa.Clear(); txtTen.Clear(); txtHamLuong.Clear();
            TaiDanhSach();
        }

        private void btnMoi_Click(object sender, EventArgs e)
        {
            txtMa.Clear(); txtTen.Clear(); txtHamLuong.Clear(); numGia.Value = 0; txtTen.Focus();
        }
    }
}
