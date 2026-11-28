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
                SELECT MaTaiKhoan, Username, VaiTro, HoTen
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

        /// <summary>Sinh ma tai khoan ke tiep dang TK + 3 chu so (doc MAX).</summary>
        public string SinhMaTaiKhoan()
        {
            const string sql = "SELECT MAX(MaTaiKhoan) FROM TaiKhoan";

            object kq = DatabaseHelper.ExecuteScalar(sql);
            int so = 0;

            if (kq != null && kq != DBNull.Value)
            {
                string ma = kq.ToString().Trim();           // dang TKxxx
                int.TryParse(ma.Substring(2), out so);
            }

            return "TK" + (so + 1).ToString("D3");
        }

        /// <summary>Them tai khoan, chi luu PasswordHash. Tra ve ma tai khoan vua tao.</summary>
        public string ThemTaiKhoan(TaiKhoan tk, string matKhau)
        {
            string ma = SinhMaTaiKhoan();

            const string sql = @"
                INSERT INTO TaiKhoan
                    (MaTaiKhoan, Username, PasswordHash, VaiTro,
                     HoTen, GioiTinh, Email)
                VALUES
                    (@MaTaiKhoan, @Username, @PasswordHash, @VaiTro,
                     @HoTen, @GioiTinh, @Email)";

            DatabaseHelper.ExecuteNonQuery(sql,
                DatabaseHelper.ThamSo("@MaTaiKhoan", SqlDbType.Char, ma),
                DatabaseHelper.ThamSo("@Username", SqlDbType.VarChar, tk.Username),
                DatabaseHelper.ThamSo("@PasswordHash", SqlDbType.Char,
                    MatKhauHelper.BamSHA256(matKhau)),
                DatabaseHelper.ThamSo("@VaiTro", SqlDbType.VarChar,
                    VaiTro.NhanVien.ToString()),
                DatabaseHelper.ThamSo("@HoTen", SqlDbType.NVarChar, tk.HoTen),
                DatabaseHelper.ThamSo("@GioiTinh", SqlDbType.Bit, tk.GioiTinh),
                DatabaseHelper.ThamSo("@Email", SqlDbType.VarChar, tk.Email));

            return ma;
        }
    }
}
