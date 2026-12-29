using System;
using System.Data;
using System.Data.SqlClient;
using QuanLyNhaThuoc.DAL;

namespace QuanLyNhaThuoc.BLL
{
    public static class KhoThuoc
    {
        public static DataTable LayNhomThuoc()
        {
            return Db.Bang("SELECT RTRIM(MaNhom) AS MaNhom, TenNhom FROM NhomThuoc ORDER BY TenNhom");
        }

        public static DataTable LayDonViTinh()
        {
            return Db.Bang("SELECT RTRIM(MaDVT) AS MaDVT, TenDVT FROM DonViTinh ORDER BY TenDVT");
        }

        public static DataTable TimThuoc(string tuKhoa)
        {
            string k = "%" + (tuKhoa ?? "").Trim() + "%";
            const string sql =
                "SELECT RTRIM(t.MaThuoc) AS MaThuoc, t.TenThuoc, ISNULL(t.HamLuong, N'') AS HamLuong, t.GiaBan, " +
                "RTRIM(t.MaNhom) AS MaNhom, n.TenNhom, RTRIM(t.MaDVT) AS MaDVT, v.TenDVT " +
                "FROM Thuoc t " +
                "JOIN NhomThuoc n ON n.MaNhom = t.MaNhom " +
                "JOIN DonViTinh v ON v.MaDVT = t.MaDVT " +
                "WHERE (@k = '%%' OR t.TenThuoc LIKE @k OR t.MaThuoc LIKE @k) " +
                "ORDER BY t.MaThuoc";
            return Db.Bang(sql, "@k", k);
        }

        public static string ThemThuoc(string tenThuoc, string hamLuong, decimal giaBan, string maNhom, string maDVT, out string maThuoc)
        {
            PhienDangNhap.KiemTraQuyen(PhanQuyen.Kho);
            maThuoc = null;
            if (string.IsNullOrWhiteSpace(tenThuoc)) return "Tên thuốc không được để trống.";
            if (giaBan < 0) return "Giá bán không được âm.";
            if (string.IsNullOrWhiteSpace(maNhom) || string.IsNullOrWhiteSpace(maDVT)) return "Vui lòng chọn nhóm thuốc và đơn vị tính.";

            using (var c = Db.Mo())
            using (var t = c.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    object max = Db.Vo(c, t, "SELECT ISNULL(MAX(CAST(SUBSTRING(MaThuoc, 2, 10) AS INT)), 0) FROM Thuoc WITH (UPDLOCK, HOLDLOCK)");
                    string ma = "T" + (Convert.ToInt32(max) + 1).ToString("000");
                    Db.Thuc(c, t,
                        "INSERT INTO Thuoc (MaThuoc, TenThuoc, HamLuong, GiaBan, MaNhom, MaDVT) VALUES (@ma, @ten, @hl, @gia, @nhom, @dvt)",
                        "@ma", ma, "@ten", tenThuoc.Trim(),
                        "@hl", string.IsNullOrWhiteSpace(hamLuong) ? null : hamLuong.Trim(),
                        "@gia", giaBan, "@nhom", maNhom.Trim(), "@dvt", maDVT.Trim());
                    t.Commit();
                    maThuoc = ma;
                    return null;
                }
                catch (SqlException ex)
                {
                    try { t.Rollback(); } catch { }
                    return "Lỗi CSDL: " + ex.Message;
                }
            }
        }

        public static string SuaThuoc(string maThuoc, string tenThuoc, string hamLuong, decimal giaBan, string maNhom, string maDVT)
        {
            PhienDangNhap.KiemTraQuyen(PhanQuyen.Kho);
            if (string.IsNullOrWhiteSpace(maThuoc)) return "Vui lòng chọn thuốc cần sửa.";
            if (string.IsNullOrWhiteSpace(tenThuoc)) return "Tên thuốc không được để trống.";
            if (giaBan < 0) return "Giá bán không được âm.";

            Db.Thuc(
                "UPDATE Thuoc SET TenThuoc = @ten, HamLuong = @hl, GiaBan = @gia, MaNhom = @nhom, MaDVT = @dvt WHERE MaThuoc = @ma",
                "@ten", tenThuoc.Trim(),
                "@hl", string.IsNullOrWhiteSpace(hamLuong) ? null : hamLuong.Trim(),
                "@gia", giaBan, "@nhom", maNhom.Trim(), "@dvt", maDVT.Trim(), "@ma", maThuoc.Trim());
            return null;
        }

        public static string XoaThuoc(string maThuoc)
        {
            PhienDangNhap.KiemTraQuyen(PhanQuyen.Kho);
            try
            {
                Db.Thuc("DELETE FROM Thuoc WHERE MaThuoc = @ma", "@ma", (maThuoc ?? "").Trim());
                return null;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) return "Không thể xóa thuốc này vì đang được sử dụng trong lô thuốc, đơn thuốc hoặc hóa đơn.";
                return "Lỗi CSDL: " + ex.Message;
            }
        }

        public static DataTable LayNhaCungCap()
        {
            return Db.Bang("SELECT RTRIM(MaNCC) AS MaNCC, TenNCC, ISNULL(SDT, '') AS SDT, ISNULL(DiaChi, N'') AS DiaChi FROM NhaCungCap ORDER BY MaNCC");
        }

        public static string ThemNCC(string tenNCC, string sdt, string diaChi, out string maNCC)
        {
            PhienDangNhap.KiemTraQuyen(PhanQuyen.Kho);
            maNCC = null;
            if (string.IsNullOrWhiteSpace(tenNCC)) return "Tên nhà cung cấp không được để trống.";

            using (var c = Db.Mo())
            using (var t = c.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    object max = Db.Vo(c, t, "SELECT ISNULL(MAX(CAST(SUBSTRING(MaNCC, 3, 10) AS INT)), 0) FROM NhaCungCap WITH (UPDLOCK, HOLDLOCK)");
                    string ma = "NC" + (Convert.ToInt32(max) + 1).ToString("00");
                    Db.Thuc(c, t,
                        "INSERT INTO NhaCungCap (MaNCC, TenNCC, SDT, DiaChi) VALUES (@ma, @ten, @sdt, @dc)",
                        "@ma", ma, "@ten", tenNCC.Trim(),
                        "@sdt", string.IsNullOrWhiteSpace(sdt) ? null : sdt.Trim(),
                        "@dc", string.IsNullOrWhiteSpace(diaChi) ? null : diaChi.Trim());
                    t.Commit();
                    maNCC = ma;
                    return null;
                }
                catch (SqlException ex)
                {
                    try { t.Rollback(); } catch { }
                    return "Lỗi CSDL: " + ex.Message;
                }
            }
        }

        public static string SuaNCC(string maNCC, string tenNCC, string sdt, string diaChi)
        {
            PhienDangNhap.KiemTraQuyen(PhanQuyen.Kho);
            if (string.IsNullOrWhiteSpace(maNCC)) return "Vui lòng chọn nhà cung cấp.";
            if (string.IsNullOrWhiteSpace(tenNCC)) return "Tên nhà cung cấp không được để trống.";

            Db.Thuc(
                "UPDATE NhaCungCap SET TenNCC = @ten, SDT = @sdt, DiaChi = @dc WHERE MaNCC = @ma",
                "@ten", tenNCC.Trim(),
                "@sdt", string.IsNullOrWhiteSpace(sdt) ? null : sdt.Trim(),
                "@dc", string.IsNullOrWhiteSpace(diaChi) ? null : diaChi.Trim(),
                "@ma", maNCC.Trim());
            return null;
        }

        public static string XoaNCC(string maNCC)
        {
            PhienDangNhap.KiemTraQuyen(PhanQuyen.Kho);
            try
            {
                Db.Thuc("DELETE FROM NhaCungCap WHERE MaNCC = @ma", "@ma", (maNCC ?? "").Trim());
                return null;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) return "Không thể xóa nhà cung cấp này vì đang có lô thuốc tham chiếu.";
                return "Lỗi CSDL: " + ex.Message;
            }
        }

        public static DataTable LayDanhSachLo()
        {
            const string sql =
                "SELECT RTRIM(l.MaLo) AS MaLo, t.TenThuoc + ISNULL(N' ' + t.HamLuong, N'') AS Thuoc, " +
                "n.TenNCC, l.NgayNhap, l.HanDung, l.SoLuongTon " +
                "FROM LoThuoc l " +
                "JOIN Thuoc t ON t.MaThuoc = l.MaThuoc " +
                "JOIN NhaCungCap n ON n.MaNCC = l.MaNCC " +
                "ORDER BY l.NgayNhap DESC, l.MaLo DESC";
            return Db.Bang(sql);
        }

        public static string NhapLo(string maThuoc, string maNCC, DateTime ngayNhap, DateTime hanDung, int soLuong, out string maLo)
        {
            PhienDangNhap.KiemTraQuyen(PhanQuyen.Kho);
            maLo = null;
            if (string.IsNullOrWhiteSpace(maThuoc) || string.IsNullOrWhiteSpace(maNCC)) return "Vui lòng chọn thuốc và nhà cung cấp.";
            if (hanDung.Date <= ngayNhap.Date) return "Hạn dùng phải lớn hơn ngày nhập.";
            if (soLuong <= 0) return "Số lượng nhập phải lớn hơn 0.";

            using (var c = Db.Mo())
            using (var t = c.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    object max = Db.Vo(c, t, "SELECT ISNULL(MAX(CAST(SUBSTRING(MaLo, 2, 10) AS INT)), 0) FROM LoThuoc WITH (UPDLOCK, HOLDLOCK)");
                    string ma = "L" + (Convert.ToInt32(max) + 1).ToString("000");
                    Db.Thuc(c, t,
                        "INSERT INTO LoThuoc (MaLo, MaThuoc, MaNCC, NgayNhap, HanDung, SoLuongTon) VALUES (@ma, @mt, @ncc, @nn, @hd, @sl)",
                        "@ma", ma, "@mt", maThuoc.Trim(), "@ncc", maNCC.Trim(),
                        "@nn", ngayNhap.Date, "@hd", hanDung.Date, "@sl", soLuong);
                    t.Commit();
                    maLo = ma;
                    KhoNhatKy.Ghi("Nhập kho", "Nhập lô " + ma + " (thuốc " + maThuoc.Trim() + ", SL " + soLuong + ")");
                    return null;
                }
                catch (SqlException ex)
                {
                    try { t.Rollback(); } catch { }
                    return "Lỗi CSDL: " + ex.Message;
                }
            }
        }
    }
}
