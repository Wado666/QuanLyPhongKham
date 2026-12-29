using System;
using System.Data;
using QuanLyNhaThuoc.DAL;

namespace QuanLyNhaThuoc.BLL
{
    public static class KhoNhatKy
    {
        static bool CoBangNhatKy()
        {
            object o = Db.Vo("SELECT CASE WHEN OBJECT_ID('dbo.NhatKyHoatDong', 'U') IS NOT NULL THEN 1 ELSE 0 END");
            return o != null && Convert.ToInt32(o) == 1;
        }

        public static void Ghi(string hanhDong, string chiTiet)
        {
            try
            {
                if (!CoBangNhatKy()) return;
                string user = PhienDangNhap.HienTai != null ? PhienDangNhap.HienTai.TenDangNhap : "system";
                string vaiTro = PhienDangNhap.HienTai != null ? PhienDangNhap.HienTai.VaiTro : "";
                Db.Thuc(
                    "INSERT INTO NhatKyHoatDong (TenDangNhap, VaiTro, HanhDong, ChiTiet) VALUES (@u, @vt, @hd, @ct)",
                    "@u", user,
                    "@vt", vaiTro,
                    "@hd", hanhDong ?? "",
                    "@ct", string.IsNullOrWhiteSpace(chiTiet) ? null : chiTiet);
            }
            catch
            {
            }
        }

        public static DataTable Lay(DateTime tuNgay, DateTime denNgay, string tuKhoa)
        {
            PhienDangNhap.KiemTraQuyen(PhanQuyen.QuanTri);
            if (!CoBangNhatKy()) return new DataTable();

            string k = "%" + (tuKhoa ?? "").Trim() + "%";
            const string sql =
                "SELECT TOP 500 Id, ThoiGian, TenDangNhap, VaiTro, HanhDong, ISNULL(ChiTiet, N'') AS ChiTiet " +
                "FROM NhatKyHoatDong " +
                "WHERE ThoiGian >= @tu AND ThoiGian < @den " +
                "  AND (@k = '%%' OR TenDangNhap LIKE @k OR HanhDong LIKE @k OR ChiTiet LIKE @k) " +
                "ORDER BY Id DESC";

            return Db.Bang(sql, "@tu", tuNgay.Date, "@den", denNgay.Date.AddDays(1), "@k", k);
        }
    }
}
