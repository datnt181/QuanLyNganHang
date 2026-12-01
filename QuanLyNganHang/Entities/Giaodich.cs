using System;
using System.Data;

namespace QuanLyNganHang.Entities
{
    /// <summary>Lớp thực thể ứng với bảng GiaoDich (lịch sử giao dịch).</summary>
    public class GiaoDich
    {
        public int MaGD { get; set; }
        public string SoTaiKhoan { get; set; }
        public LoaiGiaoDich Loai { get; set; }
        public decimal SoTien { get; set; }
        public decimal SoDuSau { get; set; }
        public DateTime ThoiGian { get; set; }
        public string GhiChu { get; set; }

        public static GiaoDich FromRow(DataRow row)
        {
            LoaiGiaoDich loai;
            if (!Enum.TryParse(row["Loai"].ToString().Trim(), out loai))
                loai = LoaiGiaoDich.Nap;

            return new GiaoDich
            {
                MaGD = Convert.ToInt32(row["MaGD"]),
                SoTaiKhoan = row["SoTaiKhoan"].ToString().Trim(),
                Loai = loai,
                SoTien = Convert.ToDecimal(row["SoTien"]),
                SoDuSau = Convert.ToDecimal(row["SoDuSau"]),
                ThoiGian = Convert.ToDateTime(row["ThoiGian"]),
                GhiChu = row["GhiChu"] == DBNull.Value ? null : row["GhiChu"].ToString()
            };
        }
    }
}