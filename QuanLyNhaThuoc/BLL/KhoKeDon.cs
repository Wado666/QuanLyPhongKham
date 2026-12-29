using System;
using System.Data;
using System.Data.SqlClient;
using QuanLyNhaThuoc.DAL;

namespace QuanLyNhaThuoc.BLL
{
    public static class KhoKeDon
    {
        public static DataTable LayPhieuKhamChuaCoDon()
        {
            PhienDangNhap.KiemTraQuyen(PhanQuyen.KeDon);
            const string sql =
                "SELECT p.MaPK, RTRIM(p.MaPK) + N' - ' + bn.HoTen + N' (' + CONVERT(VARCHAR(10), p.NgayKham, 103) + N')' AS HienThi " +
                "FROM PhieuKham p " +
                "JOIN BenhNhan bn ON bn.MaBN = p.MaBN " +
                "LEFT JOIN DonThuoc d ON d.MaPK = p.MaPK " +
                "WHERE p.TrangThai <> N'Đã hủy' AND d.MaDon IS NULL " +
                "ORDER BY p.NgayKham DESC, p.MaPK DESC";
            return Db.Bang(sql);
        }

        public static DataTable LayDanhSachThuoc()
        {
            return Db.Bang("SELECT RTRIM(t.MaThuoc) AS MaThuoc, t.TenThuoc + ISNULL(N' ' + t.HamLuong, N'') + N' (' + v.TenDVT + N')' AS TenHienThi, v.TenDVT " +
                           "FROM Thuoc t JOIN DonViTinh v ON v.MaDVT = t.MaDVT ORDER BY t.TenThuoc");
        }

        public static DataTable LayDanhSachDon()
        {
            const string sql =
                "SELECT RTRIM(d.MaDon) AS MaDon, RTRIM(d.MaPK) AS MaPK, bn.HoTen AS BenhNhan, nd.HoTen AS BacSi, " +
                "d.NgayKe, d.TrangThai, ISNULL(p.ChanDoan, N'') AS ChanDoan " +
                "FROM DonThuoc d " +
                "JOIN PhieuKham p ON p.MaPK = d.MaPK " +
                "JOIN BenhNhan bn ON bn.MaBN = p.MaBN " +
                "JOIN NguoiDung nd ON nd.TenDangNhap = p.TenDangNhap " +
                "ORDER BY d.NgayKe DESC, d.MaDon DESC";
            return Db.Bang(sql);
        }

        public static DataTable LayChiTietDon(string maDon)
        {
            const string sql =
                "SELECT RTRIM(c.MaThuoc) AS MaThuoc, t.TenThuoc + ISNULL(N' ' + t.HamLuong, N'') AS Thuoc, " +
                "v.TenDVT AS DonVi, c.SoLuong, ISNULL(c.LieuDung, N'') AS LieuDung " +
                "FROM ChiTietDonThuoc c " +
                "JOIN Thuoc t ON t.MaThuoc = c.MaThuoc " +
                "JOIN DonViTinh v ON v.MaDVT = t.MaDVT " +
                "WHERE c.MaDon = @ma ORDER BY c.MaThuoc";
            return Db.Bang(sql, "@ma", (maDon ?? "").Trim());
        }

        public static string LuuDonThuoc(string maPK, DateTime ngayKe, DataTable chiTiet, out string maDon)
        {
            PhienDangNhap.KiemTraQuyen(PhanQuyen.KeDon);
            maDon = null;
            if (string.IsNullOrWhiteSpace(maPK)) return "Vui lòng chọn phiếu khám.";
            if (chiTiet == null || chiTiet.Rows.Count == 0) return "Vui lòng thêm ít nhất 1 thuốc vào đơn.";

            using (var c = Db.Mo())
            using (var t = c.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    object daCo = Db.Vo(c, t, "SELECT MaDon FROM DonThuoc WITH (UPDLOCK, HOLDLOCK) WHERE MaPK = @pk", "@pk", maPK.Trim());
                    if (daCo != null) return "Phiếu khám " + maPK + " đã có đơn thuốc " + Convert.ToString(daCo).Trim() + ".";

                    object max = Db.Vo(c, t, "SELECT ISNULL(MAX(CAST(SUBSTRING(MaDon, 3, 10) AS INT)), 0) FROM DonThuoc WITH (UPDLOCK, HOLDLOCK)");
                    string ma = "DT" + (Convert.ToInt32(max) + 1).ToString("000");

                    Db.Thuc(c, t,
                        "INSERT INTO DonThuoc (MaDon, MaPK, NgayKe, TrangThai) VALUES (@ma, @pk, @ngay, N'Chờ cấp')",
                        "@ma", ma, "@pk", maPK.Trim(), "@ngay", ngayKe.Date);

                    foreach (DataRow r in chiTiet.Rows)
                    {
                        int sl = Convert.ToInt32(r["SoLuong"]);
                        if (sl <= 0)
                        {
                            t.Rollback();
                            return "Số lượng thuốc phải lớn hơn 0.";
                        }
                        Db.Thuc(c, t,
                            "INSERT INTO ChiTietDonThuoc (MaDon, MaThuoc, SoLuong, LieuDung) VALUES (@md, @mt, @sl, @ld)",
                            "@md", ma, "@mt", Convert.ToString(r["MaThuoc"]).Trim(), "@sl", sl,
                            "@ld", string.IsNullOrWhiteSpace(Convert.ToString(r["LieuDung"])) ? null : Convert.ToString(r["LieuDung"]).Trim());
                    }

                    Db.Thuc(c, t, "UPDATE PhieuKham SET TrangThai = N'Hoàn tất' WHERE MaPK = @pk", "@pk", maPK.Trim());
                    t.Commit();
                    maDon = ma;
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
