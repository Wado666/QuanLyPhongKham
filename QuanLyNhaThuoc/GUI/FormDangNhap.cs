using System;
using System.Windows.Forms;
using QuanLyNhaThuoc.BLL;

namespace QuanLyNhaThuoc.GUI
{
    public partial class FormDangNhap : Form
    {
        public NguoiDung NguoiDungDangNhap;

        public FormDangNhap()
        {
            InitializeComponent();   // giao diện nằm trong FormDangNhap.Designer.cs
        }

        private void chkHien_CheckedChanged(object sender, EventArgs e)
        {
            txtMk.UseSystemPasswordChar = !chkHien.Checked;
        }

        private void BtnDn_Click(object sender, EventArgs e)
        {
            if (txtTen.Text.Trim() == "" || txtMk.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var nd = KhoNguoiDung.DangNhap(txtTen.Text.Trim(), txtMk.Text);
            if (nd == null)
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMk.Clear(); txtMk.Focus();
                return;
            }
            NguoiDungDangNhap = nd;
            DialogResult = DialogResult.OK;
        }
    }
}
