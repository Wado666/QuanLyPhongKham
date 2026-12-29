using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyNhaThuoc.BLL;

namespace QuanLyNhaThuoc.GUI
{
    public partial class FormInDonThuoc : Form
    {
        public FormInDonThuoc()
        {
            InitializeComponent();
        }

        private void FormInDonThuoc_Load(object sender, EventArgs e)
        {
            UiTheme.ApDung(this);
            if (!PhienDangNhap.CoQuyen(PhanQuyen.KeDon))
            {
                MessageBox.Show("Bạn không có quyền xem/in đơn thuốc.", "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }
            TaiDanhSach();
        }

        void TaiDanhSach()
        {
            try
            {
                dgvDon.DataSource = KhoKeDon.LayDanhSachDon();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL:\n" + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvDon_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDon.SelectedRows.Count == 0) return;
            try
            {
                string maDon = Convert.ToString(dgvDon.SelectedRows[0].Cells["MaDon"].Value).Trim();
                dgvChiTiet.DataSource = KhoKeDon.LayChiTietDon(maDon);
                string bn = Convert.ToString(dgvDon.SelectedRows[0].Cells["BenhNhan"].Value);
                string bs = Convert.ToString(dgvDon.SelectedRows[0].Cells["BacSi"].Value);
                string cd = Convert.ToString(dgvDon.SelectedRows[0].Cells["ChanDoan"].Value);
                lblThongTin.Text = "Đơn: " + maDon + "   |   Bệnh nhân: " + bn + "   |   Bác sĩ: " + bs + "   |   Chẩn đoán: " + cd;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL:\n" + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            if (dgvDon.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn đơn thuốc cần in.", "Lưu ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string maDon = Convert.ToString(dgvDon.SelectedRows[0].Cells["MaDon"].Value).Trim();
            ReportHelper.XemVaIn(this, "Đơn thuốc " + maDon, lblThongTin.Text, dgvChiTiet, "Bác sĩ kê đơn ký tên");
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
