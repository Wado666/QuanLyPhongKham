using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text.RegularExpressions;

namespace QuanLyNhaThuoc.DAL
{
    public static class Db
    {
        const string MacDinh = @"Data Source=.\SQLEXPRESS;Initial Catalog=QuanLyPhongKham;Integrated Security=True";
        static string _chuoiHoatDong;

        static string ChuoiKetNoi
        {
            get
            {
                if (!string.IsNullOrEmpty(_chuoiHoatDong)) return _chuoiHoatDong;
                var cs = ConfigurationManager.ConnectionStrings["QuanLyPhongKham"];
                return cs != null ? cs.ConnectionString : MacDinh;
            }
        }

        public static SqlConnection Mo()
        {
            var c = new SqlConnection(ChuoiKetNoi);
            c.Open();
            return c;
        }

        static SqlCommand Tao(SqlConnection c, SqlTransaction t, string sql, object[] kv)
        {
            var cmd = new SqlCommand(sql, c, t);
            for (int i = 0; i + 1 < kv.Length; i += 2)
                cmd.Parameters.AddWithValue((string)kv[i], kv[i + 1] ?? DBNull.Value);
            return cmd;
        }

        public static DataTable Bang(string sql, params object[] kv)
        {
            using (var c = Mo()) return Bang(c, null, sql, kv);
        }

        public static object Vo(string sql, params object[] kv)
        {
            using (var c = Mo()) return Vo(c, null, sql, kv);
        }

        public static int Thuc(string sql, params object[] kv)
        {
            using (var c = Mo()) return Thuc(c, null, sql, kv);
        }

        public static DataTable Bang(SqlConnection c, SqlTransaction t, string sql, params object[] kv)
        {
            var dt = new DataTable();
            using (var cmd = Tao(c, t, sql, kv))
            using (var da = new SqlDataAdapter(cmd))
                da.Fill(dt);
            return dt;
        }

        public static object Vo(SqlConnection c, SqlTransaction t, string sql, params object[] kv)
        {
            using (var cmd = Tao(c, t, sql, kv))
            {
                object o = cmd.ExecuteScalar();
                return o == DBNull.Value ? null : o;
            }
        }

        public static int Thuc(SqlConnection c, SqlTransaction t, string sql, params object[] kv)
        {
            using (var cmd = Tao(c, t, sql, kv)) return cmd.ExecuteNonQuery();
        }

        static string TimFileSql(string tenFile)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] candidates =
            {
                Path.Combine(baseDir, "Database", tenFile),
                Path.GetFullPath(Path.Combine(baseDir, @"..\..\..\Database", tenFile)),
                Path.GetFullPath(Path.Combine(baseDir, @"..\..\Database", tenFile))
            };
            foreach (string p in candidates)
                if (File.Exists(p)) return p;
            return null;
        }

        static void ChayScriptSql(string connStrMaster, string duongDan)
        {
            string noiDung = File.ReadAllText(duongDan);
            string[] batches = Regex.Split(noiDung, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);
            using (var c = new SqlConnection(connStrMaster))
            {
                c.Open();
                foreach (string b in batches)
                {
                    string lenh = b.Trim();
                    if (lenh.Length == 0) continue;
                    using (var cmd = new SqlCommand(lenh, c) { CommandTimeout = 60 })
                        cmd.ExecuteNonQuery();
                }
            }
        }

        static bool ThuKhoiTaoNeuThieu(string dataSource)
        {
            var bMaster = new SqlConnectionStringBuilder
            {
                DataSource = dataSource,
                InitialCatalog = "master",
                IntegratedSecurity = true,
                ConnectTimeout = 3
            };

            try
            {
                bool daCoDb;
                using (var c = new SqlConnection(bMaster.ConnectionString))
                {
                    c.Open();
                    object o = Vo(c, null, "SELECT CASE WHEN DB_ID(N'QuanLyPhongKham') IS NOT NULL THEN 1 ELSE 0 END");
                    daCoDb = o != null && Convert.ToInt32(o) == 1;
                }

                if (!daCoDb)
                {
                    string fInit = TimFileSql("QuanLyPhongKham.sql");
                    if (fInit == null) return false;
                    ChayScriptSql(bMaster.ConnectionString, fInit);
                }

                var bApp = new SqlConnectionStringBuilder
                {
                    DataSource = dataSource,
                    InitialCatalog = "QuanLyPhongKham",
                    IntegratedSecurity = true,
                    ConnectTimeout = 3
                };

                bool thieuNangCap;
                using (var c = new SqlConnection(bApp.ConnectionString))
                {
                    c.Open();
                    object o = Vo(c, null, "SELECT CASE WHEN COL_LENGTH('HoaDon', 'TrangThai') IS NULL OR COL_LENGTH('NguoiDung', 'MatKhauHash') < 200 OR OBJECT_ID('dbo.XuatLo', 'U') IS NULL OR OBJECT_ID('dbo.NhatKyHoatDong', 'U') IS NULL THEN 1 ELSE 0 END");
                    thieuNangCap = o != null && Convert.ToInt32(o) == 1;
                }

                if (thieuNangCap)
                {
                    string fUp = TimFileSql("NangCap.sql");
                    if (fUp != null) ChayScriptSql(bMaster.ConnectionString, fUp);
                }

                _chuoiHoatDong = bApp.ConnectionString;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static string KiemTra()
        {
            var cs = ConfigurationManager.ConnectionStrings["QuanLyPhongKham"];
            string cauHinh = cs != null ? cs.ConnectionString : MacDinh;
            string dsCauHinh;
            try
            {
                dsCauHinh = new SqlConnectionStringBuilder(cauHinh).DataSource;
            }
            catch
            {
                dsCauHinh = @".\SQLEXPRESS";
            }

            string[] thuThu = { dsCauHinh, @".\SQLEXPRESS", @"(localdb)\MSSQLLocalDB", "localhost", "." };
            foreach (string ds in thuThu)
            {
                if (string.IsNullOrWhiteSpace(ds)) continue;
                if (ThuKhoiTaoNeuThieu(ds)) return null;
            }

            return "Không tìm thấy SQL Server khả dụng để chạy QuanLyPhongKham.\n\n" +
                   "Đã tự động thử: " + string.Join(", ", thuThu) + ".\n" +
                   "Vui lòng cài SQL Server Express hoặc LocalDB, hoặc sửa Data Source trong QuanLyNhaThuoc.exe.config.";
        }
    }
}
