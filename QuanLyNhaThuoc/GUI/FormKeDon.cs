using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyNhaThuoc.BLL;

namespace QuanLyNhaThuoc.GUI
{
    public partial class FormKeDon : Form
    {
        DataTable chiTiet;

        public FormKeDon()
        {
            InitializeComponent();
        }

        private void FormKeDon_Load(object sender, EventArgs e)
        {
            UiTheme.ApDung(this);
            if (!PhienDangNhap.CoQuyen(PhanQuyen.KeDon))
            {
                MessageBox.Show("Chỉ bác sĩ mới có quyền kê đơn thuốc.", "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }
            KhoiTaoBang();
            TaiDuLieu();
        }

        void KhoiTaoBang()
        {
            chiTiet = new DataTable();
            chiTiet.Columns.Add("MaThuoc", typeof(string));
            chiTiet.Columns.Add("TenThuoc", typeof(string));
            chiTiet.Columns.Add("SoLuong", typeof(int));
            chiTiet.Columns.Add("LieuDung", typeof(string));
            dgvChiTiet.DataSource = chiTiet;
        }

        void TaiDuLieu()
        {
            try
            {
                cboPhieuKham.DataSource = KhoKeDon.LayPhieuKhamChuaCoDon();
                cboPhieuKham.DisplayMember = "HienThi";
                cboPhieuKham.ValueMember = "MaPK";

                cboThuoc.DataSource = KhoKeDon.LayDanhSachThuoc();
                cboThuoc.DisplayMember = "TenHienThi";
                cboThuoc.ValueMember = "MaThuoc";
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL:\n" + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThemThuoc_Click(object sender, EventArgs e)
        {
            if (cboThuoc.SelectedValue == null) return;
            string ma = Convert.ToString(cboThuoc.SelectedValue).Trim();
            string ten = cboThuoc.Text;
            int sl = (int)numSoLuong.Value;
            string ld = txtLieuDung.Text.Trim();

            foreach (DataRow r in chiTiet.Rows)
            {
                if (Convert.ToString(r["MaThuoc"]) == ma)
                {
                    r["SoLuong"] = Convert.ToInt32(r["SoLuong"]) + sl;
                    if (!string.IsNullOrEmpty(ld)) r["LieuDung"] = ld;
                    txtLieuDung.Clear();
                    return;
                }
            }
            chiTiet.Rows.Add(ma, ten, sl, ld);
            txtLieuDung.Clear();
        }

        private void btnXoaDong_Click(object sender, EventArgs e)
        {
            if (dgvChiTiet.SelectedRows.Count == 0) return;
            int idx = dgvChiTiet.SelectedRows[0].Index;
            if (idx >= 0 && idx < chiTiet.Rows.Count) chiTiet.Rows.RemoveAt(idx);
        }

        private void btnLuuDon_Click(object sender, EventArgs e)
        {
            try
            {
                string maPK = Convert.ToString(cboPhieuKham.SelectedValue);
                string maDon;
                string loi = KhoKeDon.LuuDonThuoc(maPK, DateTime.Today, chiTiet, out maDon);
                if (loi != null)
                {
                    MessageBox.Show(loi, "Không thể lưu đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("Đã kê đơn thuốc " + maDon + " thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                chiTiet.Clear();
                TaiDuLieu();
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
