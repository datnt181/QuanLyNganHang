using System;
using System.Data;

namespace QuanLyNganHang.Entities
{
    /// <summary>Lop thuc the ung voi bang TaiKhoan (khong giu mat khau).</summary>
    public class TaiKhoan
    {
        public string MaTaiKhoan { get; set; }
        public string Username { get; set; }
        public VaiTro VaiTro { get; set; }
        public string HoTen { get; set; }
        public bool GioiTinh { get; set; }
        public string Email { get; set; }

        /// <summary>Ma khach hang lien ket (chi co voi vai tro KhachHang).</summary>
        public string MaKhachHang { get; set; }

        public bool LaAdmin { get { return VaiTro == VaiTro.Admin; } }
        public bool LaKhachHang { get { return VaiTro == VaiTro.KhachHang; } }

        public static TaiKhoan FromRow(DataRow row)
        {
            VaiTro vaiTro;
            if (!Enum.TryParse(row["VaiTro"].ToString().Trim(), out vaiTro))
                vaiTro = VaiTro.NhanVien;

            return new TaiKhoan
            {
                MaTaiKhoan = row["MaTaiKhoan"].ToString().Trim(),
                Username = row["Username"].ToString().Trim(),
                VaiTro = vaiTro,
                HoTen = row.Table.Columns.Contains("HoTen")
                    ? row["HoTen"].ToString() : null,
                MaKhachHang = row.Table.Columns.Contains("MaKhachHang")
                    && row["MaKhachHang"] != DBNull.Value
                    ? row["MaKhachHang"].ToString().Trim() : null
            };
        }
    }
}
