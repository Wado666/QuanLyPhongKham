using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QuanLyNhaThuoc.DAL;

namespace QuanLyNhaThuoc.BLL
{
    // Lớp thực thể DonThuoc và ChiTietDonThuoc (khớp Class Diagram)
    public class ChiTietDon
    {
        public string MaThuoc;
        public string TenThuoc;
        public string DonVi;
        public int SoLuong;
        public string LieuDung;
    }

    public class DonThuoc
    {
        public const string ChoCap = "Chờ cấp";
        public const string DaCap = "Đã cấp";

        public string MaDon;
        public string MaPK;
        public string TenBN;
        public string BacSi;
        public DateTime NgayKe;
        public string TrangThai;
        public List<ChiTietDon> ChiTiet = new List<ChiTietDon>();
    }

    // Truy vấn DonThuoc / ChiTietDonThuoc / LoThuoc trong SQL Server
    public static class KhoDonThuoc
    {
        const string TenThuocSql = "t.TenThuoc + ISNULL(N' ' + t.HamLuong, N'')";

        // maDon = null: lấy nhiều đơn (theo chiChoCap); maDon != null: lấy đúng một đơn
        static List<DonThuoc> Tai(string maDon, bool chiChoCap)
        {
            var ds = new List<DonThuoc>();
            var theoMa = new Dictionary<string, DonThuoc>();

            DataTable h = Db.Bang(
                "SELECT d.MaDon, d.MaPK, bn.HoTen AS TenBN, nd.HoTen AS BacSi, d.NgayKe, d.TrangThai " +
                "FROM DonThuoc d " +
                "JOIN PhieuKham p ON p.MaPK = d.MaPK " +
                "JOIN BenhNhan bn ON bn.MaBN = p.MaBN " +
                "JOIN NguoiDung nd ON nd.TenDangNhap = p.TenDangNhap " +
                "WHERE (@ma IS NULL OR d.MaDon = @ma) AND (@cc = 0 OR d.TrangThai = N'Chờ cấp') " +
                "ORDER BY d.MaDon",
                "@ma", maDon, "@cc", chiChoCap ? 1 : 0);
            foreach (DataRow r in h.Rows)
            {
                var d = new DonThuoc
                {
                    MaDon = Convert.ToString(r["MaDon"]).Trim(),
                    MaPK = Convert.ToString(r["MaPK"]).Trim(),
                    TenBN = Convert.ToString(r["TenBN"]),
                    BacSi = Convert.ToString(r["BacSi"]),
                    NgayKe = Convert.ToDateTime(r["NgayKe"]),
                    TrangThai = Convert.ToString(r["TrangThai"])
                };
                ds.Add(d);
                theoMa[d.MaDon] = d;
            }
            if (ds.Count == 0) return ds;

            DataTable ct = Db.Bang(
                "SELECT c.MaDon, c.MaThuoc, " + TenThuocSql + " AS TenThuoc, v.TenDVT, c.SoLuong, c.LieuDung " +
                "FROM ChiTietDonThuoc c " +
                "JOIN Thuoc t ON t.MaThuoc = c.MaThuoc " +
                "JOIN DonViTinh v ON v.MaDVT = t.MaDVT " +
                "WHERE (@ma IS NULL OR c.MaDon = @ma) ORDER BY c.MaDon, c.MaThuoc", "@ma", maDon);
            foreach (DataRow r in ct.Rows)
            {
                DonThuoc d;
                if (!theoMa.TryGetValue(Convert.ToString(r["MaDon"]).Trim(), out d)) continue;
                d.ChiTiet.Add(new ChiTietDon
                {
                    MaThuoc = Convert.ToString(r["MaThuoc"]).Trim(),
                    TenThuoc = Convert.ToString(r["TenThuoc"]),
                    DonVi = Convert.ToString(r["TenDVT"]),
                    SoLuong = Convert.ToInt32(r["SoLuong"]),
                    LieuDung = r["LieuDung"] == DBNull.Value ? "" : Convert.ToString(r["LieuDung"])
                });
            }
            return ds;
        }

        public static List<DonThuoc> LayDon(bool chiChoCap)
        {
            return Tai(null, chiChoCap);
        }

        public static DonThuoc Lay(string maDon)
        {
            var ds = Tai(maDon, false);
            return ds.Count == 0 ? null : ds[0];
        }

        // Tồn kho = tổng SoLuongTon của các lô CÒN HẠN của thuốc đó (lô đã hết hạn không được cấp)
        public static int TonKho(string maThuoc)
        {
            object o = Db.Vo("SELECT ISNULL(SUM(SoLuongTon), 0) FROM LoThuoc WHERE MaThuoc = @m AND HanDung >= CAST(GETDATE() AS DATE)", "@m", maThuoc);
            return Convert.ToInt32(o);
        }

        // Trả về các dòng thuốc không đủ tồn kho (danh sách rỗng = đủ)
        public static List<ChiTietDon> DongThieu(DonThuoc don)
        {
            var kq = new List<ChiTietDon>();
            foreach (var c in don.ChiTiet)
                if (TonKho(c.MaThuoc) < c.SoLuong) kq.Add(c);
            return kq;
        }

        // Cấp thuốc trong MỘT giao dịch: khóa đơn, kiểm tra lại tồn kho, trừ tồn theo lô (lô hết hạn sớm trừ trước),
        // chuyển đơn sang "Đã cấp" và lập hóa đơn (HoaDon + ChiTietHoaDon, loại "Theo đơn", đơn giá = Thuoc.GiaBan).
        // Lỗi giữa chừng thì rollback, không bị trừ dở. tenDangNhap = dược sĩ đang đăng nhập (người lập hóa đơn).
        // Trả về chuỗi lỗi, hoặc null nếu thành công (khi đó maHD và tongTien là hóa đơn vừa lập).
        public static string CapThuoc(string maDon, string tenDangNhap, out string maHD, out decimal tongTien)
        {
            maHD = null; tongTien = 0;
            try
            {
                using (var c = Db.Mo())
                using (var t = c.BeginTransaction())
                {
                    object tt = Db.Vo(c, t, "SELECT TrangThai FROM DonThuoc WITH (UPDLOCK, HOLDLOCK) WHERE MaDon = @m", "@m", maDon);
                    if (tt == null) return "Không tìm thấy đơn thuốc " + maDon + ".";
                    if (Convert.ToString(tt) == DonThuoc.DaCap) return "Đơn thuốc " + maDon + " đã được cấp rồi.";

                    DataTable dong = Db.Bang(c, t,
                        "SELECT c.MaThuoc, " + TenThuocSql + " AS TenThuoc, c.SoLuong " +
                        "FROM ChiTietDonThuoc c JOIN Thuoc t ON t.MaThuoc = c.MaThuoc WHERE c.MaDon = @m", "@m", maDon);

                    // Bước 1: đọc các lô (khóa lại) và kiểm tra đủ hàng cho mọi dòng
                    var loCuaThuoc = new Dictionary<string, DataTable>();
                    var thieu = new List<string>();
                    foreach (DataRow r in dong.Rows)
                    {
                        string ma = Convert.ToString(r["MaThuoc"]).Trim();
                        int can = Convert.ToInt32(r["SoLuong"]);
                        DataTable lo = Db.Bang(c, t,
                            "SELECT MaLo, SoLuongTon FROM LoThuoc WITH (UPDLOCK) WHERE MaThuoc = @m AND SoLuongTon > 0 AND HanDung >= CAST(GETDATE() AS DATE) ORDER BY HanDung, MaLo", "@m", ma);
                        loCuaThuoc[ma] = lo;
                        int ton = 0;
                        foreach (DataRow l in lo.Rows) ton += Convert.ToInt32(l["SoLuongTon"]);
                        if (ton < can) thieu.Add("- " + r["TenThuoc"] + ": cần " + can + ", tồn " + ton);
                    }
                    if (thieu.Count > 0)
                        return "Không đủ tồn kho:\n" + string.Join("\n", thieu.ToArray());   // rollback khi thoát using

                    // Bước 2: trừ tồn theo lô
                    foreach (DataRow r in dong.Rows)
                    {
                        string ma = Convert.ToString(r["MaThuoc"]).Trim();
                        int conCan = Convert.ToInt32(r["SoLuong"]);
                        foreach (DataRow l in loCuaThuoc[ma].Rows)
                        {
                            if (conCan == 0) break;
                            int lay = Math.Min(conCan, Convert.ToInt32(l["SoLuongTon"]));
                            Db.Thuc(c, t, "UPDATE LoThuoc SET SoLuongTon = SoLuongTon - @x WHERE MaLo = @lo",
                                    "@x", lay, "@lo", Convert.ToString(l["MaLo"]).Trim());
                            conCan -= lay;
                        }
                    }

                    Db.Thuc(c, t, "UPDATE DonThuoc SET TrangThai = N'Đã cấp' WHERE MaDon = @m", "@m", maDon);

                    // Bước 3: lập hóa đơn (mã HDxxx sinh trong cùng giao dịch)
                    object max = Db.Vo(c, t, "SELECT ISNULL(MAX(CAST(SUBSTRING(MaHD, 3, 10) AS INT)), 0) FROM HoaDon WITH (UPDLOCK, HOLDLOCK)");
                    string hd = "HD" + (Convert.ToInt32(max) + 1).ToString("000");
                    Db.Thuc(c, t, "INSERT INTO HoaDon (MaHD, TenDangNhap, NgayLap, TongTien, LoaiBan) VALUES (@hd, @u, CAST(GETDATE() AS DATE), 0, N'Theo đơn')",
                            "@hd", hd, "@u", tenDangNhap);
                    Db.Thuc(c, t, "INSERT INTO ChiTietHoaDon (MaHD, MaThuoc, SoLuong, DonGia) " +
                                  "SELECT @hd, c.MaThuoc, c.SoLuong, t.GiaBan FROM ChiTietDonThuoc c JOIN Thuoc t ON t.MaThuoc = c.MaThuoc WHERE c.MaDon = @m",
                            "@hd", hd, "@m", maDon);
                    Db.Thuc(c, t, "UPDATE HoaDon SET TongTien = (SELECT SUM(SoLuong * DonGia) FROM ChiTietHoaDon WHERE MaHD = @hd) WHERE MaHD = @hd", "@hd", hd);
                    tongTien = Convert.ToDecimal(Db.Vo(c, t, "SELECT TongTien FROM HoaDon WHERE MaHD = @hd", "@hd", hd));

                    t.Commit();
                    maHD = hd;
                    KhoNhatKy.Ghi("Cấp thuốc theo đơn", "Cấp đơn " + maDon + ", lập hóa đơn " + hd);
                    return null;
                }
            }
            catch (SqlException ex)
            {
                return "Lỗi CSDL: " + ex.Message;
            }
        }
    }
}
