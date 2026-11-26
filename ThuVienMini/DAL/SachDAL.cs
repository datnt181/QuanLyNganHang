using System;
using System.Data;
using ThuVienMini.Entities;

namespace ThuVienMini.DAL
{
    public class SachDAL
    {
        private const string CotChung =
            "MaSach, TenSach, TacGia, TheLoai, NamXB, SoLuong, SoLuongCon";

        public DataTable LayDanhSach()
        {
            string sql = "SELECT " + CotChung + " FROM Sach ORDER BY MaSach";
            return DatabaseHelper.GetDataTable(sql);
        }

        /// <summary>Danh sach sach con ban (SoLuongCon > 0) cho ComboBox lap phieu.</summary>
        public DataTable LaySachConBan()
        {
            string sql = "SELECT MaSach, TenSach, SoLuongCon FROM Sach "
                + "WHERE SoLuongCon > 0 ORDER BY TenSach";
            return DatabaseHelper.GetDataTable(sql);
        }

        public int ThemSach(Sach sach)
        {
            const string sql = @"
                INSERT INTO Sach
                    (MaSach, TenSach, TacGia, TheLoai, NamXB, SoLuong, SoLuongCon)
                VALUES
                    (@MaSach, @TenSach, @TacGia, @TheLoai, @NamXB, @SoLuong, @SoLuongCon)";

            return DatabaseHelper.ExecuteNonQuery(sql,
                DatabaseHelper.ThamSo("@MaSach", SqlDbType.Char, sach.MaSach),
                DatabaseHelper.ThamSo("@TenSach", SqlDbType.NVarChar, sach.TenSach),
                DatabaseHelper.ThamSo("@TacGia", SqlDbType.NVarChar, sach.TacGia),
                DatabaseHelper.ThamSo("@TheLoai", SqlDbType.VarChar, sach.TheLoai),
                DatabaseHelper.ThamSo("@NamXB", SqlDbType.Int, sach.NamXB),
                DatabaseHelper.ThamSo("@SoLuong", SqlDbType.Int, sach.SoLuong),
                DatabaseHelper.ThamSo("@SoLuongCon", SqlDbType.Int, sach.SoLuongCon));
        }

        public int SuaSach(Sach sach)
        {
            const string sql = @"
                UPDATE Sach
                SET TenSach = @TenSach,
                    TacGia = @TacGia,
                    TheLoai = @TheLoai,
                    NamXB = @NamXB,
                    SoLuong = @SoLuong,
                    SoLuongCon = @SoLuongCon
                WHERE MaSach = @MaSach";

            return DatabaseHelper.ExecuteNonQuery(sql,
                DatabaseHelper.ThamSo("@MaSach", SqlDbType.Char, sach.MaSach),
                DatabaseHelper.ThamSo("@TenSach", SqlDbType.NVarChar, sach.TenSach),
                DatabaseHelper.ThamSo("@TacGia", SqlDbType.NVarChar, sach.TacGia),
                DatabaseHelper.ThamSo("@TheLoai", SqlDbType.VarChar, sach.TheLoai),
                DatabaseHelper.ThamSo("@NamXB", SqlDbType.Int, sach.NamXB),
                DatabaseHelper.ThamSo("@SoLuong", SqlDbType.Int, sach.SoLuong),
                DatabaseHelper.ThamSo("@SoLuongCon", SqlDbType.Int, sach.SoLuongCon));
        }

        public int XoaSach(string maSach)
        {
            const string sql = "DELETE FROM Sach WHERE MaSach = @MaSach";
            return DatabaseHelper.ExecuteNonQuery(sql,
                DatabaseHelper.ThamSo("@MaSach", SqlDbType.Char, maSach));
        }

        public bool TonTai(string maSach)
        {
            const string sql = "SELECT COUNT(*) FROM Sach WHERE MaSach = @MaSach";
            object kq = DatabaseHelper.ExecuteScalar(sql,
                DatabaseHelper.ThamSo("@MaSach", SqlDbType.Char, maSach));
            return Convert.ToInt32(kq) > 0;
        }

        /// <summary>Dem so phieu chua tra cua mot dau sach (phuc vu sua/xoa).</summary>
        public int DemPhieuChuaTra(string maSach)
        {
            const string sql = @"
                SELECT COUNT(*) FROM PhieuMuon
                WHERE MaSach = @MaSach AND NgayTra IS NULL";

            object kq = DatabaseHelper.ExecuteScalar(sql,
                DatabaseHelper.ThamSo("@MaSach", SqlDbType.Char, maSach));
            return Convert.ToInt32(kq);
        }
    }
}
