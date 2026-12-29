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
        public string MatKhauHash;
    }

    public static class KhoNguoiDung
    {
        const string TienToPBKDF2 = "PBKDF2$";
        const int SoVongLap = 100000;
        const int DoDaiSalt = 16;
        const int DoDaiHash = 32;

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

        public static string BamPBKDF2(string matKhau)
        {
            byte[] salt = new byte[DoDaiSalt];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(salt);

            using (var pbkdf2 = new Rfc2898DeriveBytes(matKhau, salt, SoVongLap, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(DoDaiHash);
                return TienToPBKDF2 + SoVongLap + "$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
            }
        }

        static bool SoSanhAnToan(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }

        static bool KiemTraMatKhau(string matKhau, string hashLuu, out bool canNangCap)
        {
            canNangCap = false;
            if (string.IsNullOrEmpty(hashLuu)) return false;

            if (hashLuu.StartsWith(TienToPBKDF2, StringComparison.Ordinal))
            {
                string[] parts = hashLuu.Split('$');
                if (parts.Length != 4) return false;
                int rounds;
                if (!int.TryParse(parts[1], out rounds) || rounds <= 0) return false;
                try
                {
                    byte[] salt = Convert.FromBase64String(parts[2]);
                    byte[] expected = Convert.FromBase64String(parts[3]);
                    using (var pbkdf2 = new Rfc2898DeriveBytes(matKhau, salt, rounds, HashAlgorithmName.SHA256))
                    {
                        byte[] actual = pbkdf2.GetBytes(expected.Length);
                        return SoSanhAnToan(actual, expected);
                    }
                }
                catch
                {
                    return false;
                }
            }

            string sha = Bam(matKhau);
            bool khop = string.Equals(sha, hashLuu, StringComparison.OrdinalIgnoreCase);
            if (khop) canNangCap = true;
            return khop;
        }

        static bool CoCotTrangThai()
        {
            object o = Db.Vo("SELECT CASE WHEN COL_LENGTH('NguoiDung', 'TrangThai') IS NOT NULL THEN 1 ELSE 0 END");
            return o != null && Convert.ToInt32(o) == 1;
        }

        static bool CoTheLuuPBKDF2()
        {
            object o = Db.Vo("SELECT ISNULL(COL_LENGTH('NguoiDung', 'MatKhauHash'), 0)");
            return o != null && Convert.ToInt32(o) >= 120;
        }

        public static NguoiDung DangNhap(string ten, string matKhau)
        {
            bool coTrangThai = CoCotTrangThai();
            string sql = coTrangThai
                ? "SELECT TenDangNhap, HoTen, VaiTro, MatKhauHash, TrangThai FROM NguoiDung WHERE TenDangNhap = @ten"
                : "SELECT TenDangNhap, HoTen, VaiTro, MatKhauHash FROM NguoiDung WHERE TenDangNhap = @ten";

            DataTable t = Db.Bang(sql, "@ten", ten);
            if (t.Rows.Count == 0) return null;

            DataRow r = t.Rows[0];
            if (coTrangThai && r["TrangThai"] != DBNull.Value && !Convert.ToBoolean(r["TrangThai"]))
                return null;

            string hashLuu = Convert.ToString(r["MatKhauHash"]).Trim();
            bool canNangCap;
            if (!KiemTraMatKhau(matKhau, hashLuu, out canNangCap)) return null;

            string user = Convert.ToString(r["TenDangNhap"]).Trim();
            if (canNangCap && CoTheLuuPBKDF2())
            {
                try
                {
                    Db.Thuc("UPDATE NguoiDung SET MatKhauHash = @h WHERE TenDangNhap = @ten",
                            "@h", BamPBKDF2(matKhau), "@ten", user);
                }
                catch { }
            }

            return new NguoiDung
            {
                TenDangNhap = user,
                HoTen = Convert.ToString(r["HoTen"]),
                VaiTro = Convert.ToString(r["VaiTro"])
            };
        }
    }
}
