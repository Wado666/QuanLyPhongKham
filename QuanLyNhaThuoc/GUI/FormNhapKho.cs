using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyNhaThuoc.BLL;

namespace QuanLyNhaThuoc.GUI
{
    public partial class FormNhapKho : Form
    {
        public FormNhapKho()
        {
            InitializeComponent();
        }

        private void FormNhapKho_Load(object sender, EventArgs e)
        {
            UiTheme.ApDung(this);
            if (!PhienDangNhap.CoQuyen(PhanQuyen.Kho))
            {
                MessageBox.Show("Bạn không có quyền nhập kho.", "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }
            dtpNgayNhap.Value = DateTime.Today;
            dtpHanDung.Value = DateTime.Today.AddMonths(12);
            TaiDuLieu();
        }

        void TaiDuLieu()
        {
            try
            {
                cboThuoc.DataSource = KhoThuoc.TimThuoc("");
                cboThuoc.DisplayMember = "TenThuoc";
                cboThuoc.ValueMember = "MaThuoc";

                cboNCC.DataSource = KhoThuoc.LayNhaCungCap();
                cboNCC.DisplayMember = "TenNCC";
                cboNCC.ValueMember = "MaNCC";

                dgv.DataSource = KhoThuoc.LayDanhSachLo();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL:\n" + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            try
            {
                string maLo;
                string loi = KhoThuoc.NhapLo(
                    Convert.ToString(cboThuoc.SelectedValue),
                    Convert.ToString(cboNCC.SelectedValue),
                    dtpNgayNhap.Value.Date,
                    dtpHanDung.Value.Date,
                    (int)numSoLuong.Value,
                    out maLo);
                if (loi != null) { MessageBox.Show(loi, "Không thể nhập kho", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                MessageBox.Show("Đã nhập lô thuốc " + maLo + " vào kho.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgv.DataSource = KhoThuoc.LayDanhSachLo();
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
