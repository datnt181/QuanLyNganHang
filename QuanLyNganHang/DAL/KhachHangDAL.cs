using System;
using System.Data;
using System.Data.SqlClient;
using QuanLyNganHang.Entities;
using QuanLyNganHang.Helpers;

namespace QuanLyNganHang.DAL
{
    /// <summary>
    /// Nghiep vu dang ky khach hang moi: tao KhachHang + tai khoan dang nhap
    /// (vai tro KhachHang) + mo 1 tai khoan ngan hang, tat ca trong mot giao dich.
    /// </summary>
    public class KhachHangDAL
    {
        /// <summary>CCCD da ton tai.</summary>
        public bool TrungCccd(string cccd)
        {
            const string sql = "SELECT COUNT(*) FROM KhachHang WHERE CCCD = @c";
            object kq = DatabaseHelper.ExecuteScalar(sql,
                DatabaseHelper.ThamSo("@c", SqlDbType.VarChar, cccd.Trim()));
            return Convert.ToInt32(kq) > 0;
        }

        /// <summary>Ket qua tra ve sau khi dang ky thanh cong.</summary>
        public class KetQuaDangKy
        {
            public string MaKhachHang;
            public string MaTaiKhoan;
            public string SoTaiKhoanNganHang;
        }

        /// <summary>
        /// Dang ky khach hang moi trong mot SqlTransaction.
        /// Sinh ma KhachHang (KHxxxx), ma TaiKhoan (TKxxx) va so tai khoan ngan hang.
        /// </summary>
        public KetQuaDangKy DangKyKhachHang(KhachHang kh, string username, string matKhau,
            LoaiTaiKhoan loaiTK, decimal soDuBanDau)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        string maKH = SinhMaKhachHang(conn, tran);
                        string maTK = SinhMaTaiKhoan(conn, tran);
                        string soTKNH = SinhSoTaiKhoanNganHang(conn, tran);

                        // 1) KhachHang
                        DatabaseHelper.ExecuteNonQuery(conn, tran, @"
                            INSERT INTO KhachHang
                                (MaKhachHang, HoTen, CCCD, NgaySinh, GioiTinh, SDT, DiaChi, Email)
                            VALUES
                                (@Ma, @HoTen, @CCCD, @NgaySinh, @GioiTinh, @SDT, @DiaChi, @Email)",
                            DatabaseHelper.ThamSo("@Ma", SqlDbType.Char, maKH),
                            DatabaseHelper.ThamSo("@HoTen", SqlDbType.NVarChar, kh.HoTen),
                            DatabaseHelper.ThamSo("@CCCD", SqlDbType.VarChar, kh.CCCD),
                            DatabaseHelper.ThamSo("@NgaySinh", SqlDbType.Date,
                                (object)kh.NgaySinh ?? DBNull.Value),
                            DatabaseHelper.ThamSo("@GioiTinh", SqlDbType.Bit, kh.GioiTinh),
                            DatabaseHelper.ThamSo("@SDT", SqlDbType.VarChar,
                                string.IsNullOrWhiteSpace(kh.SDT) ? (object)DBNull.Value : kh.SDT.Trim()),
                            DatabaseHelper.ThamSo("@DiaChi", SqlDbType.NVarChar,
                                string.IsNullOrWhiteSpace(kh.DiaChi) ? (object)DBNull.Value : kh.DiaChi),
                            DatabaseHelper.ThamSo("@Email", SqlDbType.VarChar,
                                string.IsNullOrWhiteSpace(kh.Email) ? (object)DBNull.Value : kh.Email.Trim()));

                        // 2) TaiKhoan dang nhap (vai tro KhachHang)
                        DatabaseHelper.ExecuteNonQuery(conn, tran, @"
                            INSERT INTO TaiKhoan
                                (MaTaiKhoan, Username, PasswordHash, VaiTro,
                                 HoTen, GioiTinh, Email, MaKhachHang)
                            VALUES
                                (@MaTK, @Username, @Hash, 'KhachHang',
                                 @HoTen, @GioiTinh, @Email, @MaKH)",
                            DatabaseHelper.ThamSo("@MaTK", SqlDbType.Char, maTK),
                            DatabaseHelper.ThamSo("@Username", SqlDbType.VarChar, username.Trim()),
                            DatabaseHelper.ThamSo("@Hash", SqlDbType.Char, MatKhauHelper.BamSHA256(matKhau)),
                            DatabaseHelper.ThamSo("@HoTen", SqlDbType.NVarChar, kh.HoTen),
                            DatabaseHelper.ThamSo("@GioiTinh", SqlDbType.Bit, kh.GioiTinh),
                            DatabaseHelper.ThamSo("@Email", SqlDbType.VarChar,
                                string.IsNullOrWhiteSpace(kh.Email) ? username.Trim() + "@khach.local" : kh.Email.Trim()),
                            DatabaseHelper.ThamSo("@MaKH", SqlDbType.Char, maKH));

                        // 3) Tai khoan ngan hang dau tien
                        DatabaseHelper.ExecuteNonQuery(conn, tran, @"
                            INSERT INTO TaiKhoanNganHang
                                (SoTaiKhoan, MaKhachHang, LoaiTK, SoDu, TrangThai)
                            VALUES
                                (@So, @MaKH, @Loai, @SoDu, 'HoatDong')",
                            DatabaseHelper.ThamSo("@So", SqlDbType.VarChar, soTKNH),
                            DatabaseHelper.ThamSo("@MaKH", SqlDbType.Char, maKH),
                            DatabaseHelper.ThamSo("@Loai", SqlDbType.VarChar, loaiTK.ToString()),
                            DatabaseHelper.ThamSo("@SoDu", SqlDbType.Decimal, soDuBanDau));

                        tran.Commit();
                        return new KetQuaDangKy
                        {
                            MaKhachHang = maKH,
                            MaTaiKhoan = maTK,
                            SoTaiKhoanNganHang = soTKNH
                        };
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        private static string SinhMaKhachHang(SqlConnection conn, SqlTransaction tran)
        {
            object kq = DatabaseHelper.ExecuteScalar(conn, tran,
                "SELECT MAX(MaKhachHang) FROM KhachHang");
            int so = 0;
            if (kq != null && kq != DBNull.Value)
                int.TryParse(kq.ToString().Trim().Substring(2), out so);
            return "KH" + (so + 1).ToString("D4");
        }

        private static string SinhMaTaiKhoan(SqlConnection conn, SqlTransaction tran)
        {
            object kq = DatabaseHelper.ExecuteScalar(conn, tran,
                "SELECT MAX(MaTaiKhoan) FROM TaiKhoan");
            int so = 0;
            if (kq != null && kq != DBNull.Value)
                int.TryParse(kq.ToString().Trim().Substring(2), out so);
            return "TK" + (so + 1).ToString("D3");
        }

        private static string SinhSoTaiKhoanNganHang(SqlConnection conn, SqlTransaction tran)
        {
            object kq = DatabaseHelper.ExecuteScalar(conn, tran,
                "SELECT MAX(CAST(SoTaiKhoan AS BIGINT)) FROM TaiKhoanNganHang");
            long so = 1000000000;
            if (kq != null && kq != DBNull.Value)
                so = Convert.ToInt64(kq);
            return (so + 1).ToString();
        }
    }
}
