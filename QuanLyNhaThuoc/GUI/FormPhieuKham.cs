using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyNhaThuoc.BLL;

namespace QuanLyNhaThuoc.GUI
{
    public partial class FormPhieuKham : Form
    {
        public FormPhieuKham()
        {
            InitializeComponent();
        }

        private void FormPhieuKham_Load(object sender, EventArgs e)
        {
            UiTheme.ApDung(this);
            if (!PhienDangNhap.CoQuyen(PhanQuyen.BenhNhan))
            {
                MessageBox.Show("Bạn không có quyền lập phiếu khám.", "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }
            dtpNgayKham.Value = DateTime.Today;
            TaiDuLieu();
        }

        void TaiDuLieu()
        {
            try
            {
                cboBenhNhan.DataSource = KhoPhieuKham.LayDanhSachBenhNhan();
                cboBenhNhan.DisplayMember = "HienThi";
                cboBenhNhan.ValueMember = "MaBN";

                cboBacSi.DataSource = KhoPhieuKham.LayDanhSachBacSi();
                cboBacSi.DisplayMember = "HoTen";
                cboBacSi.ValueMember = "TenDangNhap";

                cboDichVu.DataSource = KhoPhieuKham.LayBangGia();
                cboDichVu.DisplayMember = "HienThi";
                cboDichVu.ValueMember = "MaGia";

                dgvPhieu.DataSource = KhoPhieuKham.LayPhieuKham("Tất cả", null);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu:\n" + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLap_Click(object sender, EventArgs e)
        {
            try
            {
                string maBN = Convert.ToString(cboBenhNhan.SelectedValue);
                string bacSi = Convert.ToString(cboBacSi.SelectedValue);
                string maGia = Convert.ToString(cboDichVu.SelectedValue);
                string maPK;
                string loi = KhoPhieuKham.LapPhieu(maBN, bacSi, maGia, dtpNgayKham.Value.Date, txtTrieuChung.Text, txtChanDoan.Text, out maPK);
                if (loi != null)
                {
                    MessageBox.Show(loi, "Không thể lập phiếu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("Đã lập phiếu khám " + maPK + ".", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTrieuChung.Clear();
                txtChanDoan.Clear();
                dgvPhieu.DataSource = KhoPhieuKham.LayPhieuKham("Tất cả", null);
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
