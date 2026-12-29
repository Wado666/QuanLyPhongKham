using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyNhaThuoc.BLL;

namespace QuanLyNhaThuoc.GUI
{
    public partial class FormNhatKy : Form
    {
        public FormNhatKy()
        {
            InitializeComponent();
        }

        private void FormNhatKy_Load(object sender, EventArgs e)
        {
            UiTheme.ApDung(this);
            if (!PhienDangNhap.CoQuyen(PhanQuyen.QuanTri))
            {
                MessageBox.Show("Chỉ quản trị viên mới được xem nhật ký hoạt động.", "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }
            dtpTuNgay.Value = DateTime.Today.AddDays(-7);
            dtpDenNgay.Value = DateTime.Today;
            TaiDuLieu();
        }

        void TaiDuLieu()
        {
            if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                MessageBox.Show("Từ ngày không được lớn hơn Đến ngày.", "Lưu ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                dgv.DataSource = KhoNhatKy.Lay(dtpTuNgay.Value.Date, dtpDenNgay.Value.Date, txtTim.Text);
                lblTong.Text = "Tổng bản ghi hiển thị: " + dgv.Rows.Count;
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

        private void btnXem_Click(object sender, EventArgs e) { TaiDuLieu(); }
        private void btnDong_Click(object sender, EventArgs e) { Close(); }
    }
}
