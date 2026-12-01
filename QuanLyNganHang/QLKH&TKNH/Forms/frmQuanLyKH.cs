using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyNganHang.DAL;
using QuanLyNganHang.Entities;

namespace QuanLyNganHang.QLKH_TKNH.Forms
{
    public partial class frmQuanLyKH : Form
    {
        public frmQuanLyKH()
        {
            InitializeComponent();
            btnQuayLai.Click += btnQuayLai_Click;
            btnSuaKH.Click += btnSuaKH_Click;
            btnKhoaKH.Click += btnKhoaKH_Click;
            btnMoKhoaKH.Click += btnMoKhoaKH_Click;
        }

        // Nút Thêm đã được nối với hàm này trong file Designer.
        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                using (frmThemKhachHang form = new frmThemKhachHang(SinhMaKhachHangMoi()))
                {
                    if (form.ShowDialog(this) != DialogResult.OK) return;
                    ThemKhachHang(form.KhachHangDuLieu);
                }

                LoadDanhSachKH();
                MessageBox.Show("Đã thêm khách hàng.", "Thông báo");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi"); }
        }

        private void LoadDanhSachKH()
        {
            try
            {
                const string sql = @"SELECT MaKhachHang, HoTen, CCCD, NgaySinh, GioiTinh,
                    CASE WHEN GioiTinh = 1 THEN N'Nam' ELSE N'Nữ' END AS GioiTinhHienThi,
                    SDT, DiaChi, Email,
                    CASE TrangThai WHEN 'HoatDong' THEN N'Hoạt động' ELSE N'Khóa' END AS TrangThaiHienThi
                    FROM dbo.KhachHang ORDER BY HoTen, MaKhachHang";
                DataTable danhSach = DatabaseHelper.GetDataTable(sql);
                dgvDanhSachKH.AutoGenerateColumns = false;
                colMaKH.DataPropertyName = "MaKhachHang";
                colTenKH.DataPropertyName = "HoTen";
                colCCCD.DataPropertyName = "CCCD";
                colSoDienThoai.DataPropertyName = "SDT";
                colEmail.DataPropertyName = "Email";
                colGioiTinh.DataPropertyName = "GioiTinhHienThi";
                colNgaySinh.DataPropertyName = "NgaySinh";
                colDiaChi.DataPropertyName = "DiaChi";
                colTrangThai.DataPropertyName = "TrangThaiHienThi";
                colTrangThai.Visible = true;
                dgvDanhSachKH.DataSource = danhSach;
                dgvDanhSachKH.ReadOnly = true;
                dgvDanhSachKH.AllowUserToAddRows = false;
                dgvDanhSachKH.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvDanhSachKH.MultiSelect = false;
                dgvDanhSachKH.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải danh sách: " + ex.Message, "Lỗi"); }
        }

        private void frmQuanLyKH_Load(object sender, EventArgs e)
        {
            LoadDanhSachKH();
        }
        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSuaKH_Click(object sender, EventArgs e)
        {
            try
            {
                KhachHang kh = LayKhachHangDangChon();
                using (frmThemKhachHang form = new frmThemKhachHang(kh))
                {
                    if (form.ShowDialog(this) != DialogResult.OK) return;
                    SuaKhachHang(form.KhachHangDuLieu);
                }

                LoadDanhSachKH();
                MessageBox.Show("Đã cập nhật thông tin khách hàng.", "Thông báo");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi"); }
        }

        private void btnKhoaKH_Click(object sender, EventArgs e)
        {
            DoiTrangThaiDangChon("Khoa", "Đã khóa khách hàng.");
        }

        private void btnMoKhoaKH_Click(object sender, EventArgs e)
        {
            DoiTrangThaiDangChon("HoatDong", "Đã mở khóa khách hàng.");
        }

        private void DoiTrangThaiDangChon(string trangThai, string thongBao)
        {
            try
            {
                DoiTrangThaiKhachHang(LayKhachHangDangChon().MaKhachHang, trangThai);
                LoadDanhSachKH();
                MessageBox.Show(thongBao, "Thông báo");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi"); }
        }

        private KhachHang LayKhachHangDangChon()
        {
            if (dgvDanhSachKH.CurrentRow == null || dgvDanhSachKH.CurrentRow.DataBoundItem == null)
                throw new Exception("Hãy chọn khách hàng trong danh sách trước.");

            DataRowView dong = dgvDanhSachKH.CurrentRow.DataBoundItem as DataRowView;
            if (dong == null) throw new Exception("Không đọc được khách hàng đang chọn.");
            return KhachHang.FromRow(dong.Row);
        }

        private string SinhMaKhachHangMoi()
        {
            const string sql = @"
                SELECT ISNULL(MAX(CAST(SUBSTRING(MaKhachHang, 3, 4) AS INT)), 0) + 1
                FROM KhachHang
                WHERE MaKhachHang LIKE 'KH[0-9][0-9][0-9][0-9]'";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                int so = Convert.ToInt32(cmd.ExecuteScalar());
                if (so > 9999) throw new Exception("Đã vượt số lượng mã khách hàng cho phép.");
                return "KH" + so.ToString("D4");
            }
        }

        private void ThemKhachHang(KhachHang kh)
        {
            const string sql = @"
                INSERT INTO KhachHang
                    (MaKhachHang, HoTen, CCCD, NgaySinh, GioiTinh, SDT, DiaChi, Email, TrangThai)
                VALUES
                    (@Ma, @Ten, @CCCD, @NgaySinh, @GioiTinh, @SDT, @DiaChi, @Email, 'HoatDong')";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                GanThamSoKhachHang(cmd, kh);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void SuaKhachHang(KhachHang kh)
        {
            const string sql = @"
                UPDATE KhachHang SET HoTen=@Ten, CCCD=@CCCD, NgaySinh=@NgaySinh,
                    GioiTinh=@GioiTinh, SDT=@SDT, DiaChi=@DiaChi, Email=@Email
                WHERE MaKhachHang=@Ma";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                GanThamSoKhachHang(cmd, kh);
                conn.Open();
                if (cmd.ExecuteNonQuery() == 0)
                    throw new Exception("Không tìm thấy khách hàng cần sửa.");
            }
        }

        private static void GanThamSoKhachHang(SqlCommand cmd, KhachHang kh)
        {
            cmd.Parameters.Add("@Ma", SqlDbType.Char, 6).Value = kh.MaKhachHang;
            cmd.Parameters.Add("@Ten", SqlDbType.NVarChar, 50).Value = kh.HoTen;
            cmd.Parameters.Add("@CCCD", SqlDbType.VarChar, 12).Value = kh.CCCD;
            cmd.Parameters.Add("@NgaySinh", SqlDbType.Date).Value = (object)kh.NgaySinh ?? DBNull.Value;
            cmd.Parameters.Add("@GioiTinh", SqlDbType.Bit).Value = kh.GioiTinh;
            cmd.Parameters.Add("@SDT", SqlDbType.VarChar, 15).Value =
                string.IsNullOrWhiteSpace(kh.SDT) ? (object)DBNull.Value : kh.SDT.Trim();
            cmd.Parameters.Add("@DiaChi", SqlDbType.NVarChar, 200).Value =
                string.IsNullOrWhiteSpace(kh.DiaChi) ? (object)DBNull.Value : kh.DiaChi.Trim();
            cmd.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value =
                string.IsNullOrWhiteSpace(kh.Email) ? (object)DBNull.Value : kh.Email.Trim();
        }

        private void DoiTrangThaiKhachHang(string maKhachHang, string trangThai)
        {
            const string sql = "UPDATE KhachHang SET TrangThai=@TrangThai WHERE MaKhachHang=@Ma";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Ma", SqlDbType.Char, 6).Value = maKhachHang;
                cmd.Parameters.Add("@TrangThai", SqlDbType.VarChar, 10).Value = trangThai;
                conn.Open();
                if (cmd.ExecuteNonQuery() == 0) throw new Exception("Không tìm thấy khách hàng.");
            }
        }
    }
}
