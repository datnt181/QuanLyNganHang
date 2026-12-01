using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyNganHang.DAL
{
    /// <summary>
    /// Lop tien ich ADO.NET dung chung. Chuoi ket noi lay tu App.config (QLConn),
    /// khong viet cung trong ma nguon. Moi doi tuong ket noi dat trong khoi using.
    /// </summary>
    public static class DatabaseHelper
    {
        private static readonly string ChuoiKetNoi =
            ConfigurationManager.ConnectionStrings["QLConn"].ConnectionString;

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ChuoiKetNoi);
        }

        /// <summary>Ten CSDL (Initial Catalog) de hien thi tren StatusStrip.</summary>
        public static string TenCSDL
        {
            get
            {
                try
                {
                    return new SqlConnectionStringBuilder(ChuoiKetNoi).InitialCatalog;
                }
                catch
                {
                    return "QL_NganHang";
                }
            }
        }

        /// <summary>Thu ket noi luc khoi dong bang SELECT COUNT(*) FROM TaiKhoan.</summary>
        public static void KiemTraKetNoi()
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM TaiKhoan", conn))
            {
                conn.Open();
                cmd.ExecuteScalar();
            }
        }

        public static DataTable GetDataTable(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        /// <summary>Phien ban dung trong giao dich (P5).</summary>
        public static int ExecuteNonQuery(SqlConnection conn, SqlTransaction tran,
            string sql, params SqlParameter[] parameters)
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                return cmd.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(SqlConnection conn, SqlTransaction tran,
            string sql, params SqlParameter[] parameters)
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                return cmd.ExecuteScalar();
            }
        }

        public static SqlParameter ThamSo(string ten, SqlDbType loai, object giaTri)
        {
            return new SqlParameter(ten, loai) { Value = giaTri ?? DBNull.Value };
        }

        /// <summary>Chuyen SqlException thanh thong bao tieng Viet de hieu.</summary>
        public static string MoTaLoi(SqlException ex)
        {
            switch (ex.Number)
            {
                case 2627:
                case 2601:
                    return "Dữ liệu bị trùng (trùng khóa chính hoặc giá trị duy nhất).";
                case 547:
                    return "Vi phạm ràng buộc dữ liệu (khóa ngoại hoặc điều kiện CHECK).";
                case -1:
                case 2:
                case 53:
                case 4060:
                    return "Không kết nối được SQL Server hoặc chưa tạo CSDL QL_NganHang.\n"
                        + "Hãy chạy script Database/QL_NganHang.sql và kiểm tra chuỗi kết nối QLConn.";
                default:
                    return "Lỗi SQL Server (" + ex.Number + "): " + ex.Message;
            }
        }
    }
}
