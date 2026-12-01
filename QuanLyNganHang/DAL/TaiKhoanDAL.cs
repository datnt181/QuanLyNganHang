using System;
using System.Data;
using QuanLyNganHang.Entities;
using QuanLyNganHang.Helpers;

namespace QuanLyNganHang.DAL
{
    public class TaiKhoanDAL
    {
        /// <summary>Kiem tra dang nhap bang cau tham so hoa. Tra ve tai khoan hoac null.</summary>
        public TaiKhoan DangNhap(string username, string matKhau)
        {
            const string sql = @"
                SELECT MaTaiKhoan, Username, VaiTro, HoTen, MaKhachHang
                FROM TaiKhoan
                WHERE Username = @u AND PasswordHash = @h";

            DataTable dt = DatabaseHelper.GetDataTable(sql,
                DatabaseHelper.ThamSo("@u", SqlDbType.VarChar, username.Trim()),
                DatabaseHelper.ThamSo("@h", SqlDbType.Char,
                    MatKhauHelper.BamSHA256(matKhau)));

            return dt.Rows.Count == 0 ? null : TaiKhoan.FromRow(dt.Rows[0]);
        }

        /// <summary>Username da ton tai (khong phan biet hoa thuong).</summary>
        public bool TrungUsername(string username)
        {
            const string sql =
                "SELECT COUNT(*) FROM TaiKhoan WHERE LOWER(Username) = LOWER(@u)";

            object kq = DatabaseHelper.ExecuteScalar(sql,
                DatabaseHelper.ThamSo("@u", SqlDbType.VarChar, username.Trim()));

            return Convert.ToInt32(kq) > 0;
        }

        /// <summary>Email da ton tai (khong phan biet hoa thuong).</summary>
        public bool TrungEmail(string email)
        {
            const string sql =
                "SELECT COUNT(*) FROM TaiKhoan WHERE LOWER(Email) = LOWER(@e)";

            object kq = DatabaseHelper.ExecuteScalar(sql,
                DatabaseHelper.ThamSo("@e", SqlDbType.VarChar, email.Trim()));

            return Convert.ToInt32(kq) > 0;
        }
    }
}
