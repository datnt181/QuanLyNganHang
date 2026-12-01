using System;
using System.Data;
using System.Data.SqlClient;
using QuanLyNganHang.Entities;

namespace QuanLyNganHang.DAL
{
    public class TKNH
    {
        // Tải toàn bộ danh sách tài khoản ngân hàng.
        public DataTable LayDanhSach()
        {
            return ChayBang("dbo.usp_TKNH_DanhSach");
        }

        // Lấy khách hàng để chọn khi mở thêm tài khoản ngân hàng.
        // Lấy khách hàng từ bảng KhachHang để chọn khi mở tài khoản.
        public DataTable LayKhachHang()
        {
            const string sql = @"
        SELECT MaKhachHang,
               HoTen,
               MaKhachHang + ' - ' + HoTen AS TenHienThi
        FROM dbo.KhachHang
        ORDER BY HoTen";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                DataTable bang = new DataTable();
                adapter.Fill(bang);
                return bang;
            }
        }

        // Mở tài khoản ngân hàng cho khách hàng đã tồn tại.
        public void Them(
    string soTaiKhoan,
    string maKhachHang,
    LoaiTaiKhoan loaiTK,
    decimal soDu)
        {
            if (string.IsNullOrWhiteSpace(soTaiKhoan))
                throw new ArgumentException("Hãy nhập số tài khoản.");

            if (string.IsNullOrWhiteSpace(maKhachHang))
                throw new ArgumentException("Hãy chọn khách hàng.");

            KiemTraSoDu(soDu);

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand("dbo.usp_TKNH_Them", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@SoTaiKhoan", SqlDbType.VarChar, 20)
                    .Value = soTaiKhoan.Trim();

                cmd.Parameters.Add("@MaKhachHang", SqlDbType.Char, 6)
                    .Value = maKhachHang.Trim();

                cmd.Parameters.Add("@LoaiTK", SqlDbType.VarChar, 20)
                    .Value = loaiTK.ToString();

                SqlParameter pSoDu = cmd.Parameters.Add("@SoDu", SqlDbType.Decimal);
                pSoDu.Precision = 18;
                pSoDu.Scale = 0;
                pSoDu.Value = soDu;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Sửa loại tài khoản và số dư.
        public void Sua(
            string soTaiKhoan,
            LoaiTaiKhoan loaiTK,
            decimal soDu)
        {
            KiemTraSoDu(soDu);

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd =
                new SqlCommand("dbo.usp_TKNH_Sua", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@SoTaiKhoan", SqlDbType.VarChar, 20)
                    .Value = soTaiKhoan;

                cmd.Parameters.Add("@LoaiTK", SqlDbType.VarChar, 20)
                    .Value = loaiTK.ToString();

                SqlParameter pSoDu =
                    cmd.Parameters.Add("@SoDu", SqlDbType.Decimal);
                pSoDu.Precision = 18;
                pSoDu.Scale = 0;
                pSoDu.Value = soDu;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Khóa hoặc mở khóa tài khoản.
        // trangThai nhận "Khoa" hoặc "HoatDong".
        public void DoiTrangThai(
            string soTaiKhoan,
            string trangThai)
        {
            if (trangThai != "Khoa" && trangThai != "HoatDong")
                throw new ArgumentException("Trạng thái tài khoản không hợp lệ.");

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd =
                new SqlCommand("dbo.usp_TKNH_DoiTrangThai", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@SoTaiKhoan", SqlDbType.VarChar, 20)
                    .Value = soTaiKhoan;

                cmd.Parameters.Add("@TrangThai", SqlDbType.VarChar, 10)
                    .Value = trangThai;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static DataTable ChayBang(
            string tenProcedure,
            params SqlParameter[] thamSo)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(tenProcedure, conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (thamSo != null)
                    cmd.Parameters.AddRange(thamSo);

                DataTable bang = new DataTable();
                adapter.Fill(bang);
                return bang;
            }
        }

        private static void KiemTraSoDu(decimal soDu)
        {
            if (soDu < 0 || decimal.Truncate(soDu) != soDu)
                throw new ArgumentException(
                    "Số dư phải là số nguyên không âm.");
        }
    }
}