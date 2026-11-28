using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyNganHang.DAL;
using QuanLyNganHang.Forms;

namespace QuanLyNganHang
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Thu ket noi CSDL truoc khi vao chuong trinh.
            try
            {
                DatabaseHelper.KiemTraKetNoi();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DatabaseHelper.MoTaLoi(ex), "Lỗi kết nối CSDL",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể kết nối CSDL QL_NganHang.\n\n" + ex.Message,
                    "Lỗi kết nối CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Vong lap: dang nhap -> man chinh; dang xuat thi quay lai dang nhap.
            while (true)
            {
                using (var login = new frmDangNhap())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        return;

                    var main = new frmMain(login.TaiKhoan);
                    Application.Run(main);

                    if (!main.DangXuat)
                        return;
                }
            }
        }
    }
}
