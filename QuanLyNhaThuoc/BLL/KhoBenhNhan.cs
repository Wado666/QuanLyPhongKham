using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using QuanLyNhaThuoc.DAL;

namespace QuanLyNhaThuoc.BLL
{
    // Lớp thực thể BenhNhan và PhieuKham (khớp Class Diagram)
    public class BenhNhan
    {
        public string MaBN;
        public string HoTen;
        public DateTime NgaySinh;
        public string GioiTinh;
        public string DiaChi;
        public string SDT;
    }

    public class PhieuKham
    {
        public string MaPK;
        public string MaBN;
        public DateTime NgayKham;
        public string BacSi;
        public string TrieuChung;
        public string ChanDoan;
        public string TrangThai;
    }

    // Truy vấn bảng BenhNhan / PhieuKham trong SQL Server
    public static class KhoBenhNhan
    {
        const string CotBN = "MaBN, HoTen, NgaySinh, GioiTinh, DiaChi, SDT";

        static BenhNhan DocBN(DataRow r)
        {
            return new BenhNhan
            {
                MaBN = Convert.ToString(r["MaBN"]).Trim(),
                HoTen = Convert.ToString(r["HoTen"]),
                NgaySinh = Convert.ToDateTime(r["NgaySinh"]),
                GioiTinh = Convert.ToString(r["GioiTinh"]),
                DiaChi = r["DiaChi"] == DBNull.Value ? "" : Convert.ToString(r["DiaChi"]),
                SDT = Convert.ToString(r["SDT"]).Trim()
            };
        }

        // Bỏ dấu tiếng Việt để tìm "nguyen" ra "Nguyễn"
        public static string KhongDau(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            string d = s.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (char c in d)
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
            return sb.ToString().Normalize(NormalizationForm.FormC).Replace('đ', 'd').Replace('Đ', 'D').ToLowerInvariant();
        }

        // Lấy toàn bộ bệnh nhân rồi lọc không dấu ở phía C# (số lượng bệnh nhân phòng khám nhỏ nên đủ nhanh)
        public static List<BenhNhan> Tim(string tuKhoa)
        {
            string k = KhongDau((tuKhoa ?? "").Trim());
            var kq = new List<BenhNhan>();
            DataTable t = Db.Bang("SELECT " + CotBN + " FROM BenhNhan ORDER BY MaBN");
            foreach (DataRow r in t.Rows)
            {
                BenhNhan bn = DocBN(r);
                if (k == "" || KhongDau(bn.MaBN).Contains(k) || KhongDau(bn.HoTen).Contains(k) || bn.SDT.Contains(k))
                    kq.Add(bn);
            }
            return kq;
        }

        public static BenhNhan Lay(string maBN)
        {
            DataTable t = Db.Bang("SELECT " + CotBN + " FROM BenhNhan WHERE MaBN = @m", "@m", maBN);
            return t.Rows.Count == 0 ? null : DocBN(t.Rows[0]);
        }

        static string TaoMa(SqlConnection c, SqlTransaction t)
        {
            object o = Db.Vo(c, t, "SELECT ISNULL(MAX(CAST(SUBSTRING(MaBN, 3, 10) AS INT)), 0) FROM BenhNhan");
            return "BN" + (Convert.ToInt32(o) + 1).ToString("000");
        }

        public static string TaoMa()
        {
            using (var c = Db.Mo()) return TaoMa(c, null);
        }

        // Trả về chuỗi lỗi, hoặc null nếu hợp lệ
        static string KiemTra(BenhNhan bn)
        {
            if (string.IsNullOrWhiteSpace(bn.HoTen)) return "Họ tên không được để trống.";
            if (bn.NgaySinh.Date > DateTime.Today) return "Ngày sinh không được lớn hơn ngày hiện tại.";
            if (string.IsNullOrWhiteSpace(bn.GioiTinh)) return "Vui lòng chọn giới tính.";
            if (string.IsNullOrWhiteSpace(bn.SDT)) return "Số điện thoại không được để trống.";
            if (bn.SDT.Length != 10 || bn.SDT[0] != '0') return "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0.";
            foreach (char c in bn.SDT)
                if (c < '0' || c > '9') return "Số điện thoại chỉ được chứa chữ số.";

            DataTable trung = Db.Bang("SELECT MaBN, HoTen FROM BenhNhan WHERE SDT = @s AND MaBN <> @m",
                                      "@s", bn.SDT, "@m", bn.MaBN ?? "");
            if (trung.Rows.Count > 0)
                return "Số điện thoại đã thuộc về bệnh nhân " + Convert.ToString(trung.Rows[0]["MaBN"]).Trim() + " - " + trung.Rows[0]["HoTen"] + ".";
            return null;
        }

        public static string Them(BenhNhan bn)
        {
            bn.HoTen = (bn.HoTen ?? "").Trim();
            string loi = KiemTra(bn);
            if (loi != null) return loi;
            try
            {
                using (var c = Db.Mo())
                using (var t = c.BeginTransaction(IsolationLevel.Serializable))
                {
                    string ma = TaoMa(c, t);   // sinh mã và chèn trong cùng một giao dịch để không bị trùng mã
                    Db.Thuc(c, t,
                        "INSERT INTO BenhNhan (MaBN, HoTen, NgaySinh, GioiTinh, DiaChi, SDT) VALUES (@ma, @ten, @ns, @gt, @dc, @sdt)",
                        "@ma", ma, "@ten", bn.HoTen, "@ns", bn.NgaySinh.Date, "@gt", bn.GioiTinh,
                        "@dc", string.IsNullOrWhiteSpace(bn.DiaChi) ? null : bn.DiaChi, "@sdt", bn.SDT);
                    t.Commit();
                    bn.MaBN = ma;
                }
                return null;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601) return "Số điện thoại hoặc mã bệnh nhân đã tồn tại.";
                return "Lỗi CSDL: " + ex.Message;
            }
        }

        public static string Sua(BenhNhan bn)
        {
            if (Lay(bn.MaBN) == null) return "Không tìm thấy bệnh nhân " + bn.MaBN + ".";
            bn.HoTen = (bn.HoTen ?? "").Trim();
            string loi = KiemTra(bn);
            if (loi != null) return loi;
            try
            {
                Db.Thuc("UPDATE BenhNhan SET HoTen = @ten, NgaySinh = @ns, GioiTinh = @gt, DiaChi = @dc, SDT = @sdt WHERE MaBN = @ma",
                        "@ten", bn.HoTen, "@ns", bn.NgaySinh.Date, "@gt", bn.GioiTinh,
                        "@dc", string.IsNullOrWhiteSpace(bn.DiaChi) ? null : bn.DiaChi, "@sdt", bn.SDT, "@ma", bn.MaBN);
                return null;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601) return "Số điện thoại đã thuộc về bệnh nhân khác.";
                return "Lỗi CSDL: " + ex.Message;
            }
        }

        public static List<PhieuKham> LichSuKham(string maBN)
        {
            var kq = new List<PhieuKham>();
            DataTable t = Db.Bang(
                "SELECT p.MaPK, p.MaBN, p.NgayKham, n.HoTen AS BacSi, p.TrieuChung, p.ChanDoan, p.TrangThai " +
                "FROM PhieuKham p JOIN NguoiDung n ON n.TenDangNhap = p.TenDangNhap " +
                "WHERE p.MaBN = @m ORDER BY p.NgayKham DESC, p.MaPK DESC", "@m", maBN);   // mới nhất lên đầu
            foreach (DataRow r in t.Rows)
                kq.Add(new PhieuKham
                {
                    MaPK = Convert.ToString(r["MaPK"]).Trim(),
                    MaBN = Convert.ToString(r["MaBN"]).Trim(),
                    NgayKham = Convert.ToDateTime(r["NgayKham"]),
                    BacSi = Convert.ToString(r["BacSi"]),
                    TrieuChung = r["TrieuChung"] == DBNull.Value ? "" : Convert.ToString(r["TrieuChung"]),
                    ChanDoan = r["ChanDoan"] == DBNull.Value ? "" : Convert.ToString(r["ChanDoan"]),
                    TrangThai = Convert.ToString(r["TrangThai"])
                });
            return kq;
        }
    }
}
