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

        static string Tien(object v) { return Convert.ToDecimal(v).ToString("N0", VN); }   // 3450000 -> 3.450.000
        static string Ngay(object v) { return Convert.ToDateTime(v).ToString("dd/MM/yyyy"); }

        // Mỗi báo cáo là một truy vấn vào SQL Server; tên cột giữ nguyên để FormBaoCao không phải sửa.
        public static DataTable Lay(string ten)
        {
            var t = new DataTable();
            DataTable d;
            switch (ten)
            {
                case "Doanh thu theo ngày":
                    t.Columns.Add("Ngày"); t.Columns.Add("Số hóa đơn"); t.Columns.Add("Doanh thu (VNĐ)");
                    d = Db.Bang("SELECT NgayLap, COUNT(*) AS SoHD, SUM(TongTien) AS DoanhThu FROM HoaDon GROUP BY NgayLap ORDER BY NgayLap");
                    foreach (DataRow r in d.Rows) t.Rows.Add(Ngay(r["NgayLap"]), r["SoHD"], Tien(r["DoanhThu"]));
                    break;
                case "Doanh thu theo tháng":
                    t.Columns.Add("Tháng"); t.Columns.Add("Số hóa đơn"); t.Columns.Add("Doanh thu (VNĐ)");
                    d = Db.Bang("SELECT YEAR(NgayLap) AS Nam, MONTH(NgayLap) AS Thang, COUNT(*) AS SoHD, SUM(TongTien) AS DoanhThu " +
                                "FROM HoaDon GROUP BY YEAR(NgayLap), MONTH(NgayLap) ORDER BY Nam, Thang");
                    foreach (DataRow r in d.Rows)
                        t.Rows.Add(Convert.ToInt32(r["Thang"]).ToString("00") + "/" + r["Nam"], r["SoHD"], Tien(r["DoanhThu"]));
                    break;
                case "Số lượt khám":
                    t.Columns.Add("Ngày"); t.Columns.Add("Lượt khám"); t.Columns.Add("Đã hoàn tất");
                    d = Db.Bang("SELECT NgayKham, COUNT(*) AS Luot, SUM(CASE WHEN TrangThai = N'Hoàn tất' THEN 1 ELSE 0 END) AS HoanTat " +
                                "FROM PhieuKham GROUP BY NgayKham ORDER BY NgayKham");
                    foreach (DataRow r in d.Rows) t.Rows.Add(Ngay(r["NgayKham"]), r["Luot"], r["HoanTat"]);
                    break;
                case "Thuốc bán chạy":
                    t.Columns.Add("Thuốc"); t.Columns.Add("Đơn vị"); t.Columns.Add("Số lượng bán");
                    d = Db.Bang("SELECT t.TenThuoc + ISNULL(N' ' + t.HamLuong, N'') AS Thuoc, v.TenDVT, SUM(ch.SoLuong) AS SL " +
                                "FROM ChiTietHoaDon ch JOIN Thuoc t ON t.MaThuoc = ch.MaThuoc JOIN DonViTinh v ON v.MaDVT = t.MaDVT " +
                                "GROUP BY t.MaThuoc, t.TenThuoc, t.HamLuong, v.TenDVT ORDER BY SUM(ch.SoLuong) DESC");
                    foreach (DataRow r in d.Rows) t.Rows.Add(r["Thuoc"], r["TenDVT"], r["SL"]);
                    break;
                default: // Tồn kho hiện tại: đọc từ view vw_TonKho
                    t.Columns.Add("Thuốc"); t.Columns.Add("Lô"); t.Columns.Add("Tồn"); t.Columns.Add("Hạn dùng"); t.Columns.Add("Cảnh báo");
                    d = Db.Bang("SELECT Thuoc, Lo, Ton, HanDung, CanhBao FROM vw_TonKho ORDER BY Lo");
                    foreach (DataRow r in d.Rows)
                        t.Rows.Add(r["Thuoc"], Convert.ToString(r["Lo"]).Trim(), r["Ton"],
                                   Convert.ToDateTime(r["HanDung"]).ToString("MM/yyyy"), r["CanhBao"]);
                    break;
            }
            return t;
        }
    }
}
