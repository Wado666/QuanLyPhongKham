using System;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using QuanLyNhaThuoc.BLL;

namespace QuanLyNhaThuoc.GUI
{
    // Giao diện Ribbon nằm trong FormChinh.Designer.cs (mở Design view để chỉnh).
    // File này chỉ chứa phân quyền và xử lý sự kiện.
    public partial class FormChinh : RibbonForm
    {
        public bool DangXuat;
        readonly NguoiDung nd;

        public FormChinh(NguoiDung nguoiDung)
        {
            InitializeComponent();
            nd = nguoiDung;
            lblNguoiDung.Text = "Người dùng: " + nd.HoTen + "  |  Vai trò: " + nd.VaiTro;

            // Lớp 1 phân quyền: vai trò không có quyền thì bỏ hẳn tab
            if (!PhanQuyen.Co(nd.VaiTro, PhanQuyen.BenhNhan)) BoTab(tabBenhNhan, ribbonPanelBenhNhan);
            if (!PhanQuyen.Co(nd.VaiTro, PhanQuyen.Kho)) BoTab(tabKho, ribbonPanelKho);
            if (!PhanQuyen.Co(nd.VaiTro, PhanQuyen.BanThuoc)) BoTab(tabBanThuoc, ribbonPanelBanThuoc);
            if (!PhanQuyen.Co(nd.VaiTro, PhanQuyen.BaoCao)) BoTab(tabBaoCao, ribbonPanelBaoCao);

            // Lớp 2 phân quyền: nút vẫn hiện nhưng mờ nếu không có quyền
            bool qt = PhanQuyen.Co(nd.VaiTro, PhanQuyen.QuanTri);
            bool kd = PhanQuyen.Co(nd.VaiTro, PhanQuyen.KeDon);
            bool tp = PhanQuyen.Co(nd.VaiTro, PhanQuyen.ThuPhi);
            foreach (var b in new[] { btnQuanLyTaiKhoan, btnPhanQuyen, btnSaoLuu, btnPhucHoi,
                                      btnNhomThuoc, btnDonViTinh, btnBangGiaKham })
                b.Enabled = qt;
            btnThuPhiKham.Enabled = tp;
            btnKeDon.Enabled = kd;
            btnInDonThuoc.Enabled = kd;

            // Mở sẵn tab đầu tiên để Ribbon hiện các nhóm nút ngay khi vào
            tabHeThong.Checked = true;
            ribbonControl1.RecalcLayout();
        }

        void BoTab(RibbonTabItem tab, RibbonPanel panel)
        {
            ribbonControl1.Items.Remove(tab);
            ribbonControl1.Controls.Remove(panel);
        }

        // Dùng chung cho các nút demo: tên chức năng lấy từ thuộc tính Tag của nút
        private void Demo_Click(object sender, EventArgs e)
        {
            var b = (ButtonItem)sender;
            string ten = (b.Tag as string) ?? b.Text;
            MessageBox.Show("Chức năng \"" + ten + "\" - demo giao diện.\nPhần xử lý do nhóm khác trình bày.", "Demo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            DangXuat = true;
            Close();
        }

        private void btnXemBaoCao_Click(object sender, EventArgs e)
        {
            using (var f = new FormBaoCao()) f.ShowDialog(this);
        }

        // Nút "Thêm bệnh nhân" và "Tìm kiếm" cùng mở màn hình Quản lý bệnh nhân
        private void btnQuanLyBenhNhan_Click(object sender, EventArgs e)
        {
            using (var f = new FormBenhNhan()) f.ShowDialog(this);
        }

        // Nút "Bán theo đơn" mở màn hình Cấp thuốc theo đơn
        private void btnCapThuoc_Click(object sender, EventArgs e)
        {
            using (var f = new FormCapThuoc(nd)) f.ShowDialog(this);
        }
    }
}
