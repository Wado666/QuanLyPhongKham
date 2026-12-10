using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyNhaThuoc.DAL
{
    // Lớp truy cập CSDL SQL Server (database QuanLyPhongKham).
    // Chuỗi kết nối nằm trong App.config (tên "QuanLyPhongKham"); sửa Data Source cho đúng máy của bạn.
    // Tham số truyền theo cặp: "@ten", giaTri, "@ten2", giaTri2, ... (null được đổi thành DBNull).
    public static class Db
    {
        const string MacDinh = @"Data Source=.\SQLEXPRESS;Initial Catalog=QuanLyPhongKham;Integrated Security=True";

        static string ChuoiKetNoi
        {
            get
            {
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

        // ---- Dùng kết nối riêng (mở và đóng trong hàm) ----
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

        // ---- Dùng chung kết nối / giao dịch có sẵn ----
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

        // Thử kết nối khi khởi động. Trả về thông báo lỗi dễ hiểu, hoặc null nếu kết nối được.
        public static string KiemTra()
        {
            try
            {
                using (var c = Mo())
                {
                    Vo(c, null, "SELECT COUNT(*) FROM NguoiDung");
                    return null;
                }
            }
            catch (Exception ex)
            {
                return "Không kết nối được CSDL QuanLyPhongKham.\n\n" + ex.Message +
                       "\n\nKiểm tra lại:\n" +
                       "1. Đã chạy file QuanLyPhongKham.sql trong SSMS chưa.\n" +
                       "2. Dịch vụ SQL Server đang chạy.\n" +
                       "3. Data Source trong App.config (hoặc QuanLyNhaThuoc.exe.config) đúng tên máy chủ SQL của bạn.";
            }
        }
    }
}
