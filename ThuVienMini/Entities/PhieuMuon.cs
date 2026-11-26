using System;
using System.Data;

namespace ThuVienMini.Entities
{
    /// <summary>Lop thuc the ung voi bang PhieuMuon (kem TenSach lay tu JOIN).</summary>
    public class PhieuMuon
    {
        public string MaPhieu { get; set; }
        public string MaSach { get; set; }
        public string TenSach { get; set; }
        public string MaThe { get; set; }
        public string TenBanDoc { get; set; }
        public DateTime NgayMuon { get; set; }
        public DateTime HanTra { get; set; }
        public DateTime? NgayTra { get; set; }
        public decimal TienPhat { get; set; }

        public bool DaTra { get { return NgayTra.HasValue; } }

        public static PhieuMuon FromRow(DataRow row)
        {
            return new PhieuMuon
            {
                MaPhieu = row["MaPhieu"].ToString().Trim(),
                MaSach = row["MaSach"].ToString().Trim(),
                TenSach = row.Table.Columns.Contains("TenSach")
                    ? row["TenSach"].ToString() : null,
                MaThe = row["MaThe"].ToString().Trim(),
                TenBanDoc = row["TenBanDoc"].ToString(),
                NgayMuon = Convert.ToDateTime(row["NgayMuon"]),
                HanTra = Convert.ToDateTime(row["HanTra"]),
                NgayTra = row["NgayTra"] == DBNull.Value
                    ? (DateTime?)null : Convert.ToDateTime(row["NgayTra"]),
                TienPhat = Convert.ToDecimal(row["TienPhat"])
            };
        }
    }
}
