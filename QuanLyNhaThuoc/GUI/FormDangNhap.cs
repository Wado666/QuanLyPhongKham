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
            try { Icon = RibbonIcons.AppIcon(); } catch { }
            var picLogo = new System.Windows.Forms.PictureBox
            {
                Image = RibbonIcons.LogoYTe(68),
                SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom,
                Size = new System.Drawing.Size(68, 68),
                Location = new System.Drawing.Point(24, 24),
                BackColor = System.Drawing.Color.Transparent
            };
            pnBrand.Controls.Add(picLogo);
            lblBrandTitle.Location = new System.Drawing.Point(22, 108);
            lblBrandSub.Location = new System.Drawing.Point(22, 184);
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
            PhienDangNhap.HienTai = nd;
            KhoNhatKy.Ghi("Đăng nhập", "Đăng nhập thành công vào hệ thống");
            DialogResult = DialogResult.OK;
        }
    }
}
