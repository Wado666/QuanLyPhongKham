using System;
using System.Data;
using System.Data.SqlClient;
using QuanLyNhaThuoc.DAL;

namespace QuanLyNhaThuoc.BLL
{
    public static class KhoPhieuKham
    {
        public static DataTable LayDanhSachBenhNhan()
        {
            return Db.Bang("SELECT MaBN, HoTen + N' (' + RTRIM(MaBN) + N')' AS HienThi FROM BenhNhan ORDER BY MaBN");
        }

        public static DataTable LayDanhSachBacSi()
        {
            return Db.Bang("SELECT TenDangNhap, HoTen FROM NguoiDung WHERE VaiTro IN (N'Bác sĩ', N'Quản trị viên') ORDER BY HoTen");
        }

        public static DataTable LayBangGia()
        {
            return Db.Bang("SELECT MaGia, TenDichVu, GiaKham, TenDichVu + N' (' + FORMAT(GiaKham, 'N0', 'vi-VN') + N' VNĐ)' AS HienThi FROM BangGiaKham ORDER BY MaGia");
        }

        public static DataTable LayPhieuKham(string trangThai, DateTime? ngay)
        {
            string tt = string.IsNullOrWhiteSpace(trangThai) ? "Tất cả" : trangThai;
            const string sql =
                "SELECT p.MaPK, p.MaBN, bn.HoTen AS BenhNhan, nd.HoTen AS BacSi, " +
                "ISNULL(bg.TenDichVu, N'') AS DichVu, ISNULL(bg.GiaKham, 0) AS GiaKham, " +
                "p.NgayKham, ISNULL(p.TrieuChung, N'') AS TrieuChung, ISNULL(p.ChanDoan, N'') AS ChanDoan, " +
                "p.TrangThai, p.DaThuPhi " +
                "FROM PhieuKham p " +
                "JOIN BenhNhan bn ON bn.MaBN = p.MaBN " +
                "JOIN NguoiDung nd ON nd.TenDangNhap = p.TenDangNhap " +
                "LEFT JOIN BangGiaKham bg ON bg.MaGia = p.MaGia " +
                "WHERE (@tt = N'Tất cả' OR p.TrangThai = @tt) " +
                "  AND (@ngay IS NULL OR p.NgayKham = @ngay) " +
                "ORDER BY p.NgayKham DESC, p.MaPK DESC";

            object ngParam = ngay.HasValue ? (object)ngay.Value.Date : DBNull.Value;
            return Db.Bang(sql, "@tt", tt, "@ngay", ngParam);
        }

        public static DataTable LayChoThuPhi(bool chiChuaThu)
        {
            PhienDangNhap.KiemTraQuyen(PhanQuyen.ThuPhi);
            const string sql =
                "SELECT p.MaPK, bn.HoTen AS BenhNhan, nd.HoTen AS BacSi, p.NgayKham, " +
                "ISNULL(bg.TenDichVu, N'Chưa chọn') AS DichVu, ISNULL(bg.GiaKham, 0) AS GiaKham, " +
                "p.TrangThai, p.DaThuPhi " +
                "FROM PhieuKham p " +
                "JOIN BenhNhan bn ON bn.MaBN = p.MaBN " +
                "JOIN NguoiDung nd ON nd.TenDangNhap = p.TenDangNhap " +
                "LEFT JOIN BangGiaKham bg ON bg.MaGia = p.MaGia " +
                "WHERE p.TrangThai <> N'Đã hủy' AND (@cc = 0 OR p.DaThuPhi = 0) " +
                "ORDER BY p.NgayKham DESC, p.MaPK DESC";

            return Db.Bang(sql, "@cc", chiChuaThu ? 1 : 0);
        }

        public static string LapPhieu(string maBN, string bacSi, string maGia, DateTime ngayKham, string trieuChung, string chanDoan, out string maPK)
        {
            PhienDangNhap.KiemTraQuyen(PhanQuyen.BenhNhan);
            maPK = null;
            if (string.IsNullOrWhiteSpace(maBN)) return "Vui lòng chọn bệnh nhân.";
            if (string.IsNullOrWhiteSpace(bacSi)) return "Vui lòng chọn bác sĩ khám.";

            using (var c = Db.Mo())
            using (var t = c.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    object max = Db.Vo(c, t, "SELECT ISNULL(MAX(CAST(SUBSTRING(MaPK, 3, 10) AS INT)), 0) FROM PhieuKham WITH (UPDLOCK, HOLDLOCK)");
                    string ma = "PK" + (Convert.ToInt32(max) + 1).ToString("000");
                    Db.Thuc(c, t,
                        "INSERT INTO PhieuKham (MaPK, MaBN, TenDangNhap, MaGia, NgayKham, TrieuChung, ChanDoan, TrangThai, DaThuPhi) " +
                        "VALUES (@ma, @bn, @bs, @gia, @ngay, @tc, @cd, N'Đang khám', 0)",
                        "@ma", ma, "@bn", maBN.Trim(), "@bs", bacSi.Trim(),
                        "@gia", string.IsNullOrWhiteSpace(maGia) ? null : maGia.Trim(),
                        "@ngay", ngayKham.Date,
                        "@tc", string.IsNullOrWhiteSpace(trieuChung) ? null : trieuChung.Trim(),
                        "@cd", string.IsNullOrWhiteSpace(chanDoan) ? null : chanDoan.Trim());
                    t.Commit();
                    maPK = ma;
                    return null;
                }
                catch (SqlException ex)
                {
                    try { t.Rollback(); } catch { }
                    return "Lỗi CSDL: " + ex.Message;
                }
            }
        }

        public static string CapNhatTrangThai(string maPK, string trangThaiMoi, string chanDoan)
        {
            PhienDangNhap.KiemTraQuyen(PhanQuyen.BenhNhan);
            if (string.IsNullOrWhiteSpace(maPK)) return "Vui lòng chọn phiếu khám.";
            if (trangThaiMoi != "Đang khám" && trangThaiMoi != "Hoàn tất" && trangThaiMoi != "Đã hủy")
                return "Trạng thái không hợp lệ.";

            Db.Thuc(
                "UPDATE PhieuKham SET TrangThai = @tt, ChanDoan = COALESCE(@cd, ChanDoan) WHERE MaPK = @ma",
                "@tt", trangThaiMoi,
                "@cd", string.IsNullOrWhiteSpace(chanDoan) ? null : chanDoan.Trim(),
                "@ma", maPK.Trim());
            return null;
        }

        public static string ThuPhi(string maPK)
        {
            PhienDangNhap.KiemTraQuyen(PhanQuyen.ThuPhi);
            if (string.IsNullOrWhiteSpace(maPK)) return "Vui lòng chọn phiếu khám.";

            using (var c = Db.Mo())
            using (var t = c.BeginTransaction())
            {
                try
                {
                    DataTable dt = Db.Bang(c, t,
                        "SELECT TrangThai, DaThuPhi, MaGia FROM PhieuKham WITH (UPDLOCK, HOLDLOCK) WHERE MaPK = @ma",
                        "@ma", maPK.Trim());
                    if (dt.Rows.Count == 0) return "Không tìm thấy phiếu khám " + maPK + ".";

                    DataRow r = dt.Rows[0];
                    if (Convert.ToString(r["TrangThai"]) == "Đã hủy")
                        return "Phiếu khám " + maPK + " đã bị hủy, không thể thu phí.";
                    if (Convert.ToBoolean(r["DaThuPhi"]))
                        return "Phiếu khám " + maPK + " đã được thu phí rồi.";
                    if (r["MaGia"] == DBNull.Value)
                        return "Phiếu khám " + maPK + " chưa có dịch vụ khám/bảng giá.";

                    Db.Thuc(c, t, "UPDATE PhieuKham SET DaThuPhi = 1 WHERE MaPK = @ma", "@ma", maPK.Trim());
                    t.Commit();
                    KhoNhatKy.Ghi("Thu phí khám", "Đã thu phí phiếu khám " + maPK.Trim());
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
