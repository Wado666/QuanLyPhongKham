using System.Collections.Generic;

namespace QuanLyNhaThuoc.BLL
{
    // Bảng phân quyền duy nhất: vai trò -> danh sách quyền.
    // Muốn thêm/sửa quyền chỉ cần sửa ở đây.
    public static class PhanQuyen
    {
        public const string HeThong = "HeThong";   // tab Hệ thống (đổi mật khẩu, đăng xuất)
        public const string QuanTri = "QuanTri";   // nhóm Quản trị + Danh mục dùng chung
        public const string BaoCao = "BaoCao";
        public const string BenhNhan = "BenhNhan";
        public const string KeDon = "KeDon";       // chỉ bác sĩ
        public const string ThuPhi = "ThuPhi";     // chỉ lễ tân
        public const string Kho = "Kho";
        public const string BanThuoc = "BanThuoc";

        static readonly Dictionary<string, string[]> Bang = new Dictionary<string, string[]>
        {
            { "Quản trị viên",   new[] { HeThong, QuanTri, BaoCao } },
            { "Lễ tân",          new[] { HeThong, BenhNhan, ThuPhi } },
            { "Bác sĩ",          new[] { HeThong, BenhNhan, KeDon } },
            { "Dược sĩ",         new[] { HeThong, Kho, BanThuoc } },
        };

        public static bool Co(string vaiTro, string quyen)
        {
            string[] ds;
            if (!Bang.TryGetValue(vaiTro, out ds)) return false;
            return System.Array.IndexOf(ds, quyen) >= 0;
        }
    }
}
