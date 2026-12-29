using System;
using System.Data;
using System.Globalization;
using QuanLyNhaThuoc.DAL;

namespace QuanLyNhaThuoc.BLL
{
    public static class KhoBaoCao
    {
        public static readonly string[] DanhSachBaoCao =
        {
            "Doanh thu theo ngày", "Doanh thu theo tháng", "Số lượt khám",
            "Thuốc bán chạy", "Tồn kho hiện tại"
        };

        static readonly CultureInfo VN = new CultureInfo("vi-VN");

        static string Tien(object v)
        {
            if (v == null || v == DBNull.Value) return "0";
            return Convert.ToDecimal(v).ToString("N0", VN);
        }

        static string Ngay(object v)
        {
            if (v == null || v == DBNull.Value) return "";
            return Convert.ToDateTime(v).ToString("dd/MM/yyyy");
        }

        static bool CoCotTrangThaiHoaDon()
        {
            object o = Db.Vo("SELECT CASE WHEN COL_LENGTH('HoaDon', 'TrangThai') IS NOT NULL THEN 1 ELSE 0 END");
            return o != null && Convert.ToInt32(o) == 1;
        }

        public static DataTable Lay(string ten)
        {
            var t = new DataTable();
            DataTable d;
            switch (ten)
            {
                case "Doanh thu theo ngày":
                    t.Columns.Add("Ngày"); t.Columns.Add("Số hóa đơn"); t.Columns.Add("Doanh thu (VNĐ)");
                    d = Db.Bang("SELECT NgayLap, COUNT(*) AS SoHD, ISNULL(SUM(TongTien), 0) AS DoanhThu FROM HoaDon GROUP BY NgayLap ORDER BY NgayLap");
                    foreach (DataRow r in d.Rows) t.Rows.Add(Ngay(r["NgayLap"]), r["SoHD"], Tien(r["DoanhThu"]));
                    break;
                case "Doanh thu theo tháng":
                    t.Columns.Add("Tháng"); t.Columns.Add("Số hóa đơn"); t.Columns.Add("Doanh thu (VNĐ)");
                    d = Db.Bang("SELECT YEAR(NgayLap) AS Nam, MONTH(NgayLap) AS Thang, COUNT(*) AS SoHD, ISNULL(SUM(TongTien), 0) AS DoanhThu " +
                                "FROM HoaDon GROUP BY YEAR(NgayLap), MONTH(NgayLap) ORDER BY Nam, Thang");
                    foreach (DataRow r in d.Rows)
                        t.Rows.Add(Convert.ToInt32(r["Thang"]).ToString("00") + "/" + r["Nam"], r["SoHD"], Tien(r["DoanhThu"]));
                    break;
                case "Số lượt khám":
                    t.Columns.Add("Ngày"); t.Columns.Add("Lượt khám"); t.Columns.Add("Đã hoàn tất");
                    d = Db.Bang("SELECT NgayKham, COUNT(*) AS Luot, ISNULL(SUM(CASE WHEN TrangThai = N'Hoàn tất' THEN 1 ELSE 0 END), 0) AS HoanTat " +
                                "FROM PhieuKham GROUP BY NgayKham ORDER BY NgayKham");
                    foreach (DataRow r in d.Rows) t.Rows.Add(Ngay(r["NgayKham"]), r["Luot"], r["HoanTat"]);
                    break;
                case "Thuốc bán chạy":
                    t.Columns.Add("Thuốc"); t.Columns.Add("Đơn vị"); t.Columns.Add("Số lượng bán");
                    d = Db.Bang("SELECT t.TenThuoc + ISNULL(N' ' + t.HamLuong, N'') AS Thuoc, v.TenDVT, ISNULL(SUM(ch.SoLuong), 0) AS SL " +
                                "FROM ChiTietHoaDon ch JOIN Thuoc t ON t.MaThuoc = ch.MaThuoc JOIN DonViTinh v ON v.MaDVT = t.MaDVT " +
                                "GROUP BY t.MaThuoc, t.TenThuoc, t.HamLuong, v.TenDVT ORDER BY SUM(ch.SoLuong) DESC");
                    foreach (DataRow r in d.Rows) t.Rows.Add(r["Thuoc"], r["TenDVT"], r["SL"]);
                    break;
                default:
                    t.Columns.Add("Thuốc"); t.Columns.Add("Lô"); t.Columns.Add("Tồn"); t.Columns.Add("Hạn dùng"); t.Columns.Add("Cảnh báo");
                    d = Db.Bang("SELECT Thuoc, Lo, Ton, HanDung, CanhBao FROM vw_TonKho ORDER BY Lo");
                    foreach (DataRow r in d.Rows)
                        t.Rows.Add(r["Thuoc"], Convert.ToString(r["Lo"]).Trim(), r["Ton"],
                                   r["HanDung"] == DBNull.Value ? "" : Convert.ToDateTime(r["HanDung"]).ToString("MM/yyyy"), r["CanhBao"]);
                    break;
            }
            return t;
        }

        public static DataTable LayLuotKham(DateTime tuNgay, DateTime denNgay, out int tongLuot, out int soHoanTat, out decimal tyLeHoanTat)
        {
            PhienDangNhap.KiemTraQuyen(PhanQuyen.BaoCaoLuotKham);

            tongLuot = 0;
            soHoanTat = 0;
            tyLeHoanTat = 0m;

            const string sql =
                "SELECT NgayKham, COUNT(*) AS SoLuot, " +
                "ISNULL(SUM(CASE WHEN TrangThai = N'Hoàn tất' THEN 1 ELSE 0 END), 0) AS HoanTat " +
                "FROM PhieuKham " +
                "WHERE NgayKham >= @tu AND NgayKham < @den " +
                "GROUP BY NgayKham ORDER BY NgayKham";

            DataTable d = Db.Bang(sql, "@tu", tuNgay.Date, "@den", denNgay.Date.AddDays(1));
            var kq = new DataTable();
            kq.Columns.Add("Ngay", typeof(DateTime));
            kq.Columns.Add("Ngày khám", typeof(string));
            kq.Columns.Add("Tổng lượt", typeof(int));
            kq.Columns.Add("Hoàn tất", typeof(int));
            kq.Columns.Add("Tỷ lệ hoàn tất (%)", typeof(decimal));

            foreach (DataRow r in d.Rows)
            {
                DateTime ng = r["NgayKham"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(r["NgayKham"]);
                int luot = r["SoLuot"] == DBNull.Value ? 0 : Convert.ToInt32(r["SoLuot"]);
                int ht = r["HoanTat"] == DBNull.Value ? 0 : Convert.ToInt32(r["HoanTat"]);
                decimal tyLe = luot == 0 ? 0m : Math.Round((decimal)ht * 100m / luot, 1);

                tongLuot += luot;
                soHoanTat += ht;
                kq.Rows.Add(ng, ng == DateTime.MinValue ? "" : ng.ToString("dd/MM/yyyy"), luot, ht, tyLe);
            }

            tyLeHoanTat = tongLuot == 0 ? 0m : Math.Round((decimal)soHoanTat * 100m / tongLuot, 1);
            return kq;
        }

        public static DataTable LayThuocBanChay(DateTime tuNgay, DateTime denNgay, out int tongSoLuong, out decimal tongDoanhThu)
        {
            PhienDangNhap.KiemTraQuyen(PhanQuyen.BaoCaoThuocBanChay);

            tongSoLuong = 0;
            tongDoanhThu = 0m;

            bool coTrangThai = CoCotTrangThaiHoaDon();
            string sql = coTrangThai
                ? "SELECT TOP 10 t.TenThuoc + ISNULL(N' ' + t.HamLuong, N'') AS Thuoc, v.TenDVT, " +
                  "ISNULL(SUM(ch.SoLuong), 0) AS SoLuongBan, " +
                  "ISNULL(SUM(CAST(ch.SoLuong AS DECIMAL(18,0)) * ch.DonGia), 0) AS DoanhThu " +
                  "FROM ChiTietHoaDon ch " +
                  "JOIN HoaDon h ON h.MaHD = ch.MaHD " +
                  "JOIN Thuoc t ON t.MaThuoc = ch.MaThuoc " +
                  "JOIN DonViTinh v ON v.MaDVT = t.MaDVT " +
                  "WHERE h.NgayLap >= @tu AND h.NgayLap < @den AND h.TrangThai <> N'Đã hủy' " +
                  "GROUP BY t.MaThuoc, t.TenThuoc, t.HamLuong, v.TenDVT " +
                  "ORDER BY SUM(ch.SoLuong) DESC, DoanhThu DESC"
                : "SELECT TOP 10 t.TenThuoc + ISNULL(N' ' + t.HamLuong, N'') AS Thuoc, v.TenDVT, " +
                  "ISNULL(SUM(ch.SoLuong), 0) AS SoLuongBan, " +
                  "ISNULL(SUM(CAST(ch.SoLuong AS DECIMAL(18,0)) * ch.DonGia), 0) AS DoanhThu " +
                  "FROM ChiTietHoaDon ch " +
                  "JOIN HoaDon h ON h.MaHD = ch.MaHD " +
                  "JOIN Thuoc t ON t.MaThuoc = ch.MaThuoc " +
                  "JOIN DonViTinh v ON v.MaDVT = t.MaDVT " +
                  "WHERE h.NgayLap >= @tu AND h.NgayLap < @den " +
                  "GROUP BY t.MaThuoc, t.TenThuoc, t.HamLuong, v.TenDVT " +
                  "ORDER BY SUM(ch.SoLuong) DESC, DoanhThu DESC";

            DataTable d = Db.Bang(sql, "@tu", tuNgay.Date, "@den", denNgay.Date.AddDays(1));
            var kq = new DataTable();
            kq.Columns.Add("Hạng", typeof(int));
            kq.Columns.Add("Thuốc", typeof(string));
            kq.Columns.Add("Đơn vị", typeof(string));
            kq.Columns.Add("Số lượng bán", typeof(int));
            kq.Columns.Add("Doanh thu", typeof(decimal));
            kq.Columns.Add("Doanh thu (VNĐ)", typeof(string));

            int hang = 1;
            foreach (DataRow r in d.Rows)
            {
                int sl = r["SoLuongBan"] == DBNull.Value ? 0 : Convert.ToInt32(r["SoLuongBan"]);
                decimal dt = r["DoanhThu"] == DBNull.Value ? 0m : Convert.ToDecimal(r["DoanhThu"]);
                tongSoLuong += sl;
                tongDoanhThu += dt;
                kq.Rows.Add(hang++, Convert.ToString(r["Thuoc"]), Convert.ToString(r["TenDVT"]), sl, dt, dt.ToString("N0", VN));
            }
            return kq;
        }

        public static DataTable LayTonKho(string cheDoLoc)
        {
            PhienDangNhap.KiemTraQuyen(PhanQuyen.BaoCaoTonKho);

            DateTime homNay = DateTime.Today;
            DateTime sapHetHan = homNay.AddDays(30);
            const int nguongTon = 10;

            const string sql =
                "SELECT Thuoc, Lo, Ton, HanDung, " +
                "CASE WHEN HanDung < @homNay THEN N'Đã hết hạn' " +
                "     WHEN HanDung <= @sapHetHan THEN N'Sắp hết hạn' " +
                "     WHEN Ton < @nguongTon THEN N'Sắp hết hàng' " +
                "     ELSE N'' END AS CanhBao " +
                "FROM vw_TonKho " +
                "WHERE (@loc = N'Tất cả') " +
                "   OR (@loc = N'Đã hết hạn' AND HanDung < @homNay) " +
                "   OR (@loc = N'Sắp hết hạn' AND HanDung >= @homNay AND HanDung <= @sapHetHan) " +
                "   OR (@loc = N'Sắp hết hàng' AND HanDung >= @homNay AND Ton < @nguongTon) " +
                "ORDER BY HanDung, Lo";

            string loc = string.IsNullOrWhiteSpace(cheDoLoc) ? "Tất cả" : cheDoLoc;
            DataTable d = Db.Bang(sql, "@homNay", homNay, "@sapHetHan", sapHetHan, "@nguongTon", nguongTon, "@loc", loc);

            var kq = new DataTable();
            kq.Columns.Add("Thuốc", typeof(string));
            kq.Columns.Add("Lô", typeof(string));
            kq.Columns.Add("Tồn", typeof(int));
            kq.Columns.Add("Hạn dùng", typeof(string));
            kq.Columns.Add("Cảnh báo", typeof(string));

            foreach (DataRow r in d.Rows)
            {
                int ton = r["Ton"] == DBNull.Value ? 0 : Convert.ToInt32(r["Ton"]);
                string hd = r["HanDung"] == DBNull.Value ? "" : Convert.ToDateTime(r["HanDung"]).ToString("dd/MM/yyyy");
                kq.Rows.Add(Convert.ToString(r["Thuoc"]), Convert.ToString(r["Lo"]).Trim(), ton, hd, Convert.ToString(r["CanhBao"]));
            }
            return kq;
        }

        public static DataTable LayDoanhThu(DateTime tuNgay, DateTime denNgay, bool theoThang, out decimal tongDoanhThu, out int soHoaDon, out decimal trungBinh)
        {
            PhienDangNhap.KiemTraQuyen(PhanQuyen.BaoCaoDoanhThu);

            tongDoanhThu = 0m;
            soHoaDon = 0;
            trungBinh = 0m;

            bool coTrangThai = CoCotTrangThaiHoaDon();
            string dkHuy = coTrangThai ? " AND TrangThai <> N'Đã hủy' " : " ";

            string sql = theoThang
                ? "SELECT YEAR(NgayLap) AS Nam, MONTH(NgayLap) AS Thang, COUNT(*) AS SoHD, ISNULL(SUM(TongTien), 0) AS DoanhThu " +
                  "FROM HoaDon WHERE NgayLap >= @tu AND NgayLap < @den" + dkHuy +
                  "GROUP BY YEAR(NgayLap), MONTH(NgayLap) ORDER BY Nam, Thang"
                : "SELECT NgayLap, COUNT(*) AS SoHD, ISNULL(SUM(TongTien), 0) AS DoanhThu " +
                  "FROM HoaDon WHERE NgayLap >= @tu AND NgayLap < @den" + dkHuy +
                  "GROUP BY NgayLap ORDER BY NgayLap";

            DataTable d = Db.Bang(sql, "@tu", tuNgay.Date, "@den", denNgay.Date.AddDays(1));
            var kq = new DataTable();
            kq.Columns.Add("Kỳ", typeof(string));
            kq.Columns.Add("Số hóa đơn", typeof(int));
            kq.Columns.Add("Doanh thu", typeof(decimal));
            kq.Columns.Add("Doanh thu (VNĐ)", typeof(string));

            foreach (DataRow r in d.Rows)
            {
                string ky = theoThang
                    ? Convert.ToInt32(r["Thang"]).ToString("00") + "/" + r["Nam"]
                    : (r["NgayLap"] == DBNull.Value ? "" : Convert.ToDateTime(r["NgayLap"]).ToString("dd/MM/yyyy"));
                int shd = r["SoHD"] == DBNull.Value ? 0 : Convert.ToInt32(r["SoHD"]);
                decimal dt = r["DoanhThu"] == DBNull.Value ? 0m : Convert.ToDecimal(r["DoanhThu"]);
                soHoaDon += shd;
                tongDoanhThu += dt;
                kq.Rows.Add(ky, shd, dt, dt.ToString("N0", VN));
            }

            trungBinh = soHoaDon == 0 ? 0m : Math.Round(tongDoanhThu / soHoaDon, 0);
            return kq;
        }

        public static void LayTongQuan(out int tongBenhNhan, out int phieuHomNay, out int donChoCap, out int loCanhBao)
        {
            object o1 = Db.Vo("SELECT COUNT(*) FROM BenhNhan");
            object o2 = Db.Vo("SELECT COUNT(*) FROM PhieuKham WHERE NgayKham = @ngay", "@ngay", DateTime.Today);
            object o3 = Db.Vo("SELECT COUNT(*) FROM DonThuoc WHERE TrangThai = N'Chờ cấp'");
            object o4 = Db.Vo("SELECT COUNT(*) FROM vw_TonKho WHERE HanDung <= @sapHet OR Ton < @nguong", "@sapHet", DateTime.Today.AddDays(30), "@nguong", 10);

            tongBenhNhan = o1 == null ? 0 : Convert.ToInt32(o1);
            phieuHomNay = o2 == null ? 0 : Convert.ToInt32(o2);
            donChoCap = o3 == null ? 0 : Convert.ToInt32(o3);
            loCanhBao = o4 == null ? 0 : Convert.ToInt32(o4);
        }
    }
}
