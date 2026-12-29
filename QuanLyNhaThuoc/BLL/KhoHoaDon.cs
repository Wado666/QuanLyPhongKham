using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QuanLyNhaThuoc.DAL;

namespace QuanLyNhaThuoc.BLL
{
    public static class KhoHoaDon
    {
        static bool CoCotTrangThai()
        {
            object o = Db.Vo("SELECT CASE WHEN COL_LENGTH('HoaDon', 'TrangThai') IS NOT NULL THEN 1 ELSE 0 END");
            return o != null && Convert.ToInt32(o) == 1;
        }

        static bool CoBangXuatLo(SqlConnection c, SqlTransaction t)
        {
            object o = Db.Vo(c, t, "SELECT CASE WHEN OBJECT_ID('dbo.XuatLo', 'U') IS NOT NULL THEN 1 ELSE 0 END");
            return o != null && Convert.ToInt32(o) == 1;
        }

        public static DataTable LayThuocBanLe()
        {
            const string sql =
                "SELECT RTRIM(t.MaThuoc) AS MaThuoc, " +
                "t.TenThuoc + ISNULL(N' ' + t.HamLuong, N'') AS TenThuoc, " +
                "v.TenDVT, t.GiaBan, " +
                "ISNULL((SELECT SUM(l.SoLuongTon) FROM LoThuoc l WHERE l.MaThuoc = t.MaThuoc AND l.HanDung >= CAST(GETDATE() AS DATE)), 0) AS TonConHan " +
                "FROM Thuoc t " +
                "JOIN DonViTinh v ON v.MaDVT = t.MaDVT " +
                "ORDER BY t.TenThuoc";
            return Db.Bang(sql);
        }

        public static DataTable LayDanhSachHoaDon()
        {
            bool coTrangThai = CoCotTrangThai();
            string sql = coTrangThai
                ? "SELECT RTRIM(h.MaHD) AS MaHD, nd.HoTen AS NguoiLap, h.NgayLap, h.LoaiBan, h.TongTien, h.TrangThai " +
                  "FROM HoaDon h JOIN NguoiDung nd ON nd.TenDangNhap = h.TenDangNhap ORDER BY h.NgayLap DESC, h.MaHD DESC"
                : "SELECT RTRIM(h.MaHD) AS MaHD, nd.HoTen AS NguoiLap, h.NgayLap, h.LoaiBan, h.TongTien, N'Hoàn tất' AS TrangThai " +
                  "FROM HoaDon h JOIN NguoiDung nd ON nd.TenDangNhap = h.TenDangNhap ORDER BY h.NgayLap DESC, h.MaHD DESC";
            return Db.Bang(sql);
        }

        public static DataTable LayChiTietHoaDon(string maHD)
        {
            const string sql =
                "SELECT RTRIM(c.MaThuoc) AS MaThuoc, t.TenThuoc + ISNULL(N' ' + t.HamLuong, N'') AS Thuoc, " +
                "v.TenDVT, c.SoLuong, c.DonGia, CAST(c.SoLuong AS DECIMAL(18,0)) * c.DonGia AS ThanhTien " +
                "FROM ChiTietHoaDon c " +
                "JOIN Thuoc t ON t.MaThuoc = c.MaThuoc " +
                "JOIN DonViTinh v ON v.MaDVT = t.MaDVT " +
                "WHERE c.MaHD = @hd ORDER BY c.MaThuoc";
            return Db.Bang(sql, "@hd", (maHD ?? "").Trim());
        }

        public static string BanLe(string tenDangNhap, DataTable gioHang, out string maHD, out decimal tongTien)
        {
            PhienDangNhap.KiemTraQuyen(PhanQuyen.BanThuoc);
            maHD = null;
            tongTien = 0m;
            if (gioHang == null || gioHang.Rows.Count == 0) return "Giỏ hàng đang trống.";

            using (var c = Db.Mo())
            using (var t = c.BeginTransaction())
            {
                try
                {
                    bool coXuatLo = CoBangXuatLo(c, t);
                    var loTheoThuoc = new Dictionary<string, DataTable>();
                    var thieu = new List<string>();

                    foreach (DataRow r in gioHang.Rows)
                    {
                        string maThuoc = Convert.ToString(r["MaThuoc"]).Trim();
                        string ten = Convert.ToString(r["TenThuoc"]);
                        int can = Convert.ToInt32(r["SoLuong"]);
                        if (can <= 0) return "Số lượng mua phải lớn hơn 0.";

                        DataTable lo = Db.Bang(c, t,
                            "SELECT MaLo, SoLuongTon FROM LoThuoc WITH (UPDLOCK) " +
                            "WHERE MaThuoc = @m AND SoLuongTon > 0 AND HanDung >= CAST(GETDATE() AS DATE) " +
                            "ORDER BY HanDung, MaLo",
                            "@m", maThuoc);
                        loTheoThuoc[maThuoc] = lo;

                        int ton = 0;
                        foreach (DataRow l in lo.Rows) ton += Convert.ToInt32(l["SoLuongTon"]);
                        if (ton < can) thieu.Add("- " + ten + ": cần " + can + ", tồn còn hạn " + ton);
                    }

                    if (thieu.Count > 0)
                        return "Không đủ tồn kho còn hạn:\n" + string.Join("\n", thieu.ToArray());

                    object max = Db.Vo(c, t, "SELECT ISNULL(MAX(CAST(SUBSTRING(MaHD, 3, 10) AS INT)), 0) FROM HoaDon WITH (UPDLOCK, HOLDLOCK)");
                    string hd = "HD" + (Convert.ToInt32(max) + 1).ToString("000");

                    Db.Thuc(c, t,
                        "INSERT INTO HoaDon (MaHD, TenDangNhap, NgayLap, TongTien, LoaiBan) VALUES (@hd, @u, CAST(GETDATE() AS DATE), 0, N'Bán lẻ')",
                        "@hd", hd, "@u", tenDangNhap);

                    foreach (DataRow r in gioHang.Rows)
                    {
                        string maThuoc = Convert.ToString(r["MaThuoc"]).Trim();
                        int sl = Convert.ToInt32(r["SoLuong"]);
                        decimal donGia = Convert.ToDecimal(r["DonGia"]);
                        tongTien += sl * donGia;

                        Db.Thuc(c, t,
                            "INSERT INTO ChiTietHoaDon (MaHD, MaThuoc, SoLuong, DonGia) VALUES (@hd, @mt, @sl, @dg)",
                            "@hd", hd, "@mt", maThuoc, "@sl", sl, "@dg", donGia);

                        int conCan = sl;
                        foreach (DataRow l in loTheoThuoc[maThuoc].Rows)
                        {
                            if (conCan == 0) break;
                            string maLo = Convert.ToString(l["MaLo"]).Trim();
                            int lay = Math.Min(conCan, Convert.ToInt32(l["SoLuongTon"]));
                            Db.Thuc(c, t, "UPDATE LoThuoc SET SoLuongTon = SoLuongTon - @x WHERE MaLo = @lo", "@x", lay, "@lo", maLo);
                            if (coXuatLo)
                            {
                                Db.Thuc(c, t,
                                    "INSERT INTO XuatLo (MaHD, MaLo, SoLuong) VALUES (@hd, @lo, @sl)",
                                    "@hd", hd, "@lo", maLo, "@sl", lay);
                            }
                            conCan -= lay;
                        }
                    }

                    Db.Thuc(c, t, "UPDATE HoaDon SET TongTien = @tong WHERE MaHD = @hd", "@tong", tongTien, "@hd", hd);
                    t.Commit();
                    maHD = hd;
                    KhoNhatKy.Ghi("Bán lẻ thuốc", "Lập hóa đơn bán lẻ " + hd + ", tổng tiền " + tongTien.ToString("N0") + " VNĐ");
                    return null;
                }
                catch (SqlException ex)
                {
                    try { t.Rollback(); } catch { }
                    return "Lỗi CSDL: " + ex.Message;
                }
            }
        }

        public static string HuyHoaDon(string maHD)
        {
            PhienDangNhap.KiemTraQuyen(PhanQuyen.BanThuoc);
            if (string.IsNullOrWhiteSpace(maHD)) return "Vui lòng chọn hóa đơn cần hủy.";
            if (!CoCotTrangThai()) return "CSDL chưa có cột HoaDon.TrangThai. Vui lòng chạy Database/NangCap.sql trước.";

            using (var c = Db.Mo())
            using (var t = c.BeginTransaction())
            {
                try
                {
                    object tt = Db.Vo(c, t, "SELECT TrangThai FROM HoaDon WITH (UPDLOCK, HOLDLOCK) WHERE MaHD = @hd", "@hd", maHD.Trim());
                    if (tt == null) return "Không tìm thấy hóa đơn " + maHD + ".";
                    if (Convert.ToString(tt) == "Đã hủy") return "Hóa đơn " + maHD + " đã được hủy trước đó.";

                    if (CoBangXuatLo(c, t))
                    {
                        DataTable xl = Db.Bang(c, t, "SELECT MaLo, SoLuong FROM XuatLo WHERE MaHD = @hd", "@hd", maHD.Trim());
                        foreach (DataRow r in xl.Rows)
                        {
                            Db.Thuc(c, t,
                                "UPDATE LoThuoc SET SoLuongTon = SoLuongTon + @sl WHERE MaLo = @lo",
                                "@sl", Convert.ToInt32(r["SoLuong"]),
                                "@lo", Convert.ToString(r["MaLo"]).Trim());
                        }
                    }

                    Db.Thuc(c, t, "UPDATE HoaDon SET TrangThai = N'Đã hủy' WHERE MaHD = @hd", "@hd", maHD.Trim());
                    t.Commit();
                    KhoNhatKy.Ghi("Hủy hóa đơn", "Đã hủy hóa đơn " + maHD.Trim() + " và hoàn kho (nếu có XuatLo)");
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
