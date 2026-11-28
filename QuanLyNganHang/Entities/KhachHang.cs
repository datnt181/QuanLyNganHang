using System;
using System.Data;

namespace QuanLyNganHang.Entities
{
    /// <summary>Lop thuc the ung voi bang KhachHang.</summary>
    public class KhachHang
    {
        public string MaKhachHang { get; set; }
        public string HoTen { get; set; }
        public string CCCD { get; set; }
        public DateTime? NgaySinh { get; set; }
        public bool GioiTinh { get; set; }
        public string SDT { get; set; }
        public string DiaChi { get; set; }
        public string Email { get; set; }

        public string GioiTinhText { get { return GioiTinh ? "Nam" : "Nữ"; } }

        public static KhachHang FromRow(DataRow row)
        {
            return new KhachHang
            {
                MaKhachHang = row["MaKhachHang"].ToString().Trim(),
                HoTen = row["HoTen"].ToString(),
                CCCD = row["CCCD"].ToString().Trim(),
                NgaySinh = row["NgaySinh"] == DBNull.Value
                    ? (DateTime?)null : Convert.ToDateTime(row["NgaySinh"]),
                GioiTinh = row["GioiTinh"] != DBNull.Value && Convert.ToBoolean(row["GioiTinh"]),
                SDT = row["SDT"] == DBNull.Value ? null : row["SDT"].ToString().Trim(),
                DiaChi = row["DiaChi"] == DBNull.Value ? null : row["DiaChi"].ToString(),
                Email = row["Email"] == DBNull.Value ? null : row["Email"].ToString().Trim()
            };
        }
    }
}
