using System;
using System.Data;

namespace ThuVienMini.Entities
{
    /// <summary>Lop thuc the ung voi bang Sach.</summary>
    public class Sach
    {
        public string MaSach { get; set; }
        public string TenSach { get; set; }
        public string TacGia { get; set; }
        public string TheLoai { get; set; }
        public int NamXB { get; set; }
        public int SoLuong { get; set; }
        public int SoLuongCon { get; set; }

        public static Sach FromRow(DataRow row)
        {
            return new Sach
            {
                MaSach = row["MaSach"].ToString().Trim(),
                TenSach = row["TenSach"].ToString(),
                TacGia = row["TacGia"].ToString(),
                TheLoai = row["TheLoai"].ToString().Trim(),
                NamXB = Convert.ToInt32(row["NamXB"]),
                SoLuong = Convert.ToInt32(row["SoLuong"]),
                SoLuongCon = Convert.ToInt32(row["SoLuongCon"])
            };
        }
    }
}
