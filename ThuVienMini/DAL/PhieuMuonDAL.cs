using System;
using System.Data;
using System.Data.SqlClient;
using ThuVienMini.Entities;

namespace ThuVienMini.DAL
{
    public class PhieuMuonDAL
    {
        private const string TruyVanJoin = @"
            SELECT
                PM.MaPhieu, PM.MaSach, S.TenSach, PM.MaThe, PM.TenBanDoc,
                PM.NgayMuon, PM.HanTra, PM.NgayTra, PM.TienPhat
            FROM PhieuMuon PM
            INNER JOIN Sach S ON PM.MaSach = S.MaSach";

        /// <summary>Tat ca phieu (ke ca da tra) kem ten sach; loc tra/chua tra o form.</summary>
        public DataTable LayTatCa()
        {
            return DatabaseHelper.GetDataTable(
                TruyVanJoin + " ORDER BY PM.NgayMuon DESC");
        }

        /// <summary>Phieu qua han chua tra (so voi hom nay) cho bao cao.</summary>
        public DataTable LayPhieuQuaHan()
        {
            return DatabaseHelper.GetDataTable(TruyVanJoin
                + " WHERE PM.NgayTra IS NULL AND PM.HanTra < CAST(GETDATE() AS DATE)"
                + " ORDER BY PM.HanTra");
        }

        /// <summary>So cuon the dang giu (chua tra).</summary>
        public int DemChuaTraTheoThe(string maThe)
        {
            const string sql = @"
                SELECT COUNT(*) FROM PhieuMuon
                WHERE MaThe = @MaThe AND NgayTra IS NULL";

            object kq = DatabaseHelper.ExecuteScalar(sql,
                DatabaseHelper.ThamSo("@MaThe", SqlDbType.Char, maThe));
            return Convert.ToInt32(kq);
        }

        /// <summary>The dang muon dau sach nay va chua tra.</summary>
        public bool DangMuonSach(string maThe, string maSach)
        {
            const string sql = @"
                SELECT COUNT(*) FROM PhieuMuon
                WHERE MaThe = @MaThe AND MaSach = @MaSach AND NgayTra IS NULL";

            object kq = DatabaseHelper.ExecuteScalar(sql,
                DatabaseHelper.ThamSo("@MaThe", SqlDbType.Char, maThe),
                DatabaseHelper.ThamSo("@MaSach", SqlDbType.Char, maSach));
            return Convert.ToInt32(kq) > 0;
        }

        /// <summary>Sinh ma phieu PM + yyyyMMdd + '-' + so thu tu trong ngay.</summary>
        public string SinhMaPhieu(DateTime ngayMuon)
        {
            string phan = "PM" + ngayMuon.ToString("yyyyMMdd");

            const string sql = @"
                SELECT COUNT(*) FROM PhieuMuon
                WHERE MaPhieu LIKE @Prefix + '%'";

            object kq = DatabaseHelper.ExecuteScalar(sql,
                DatabaseHelper.ThamSo("@Prefix", SqlDbType.VarChar, phan));

            int so = Convert.ToInt32(kq) + 1;
            return phan + "-" + so.ToString("D3");
        }

        /// <summary>
        /// Lap phieu trong mot giao dich: INSERT PhieuMuon + giam SoLuongCon.
        /// Neu khong con ban (khong co dong bi anh huong) thi Rollback.
        /// </summary>
        public void LapPhieu(string maPhieu, string maSach, string maThe,
            string tenBanDoc, DateTime ngayMuon)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        const string sqlGiam = @"
                            UPDATE Sach SET SoLuongCon = SoLuongCon - 1
                            WHERE MaSach = @MaSach AND SoLuongCon > 0";

                        int anhHuong = DatabaseHelper.ExecuteNonQuery(conn, tran, sqlGiam,
                            DatabaseHelper.ThamSo("@MaSach", SqlDbType.Char, maSach));

                        if (anhHuong == 0)
                            throw new InvalidOperationException("Sách vừa hết bản, không thể lập phiếu.");

                        const string sqlThem = @"
                            INSERT INTO PhieuMuon
                                (MaPhieu, MaSach, MaThe, TenBanDoc, NgayMuon, NgayTra, TienPhat)
                            VALUES
                                (@MaPhieu, @MaSach, @MaThe, @TenBanDoc, @NgayMuon, NULL, 0)";

                        DatabaseHelper.ExecuteNonQuery(conn, tran, sqlThem,
                            DatabaseHelper.ThamSo("@MaPhieu", SqlDbType.Char, maPhieu),
                            DatabaseHelper.ThamSo("@MaSach", SqlDbType.Char, maSach),
                            DatabaseHelper.ThamSo("@MaThe", SqlDbType.Char, maThe),
                            DatabaseHelper.ThamSo("@TenBanDoc", SqlDbType.NVarChar, tenBanDoc),
                            DatabaseHelper.ThamSo("@NgayMuon", SqlDbType.Date, ngayMuon.Date));

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Tra sach trong mot giao dich: cap nhat NgayTra/TienPhat + tang SoLuongCon.
        /// </summary>
        public void TraSach(string maPhieu, string maSach, DateTime ngayTra, decimal tienPhat)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        const string sqlTra = @"
                            UPDATE PhieuMuon
                            SET NgayTra = @NgayTra, TienPhat = @TienPhat
                            WHERE MaPhieu = @MaPhieu AND NgayTra IS NULL";

                        int anhHuong = DatabaseHelper.ExecuteNonQuery(conn, tran, sqlTra,
                            DatabaseHelper.ThamSo("@MaPhieu", SqlDbType.Char, maPhieu),
                            DatabaseHelper.ThamSo("@NgayTra", SqlDbType.Date, ngayTra.Date),
                            DatabaseHelper.ThamSo("@TienPhat", SqlDbType.Decimal, tienPhat));

                        if (anhHuong == 0)
                            throw new InvalidOperationException("Phiếu không tồn tại hoặc đã trả.");

                        const string sqlTang = @"
                            UPDATE Sach SET SoLuongCon = SoLuongCon + 1
                            WHERE MaSach = @MaSach";

                        DatabaseHelper.ExecuteNonQuery(conn, tran, sqlTang,
                            DatabaseHelper.ThamSo("@MaSach", SqlDbType.Char, maSach));

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
