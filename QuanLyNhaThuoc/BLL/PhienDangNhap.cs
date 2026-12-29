using System;

namespace QuanLyNhaThuoc.BLL
{
    public static class PhienDangNhap
    {
        public static NguoiDung HienTai { get; set; }

        public static bool CoQuyen(string quyen)
        {
            if (HienTai == null || string.IsNullOrWhiteSpace(HienTai.VaiTro)) return false;
            return PhanQuyen.Co(HienTai.VaiTro, quyen);
        }

        public static void KiemTraQuyen(string quyen)
        {
            if (HienTai == null)
                throw new UnauthorizedAccessException("Chưa đăng nhập hệ thống.");
            if (!PhanQuyen.Co(HienTai.VaiTro, quyen))
                throw new UnauthorizedAccessException("Vai trò \"" + HienTai.VaiTro + "\" không có quyền thực hiện chức năng này.");
        }
    }
}
