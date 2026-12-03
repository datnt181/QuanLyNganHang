using System;
using System.ComponentModel;
using System.Windows.Forms;
using QuanLyNganHang.DAL;
using QuanLyNganHang.Entities;

namespace QuanLyNganHang.Forms
{
    public partial class frmMain : Form
    {
        private TaiKhoan taiKhoan;

        /// <summary>True khi người dùng chọn Đăng xuất (để Program quay lại màn đăng nhập).</summary>
        public bool DangXuat { get; private set; }

        /// <summary>Hàm dựng không tham số cho trình Designer.</summary>
        public frmMain() { InitializeComponent(); }

        public frmMain(TaiKhoan taiKhoan) : this()
        {
            this.taiKhoan = taiKhoan;
            mnuQuanTri.Visible = taiKhoan.LaAdmin;

            string hoTen = string.IsNullOrWhiteSpace(taiKhoan.HoTen)
                ? taiKhoan.Username : taiKhoan.HoTen;

            lblUser.Text = taiKhoan.Username + " (" + taiKhoan.VaiTro + ")";
            lblDb.Text = "CSDL: " + DatabaseHelper.TenCSDL;

            // Admin chào theo vai trò; nhân viên/khách chào theo họ tên.
            lblWelcome.Text = taiKhoan.LaAdmin
                ? "Xin chào: Admin"
                : "Xin chào, " + hoTen;

            lblHint.Text = "Vai trò: " + taiKhoan.VaiTro
                + "     •     Tài khoản: " + taiKhoan.Username
                + "     •     Mã TK: " + taiKhoan.MaTaiKhoan;

            // Chỉ Admin/Nhân viên mới được đăng ký khách hàng mới.
            mnuDangKyKH.Visible = !taiKhoan.LaKhachHang;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            clock.Start();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!DangXuat)
            {
                if (MessageBox.Show("Bạn muốn thoát chương trình?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    e.Cancel = true;
                }
            }
            base.OnFormClosing(e);
        }

        private void mnuCascade_Click(object sender, EventArgs e) { LayoutMdi(MdiLayout.Cascade); }
        private void mnuTileH_Click(object sender, EventArgs e) { LayoutMdi(MdiLayout.TileHorizontal); }
        private void mnuTileV_Click(object sender, EventArgs e) { LayoutMdi(MdiLayout.TileVertical); }

        private void clock_Tick(object sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void mnuThoat_Click(object sender, EventArgs e) { Close(); }

        private void mnuDangKyKH_Click(object sender, EventArgs e)
        {
            using (var dk = new frmDangKy())
            {
                dk.ShowDialog(this);
            }
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Đăng xuất khỏi tài khoản hiện tại?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            DangXuat = true;
            Close();
        }

        private void mnuDoiMatKhau_Click(object sender, EventArgs e)
        {
            using (var frm = new frmDoiMatKhau(taiKhoan))
                frm.ShowDialog(this);
        }

        private void mnuQuanLyNguoiDung_Click(object sender, EventArgs e)
        {
            using (var frm = new frmQuanLyTaiKhoan(taiKhoan))
                frm.ShowDialog(this);
        }

        private void mnuBaoCao_Click(object sender, EventArgs e)
        {
            using (var frm = new frmBaoCao(taiKhoan))
                frm.ShowDialog(this);
        }

        private void mnuSaoKe_Click(object sender, EventArgs e)
        {
            using (var frm = new frmSaoKe(taiKhoan))
                frm.ShowDialog(this);
        }

        private void mnuGioiThieu_Click(object sender, EventArgs e)
        {
            string hoTen = string.IsNullOrWhiteSpace(taiKhoan.HoTen)
                ? taiKhoan.Username : taiKhoan.HoTen;

            MessageBox.Show(
                "QUẢN LÝ NGÂN HÀNG\nWindows Forms • MDI • SQL Server (ADO.NET)\n\n"
                + "Nghiệp vụ: nạp tiền, rút tiền, chuyển khoản, lịch sử giao dịch,\n"
                + "quản lý khách hàng/tài khoản, báo cáo và sao kê.\n\n"
                + "Người dùng: " + hoTen + " (" + taiKhoan.VaiTro + ")",
                "Giới thiệu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnuHeThong_Click(object sender, EventArgs e)
        {

        }
        private void mnuQuanLyKH_Click(object sender, EventArgs e)
        {
            using (var frm = new QuanLyNganHang.QLKH_TKNH.Forms.frmQuanLyKH())
            {
                frm.StartPosition = FormStartPosition.Manual;
                frm.Bounds = this.Bounds;
                frm.ShowDialog(this);
            }
        }

        private void frmMain_Load(object sender, EventArgs e)
        {

        }
        private void mnuQuanLyTKNH_Click(object sender, EventArgs e)
        {
            using (var frm = new QuanLyNganHang.QLKH_TKNH.Forms.frmQuanLyTKNH())
            {
                frm.StartPosition = FormStartPosition.Manual;
                frm.Bounds = this.Bounds;
                frm.ShowDialog(this);
            }
        }

        private void nạpTiềnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var f = new frmNapTien(taiKhoan))
                f.ShowDialog(this);
        }

        private void rútTiềnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var f = new frmRutTien(taiKhoan))
                f.ShowDialog(this);
        }

        private void chuyểnKhoảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var f = new frmChuyenKhoan(taiKhoan))
                f.ShowDialog(this);
        }

        private void lịchSửGiaoDịchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var f = new frmLichSuGiaoDich(taiKhoan))
                f.ShowDialog(this);
        }
    }
}
