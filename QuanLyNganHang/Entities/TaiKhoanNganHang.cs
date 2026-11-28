using System;
using System.Data;

namespace QuanLyNganHang.Entities
{
    /// <summary>Lop thuc the ung voi bang TaiKhoanNganHang (tai khoan ngan hang cua khach).</summary>
    public class TaiKhoanNganHang
    {
        public string SoTaiKhoan { get; set; }
        public string MaKhachHang { get; set; }
        public LoaiTaiKhoan LoaiTK { get; set; }
        public decimal SoDu { get; set; }
        public string TrangThai { get; set; }
        public DateTime NgayMo { get; set; }

        public static TaiKhoanNganHang FromRow(DataRow row)
        {
            LoaiTaiKhoan loai;
            if (!Enum.TryParse(row["LoaiTK"].ToString().Trim(), out loai))
                loai = LoaiTaiKhoan.ThanhToan;

            return new TaiKhoanNganHang
            {
                SoTaiKhoan = row["SoTaiKhoan"].ToString().Trim(),
                MaKhachHang = row["MaKhachHang"].ToString().Trim(),
                LoaiTK = loai,
                SoDu = Convert.ToDecimal(row["SoDu"]),
                TrangThai = row["TrangThai"].ToString().Trim(),
                NgayMo = Convert.ToDateTime(row["NgayMo"])
            };
        }
    }
}
