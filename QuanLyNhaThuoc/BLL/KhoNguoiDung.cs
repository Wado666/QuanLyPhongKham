using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using QuanLyNhaThuoc.DAL;

namespace QuanLyNhaThuoc.BLL
{
    public class NguoiDung
    {
        public string TenDangNhap;
        public string HoTen;
        public string VaiTro;
        public string MatKhauHash;   // chỉ lưu mã băm SHA-256, không lưu mật khẩu thô
    }

    public static class KhoNguoiDung
    {
        public static string Bam(string matKhau)
        {
            using (var sha = SHA256.Create())
            {
                byte[] b = sha.ComputeHash(Encoding.UTF8.GetBytes(matKhau));
                var sb = new StringBuilder();
                foreach (byte x in b) sb.Append(x.ToString("x2"));
                return sb.ToString();
            }
        }

        // Truy vấn bảng NguoiDung. Trả về null nếu sai tên đăng nhập hoặc mật khẩu.
        public static NguoiDung DangNhap(string ten, string matKhau)
        {
            DataTable t = Db.Bang(
                "SELECT TenDangNhap, HoTen, VaiTro, MatKhauHash FROM NguoiDung WHERE TenDangNhap = @ten AND MatKhauHash = @h",
                "@ten", ten, "@h", Bam(matKhau));
            if (t.Rows.Count == 0) return null;
            DataRow r = t.Rows[0];
            return new NguoiDung
            {
                TenDangNhap = Convert.ToString(r["TenDangNhap"]).Trim(),
                HoTen = Convert.ToString(r["HoTen"]),
                VaiTro = Convert.ToString(r["VaiTro"]),
                MatKhauHash = Convert.ToString(r["MatKhauHash"]).Trim()
            };
        }
    }
}
