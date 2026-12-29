using System;
using System.Windows.Forms;
using QuanLyNhaThuoc.BLL;
using QuanLyNhaThuoc.DAL;
using QuanLyNhaThuoc.GUI;

namespace QuanLyNhaThuoc
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Lỗi bất ngờ (mất kết nối SQL giữa chừng...) thì báo hộp thoại thay vì sập chương trình
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) =>
                MessageBox.Show("Có lỗi xảy ra:\n" + e.Exception.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

            // Kiểm tra kết nối SQL Server trước khi hiện form đăng nhập
            string loiKetNoi = Db.KiemTra();
            if (loiKetNoi != null)
            {
                MessageBox.Show(loiKetNoi, "Lỗi kết nối CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Vòng lặp: nền mờ -> đăng nhập -> form chính -> đăng xuất thì quay lại đăng nhập
            while (true)
            {
                NguoiDung nd;
                using (var nen = new FormNenDangNhap())
                {
                    nen.Show();
                    using (var fdn = new FormDangNhap())
                    {
                        fdn.StartPosition = FormStartPosition.CenterScreen;
                        fdn.TopMost = true;
                        if (fdn.ShowDialog(nen) != DialogResult.OK) return;
                        nd = fdn.NguoiDungDangNhap;
                    }
                }
                using (var fc = new FormChinh(nd))
                {
                    Application.Run(fc);
                    if (!fc.DangXuat) return;
                }
            }
        }
    }
}
