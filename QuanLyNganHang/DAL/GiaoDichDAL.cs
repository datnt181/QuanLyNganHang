using System;
using System.Data;
using System.Data.SqlClient;
using QuanLyNganHang.Entities;

namespace QuanLyNganHang.DAL
{
    public class GiaoDichDAL
    {
        private const string HOAT_DONG = "HoatDong";

        // ======================= TRA CỨU =======================

        /// <summary>Tra cứu tài khoản ngân hàng + tên chủ tài khoản. Trả về null nếu không có.</summary>
        public TaiKhoanNganHang TraCuuTaiKhoan(string soTaiKhoan, out string tenChu)
        {
            tenChu = null;
            const string sql = @"
                SELECT t.SoTaiKhoan, t.MaKhachHang, t.LoaiTK, t.SoDu, t.TrangThai,
                       t.NgayMo, k.HoTen
                FROM TaiKhoanNganHang t
                INNER JOIN KhachHang k ON k.MaKhachHang = t.MaKhachHang
                WHERE t.SoTaiKhoan = @s";

            DataTable dt = DatabaseHelper.GetDataTable(sql,
                DatabaseHelper.ThamSo("@s", SqlDbType.VarChar, soTaiKhoan.Trim()));

            if (dt.Rows.Count == 0) return null;

            tenChu = dt.Rows[0]["HoTen"].ToString().Trim();
            return TaiKhoanNganHang.FromRow(dt.Rows[0]);
        }

        /// <summary>Danh sách số tài khoản (maKhachHang = null: tất cả khách hàng).</summary>
        public DataTable LayDanhSachSoTaiKhoan(string maKhachHang, bool chiHoatDong)
        {
            const string sql = @"
                SELECT SoTaiKhoan
                FROM TaiKhoanNganHang
                WHERE (@ma IS NULL OR MaKhachHang = @ma)
                  AND (@hd = 0 OR TrangThai = 'HoatDong')
                ORDER BY SoTaiKhoan";

            return DatabaseHelper.GetDataTable(sql,
                DatabaseHelper.ThamSo("@ma", SqlDbType.Char, maKhachHang),
                DatabaseHelper.ThamSo("@hd", SqlDbType.Int, chiHoatDong ? 1 : 0));
        }

        // ======================= NGHIỆP VỤ TIỀN =======================

        /// <summary>Nạp tiền. Trả về số dư sau giao dịch.</summary>
        public decimal NapTien(string soTaiKhoan, decimal soTien, string ghiChu)
        {
            KiemTraSoTien(soTien);
            soTaiKhoan = (soTaiKhoan ?? "").Trim();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        TaiKhoanNganHang tk = KhoaTaiKhoan(conn, tran, soTaiKhoan);
                        KiemTraHopLe(tk, soTaiKhoan, "Tài khoản");

                        decimal soDuSau = tk.SoDu + soTien;
                        CapNhatSoDu(conn, tran, soTaiKhoan, soTien);
                        GhiLichSu(conn, tran, soTaiKhoan, LoaiGiaoDich.Nap,
                            soTien, soDuSau, ghiChu);

                        tran.Commit();
                        return soDuSau;
                    }
                    catch
                    {
                        HuyGiaoDich(tran);
                        throw;
                    }
                }
            }
        }

        /// <summary>Rút tiền. Trả về số dư sau giao dịch.</summary>
        public decimal RutTien(string soTaiKhoan, decimal soTien, string ghiChu)
        {
            KiemTraSoTien(soTien);
            soTaiKhoan = (soTaiKhoan ?? "").Trim();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        TaiKhoanNganHang tk = KhoaTaiKhoan(conn, tran, soTaiKhoan);
                        KiemTraHopLe(tk, soTaiKhoan, "Tài khoản");

                        if (tk.SoDu < soTien)
                            throw new InvalidOperationException(
                                "Số dư không đủ. Số dư hiện tại: "
                                + tk.SoDu.ToString("N0") + " đ.");

                        decimal soDuSau = tk.SoDu - soTien;
                        CapNhatSoDu(conn, tran, soTaiKhoan, -soTien);
                        GhiLichSu(conn, tran, soTaiKhoan, LoaiGiaoDich.Rut,
                            soTien, soDuSau, ghiChu);

                        tran.Commit();
                        return soDuSau;
                    }
                    catch
                    {
                        HuyGiaoDich(tran);
                        throw;
                    }
                }
            }
        }

        /// <summary>Chuyển khoản trong một giao dịch. Trả về số dư tài khoản nguồn sau khi chuyển.</summary>
        public decimal ChuyenKhoan(string tkNguon, string tkDich, decimal soTien, string ghiChu)
        {
            KiemTraSoTien(soTien);
            tkNguon = (tkNguon ?? "").Trim();
            tkDich = (tkDich ?? "").Trim();

            if (tkNguon == tkDich)
                throw new InvalidOperationException(
                    "Tài khoản nguồn và tài khoản đích không được trùng nhau.");

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        // Khóa theo thứ tự cố định để tránh deadlock.
                        string nho = string.CompareOrdinal(tkNguon, tkDich) < 0 ? tkNguon : tkDich;
                        string lon = nho == tkNguon ? tkDich : tkNguon;
                        TaiKhoanNganHang tk1 = KhoaTaiKhoan(conn, tran, nho);
                        TaiKhoanNganHang tk2 = KhoaTaiKhoan(conn, tran, lon);

                        TaiKhoanNganHang nguon = nho == tkNguon ? tk1 : tk2;
                        TaiKhoanNganHang dich = nho == tkNguon ? tk2 : tk1;

                        KiemTraHopLe(nguon, tkNguon, "Tài khoản nguồn");
                        KiemTraHopLe(dich, tkDich, "Tài khoản đích");

                        if (nguon.SoDu < soTien)
                            throw new InvalidOperationException(
                                "Số dư tài khoản nguồn không đủ. Số dư hiện tại: "
                                + nguon.SoDu.ToString("N0") + " đ.");

                        decimal soDuNguonSau = nguon.SoDu - soTien;
                        decimal soDuDichSau = dich.SoDu + soTien;

                        CapNhatSoDu(conn, tran, tkNguon, -soTien);
                        GhiLichSu(conn, tran, tkNguon, LoaiGiaoDich.ChuyenDi,
                            soTien, soDuNguonSau, GhiChuChuyen("Chuyển đến " + tkDich, ghiChu));

                        CapNhatSoDu(conn, tran, tkDich, soTien);
                        GhiLichSu(conn, tran, tkDich, LoaiGiaoDich.ChuyenDen,
                            soTien, soDuDichSau, GhiChuChuyen("Nhận từ " + tkNguon, ghiChu));

                        tran.Commit();
                        return soDuNguonSau;
                    }
                    catch
                    {
                        HuyGiaoDich(tran);
                        throw;
                    }
                }
            }
        }

        // ======================= LỊCH SỬ =======================

        /// <summary>
        /// Lịch sử giao dịch, mới nhất lên đầu. Tham số null/rỗng = không lọc.
        /// denNgay tính hết ngày đó (đến 23:59:59).
        /// </summary>
        public DataTable LayLichSuGiaoDich(string soTaiKhoan, DateTime? tuNgay,
            DateTime? denNgay, string loaiGD)
        {
            const string sql = @"
                SELECT MaGD, SoTaiKhoan, Loai, SoTien, SoDuSau, ThoiGian, GhiChu
                FROM GiaoDich
                WHERE (@so IS NULL OR SoTaiKhoan = @so)
                  AND (@tu IS NULL OR ThoiGian >= @tu)
                  AND (@den IS NULL OR ThoiGian < DATEADD(DAY, 1, @den))
                  AND (@loai IS NULL OR Loai = @loai)
                ORDER BY ThoiGian DESC, MaGD DESC";

            string so = string.IsNullOrWhiteSpace(soTaiKhoan) ? null : soTaiKhoan.Trim();
            string loai = string.IsNullOrWhiteSpace(loaiGD) ? null : loaiGD.Trim();

            return DatabaseHelper.GetDataTable(sql,
                DatabaseHelper.ThamSo("@so", SqlDbType.VarChar, so),
                DatabaseHelper.ThamSo("@tu", SqlDbType.DateTime,
                    tuNgay.HasValue ? (object)tuNgay.Value.Date : null),
                DatabaseHelper.ThamSo("@den", SqlDbType.DateTime,
                    denNgay.HasValue ? (object)denNgay.Value.Date : null),
                DatabaseHelper.ThamSo("@loai", SqlDbType.VarChar, loai));
        }

        // ======================= HÀM PHỤ (private) =======================

        private static void KiemTraSoTien(decimal soTien)
        {
            if (soTien <= 0)
                throw new ArgumentException("Số tiền phải lớn hơn 0.");
            if (decimal.Truncate(soTien) != soTien)
                throw new ArgumentException("Số tiền phải là số nguyên (đơn vị đồng).");
        }

        private static void KiemTraHopLe(TaiKhoanNganHang tk, string so, string nhan)
        {
            if (tk == null)
                throw new InvalidOperationException(nhan + " " + so + " không tồn tại.");
            if (tk.TrangThai != HOAT_DONG)
                throw new InvalidOperationException(nhan + " " + so
                    + " không ở trạng thái hoạt động (" + tk.TrangThai + ").");
        }

        /// <summary>Đọc tài khoản và khóa dòng (UPDLOCK) đến hết giao dịch.</summary>
        private static TaiKhoanNganHang KhoaTaiKhoan(SqlConnection conn, SqlTransaction tran,
            string soTaiKhoan)
        {
            const string sql = @"
                SELECT SoTaiKhoan, MaKhachHang, LoaiTK, SoDu, TrangThai, NgayMo
                FROM TaiKhoanNganHang WITH (UPDLOCK, ROWLOCK)
                WHERE SoTaiKhoan = @s";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add(DatabaseHelper.ThamSo("@s", SqlDbType.VarChar, soTaiKhoan));
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt.Rows.Count == 0 ? null : TaiKhoanNganHang.FromRow(dt.Rows[0]);
            }
        }

        /// <summary>Cộng (soTien &gt; 0) hoặc trừ (soTien &lt; 0) vào số dư.</summary>
        private static void CapNhatSoDu(SqlConnection conn, SqlTransaction tran,
            string soTaiKhoan, decimal soTienThayDoi)
        {
            const string sql =
                "UPDATE TaiKhoanNganHang SET SoDu = SoDu + @t WHERE SoTaiKhoan = @s";

            int n = DatabaseHelper.ExecuteNonQuery(conn, tran, sql,
                ThamSoTien("@t", soTienThayDoi),
                DatabaseHelper.ThamSo("@s", SqlDbType.VarChar, soTaiKhoan));

            if (n != 1)
                throw new InvalidOperationException(
                    "Không cập nhật được số dư tài khoản " + soTaiKhoan + ".");
        }

        private static void GhiLichSu(SqlConnection conn, SqlTransaction tran,
            string soTaiKhoan, LoaiGiaoDich loai, decimal soTien, decimal soDuSau,
            string ghiChu)
        {
            const string sql = @"
                INSERT INTO GiaoDich (SoTaiKhoan, Loai, SoTien, SoDuSau, GhiChu)
                VALUES (@s, @l, @t, @d, @g)";

            DatabaseHelper.ExecuteNonQuery(conn, tran, sql,
                DatabaseHelper.ThamSo("@s", SqlDbType.VarChar, soTaiKhoan),
                DatabaseHelper.ThamSo("@l", SqlDbType.VarChar, loai.ToString()),
                ThamSoTien("@t", soTien),
                ThamSoTien("@d", soDuSau),
                DatabaseHelper.ThamSo("@g", SqlDbType.NVarChar,
                    string.IsNullOrWhiteSpace(ghiChu) ? null : ghiChu.Trim()));
        }

        /// <summary>Tham số DECIMAL(18,2) (ThamSo mặc định scale = 0 nên tự tạo riêng).</summary>
        private static SqlParameter ThamSoTien(string ten, decimal giaTri)
        {
            return new SqlParameter(ten, SqlDbType.Decimal)
            {
                Precision = 18,
                Scale = 2,
                Value = giaTri
            };
        }

        private static string GhiChuChuyen(string macDinh, string ghiChu)
        {
            string ghiChuNguoiDung = string.IsNullOrWhiteSpace(ghiChu) ? null : ghiChu.Trim();
            string s = ghiChuNguoiDung == null ? macDinh : macDinh + ": " + ghiChuNguoiDung;
            return s.Length > 255 ? s.Substring(0, 255) : s;
        }

        private static void HuyGiaoDich(SqlTransaction tran)
        {
            try { tran.Rollback(); }
            catch { /* kết nối đã đóng/hỏng: SQL Server tự hủy giao dịch */ }
        }
    }
}