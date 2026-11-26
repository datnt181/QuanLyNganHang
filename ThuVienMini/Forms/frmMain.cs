using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using ThuVienMini.DAL;
using ThuVienMini.Entities;
using ThuVienMini.Helpers;

namespace ThuVienMini.Forms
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
            lblUser.Text = taiKhoan.Username + " (" + taiKhoan.VaiTro + ")";
            lblDb.Text = "CSDL: " + DatabaseHelper.TenCSDL;

            MdiChildActivate += frmMain_MdiChildActivate;
            SuKien.DuLieuThayDoi += OnDataChanged;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            clock.Start();
            CapNhatForm();
            CapNhatSoSach();
            mnuDauSach_Click(this, EventArgs.Empty);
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

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            SuKien.DuLieuThayDoi -= OnDataChanged;
            base.OnFormClosed(e);
        }

        private void mnuDauSach_Click(object sender, EventArgs e)
        {
            // Nhân viên chỉ xem danh mục (Thêm/Sửa/Xóa bị vô hiệu hóa).
            OpenChild(() => new frmSach(taiKhoan.LaAdmin));
        }

        private void mnuMuonTra_Click(object sender, EventArgs e)
        {
            OpenChild(() => new frmMuonTra());
        }

        private void mnuQuaHan_Click(object sender, EventArgs e)
        {
            OpenChild(() => new frmBaoCao());
        }

        private void mnuCascade_Click(object sender, EventArgs e) { LayoutMdi(MdiLayout.Cascade); }
        private void mnuTileH_Click(object sender, EventArgs e) { LayoutMdi(MdiLayout.TileHorizontal); }
        private void mnuTileV_Click(object sender, EventArgs e) { LayoutMdi(MdiLayout.TileVertical); }

        private void OpenChild<T>(Func<T> create) where T : Form
        {
            var existing = MdiChildren.OfType<T>().FirstOrDefault();
            if (existing != null)
            {
                if (existing.WindowState == FormWindowState.Minimized)
                    existing.WindowState = FormWindowState.Normal;
                existing.Activate();
                return;
            }

            var child = create();
            child.MdiParent = this;
            child.WindowState = FormWindowState.Maximized;
            child.Show();
        }

        private void frmMain_MdiChildActivate(object sender, EventArgs e) { CapNhatForm(); }

        private void OnDataChanged(object sender, EventArgs e) { CapNhatSoSach(); }

        private void CapNhatForm()
        {
            lblForm.Text = "Form: " + (ActiveMdiChild == null ? "—" : ActiveMdiChild.Text);
        }

        private void CapNhatSoSach()
        {
            try
            {
                object kq = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Sach");
                lblCount.Text = "Số đầu sách: " + Convert.ToInt32(kq);
            }
            catch (SqlException)
            {
                lblCount.Text = "Số đầu sách: ?";
            }
        }

        private void clock_Tick(object sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void mnuThoat_Click(object sender, EventArgs e) { Close(); }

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

        private void mnuGioiThieu_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "QUẢN LÝ THƯ VIỆN MINI\nWindows Forms • MDI • SQL Server (ADO.NET)\n\n"
                + "Quản lý đầu sách, mượn–trả và báo cáo quá hạn.\n"
                + "Hạn mượn: 14 ngày. Tối đa 3 cuốn/thẻ.\n"
                + "Phạt: 5.000 đ/ngày, tối đa 200.000 đ.\n\n"
                + "Người dùng: " + taiKhoan.HoTen + " (" + taiKhoan.VaiTro + ")",
                "Giới thiệu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void aaaaaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
