using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyNganHang.DAL;
using QuanLyNganHang.Entities;

namespace QuanLyNganHang.Forms
{
    public partial class frmDangNhap : Form
    {
        private readonly TaiKhoanDAL dal = new TaiKhoanDAL();
        private int failures;
        private DateTime unlockAt;

        /// <summary>Tai khoan dang nhap thanh cong (dung cho frmMain).</summary>
        public TaiKhoan TaiKhoan { get; private set; }

        public frmDangNhap()
        {
            InitializeComponent();
            errors.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errors.ContainerControl = this;
        }

        private void frmDangNhap_Shown(object sender, EventArgs e)
        {
            txtUser.Focus();
            txtUser.SelectAll();
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkHienMatKhau.Checked ? '\0' : '●';
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!btnLogin.Enabled)
                return;

            errors.Clear();
            bool ok = true;
            if (string.IsNullOrWhiteSpace(txtUser.Text))
            {
                errors.SetError(txtUser, "Nhập tên đăng nhập.");
                ok = false;
            }
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                errors.SetError(txtPassword, "Nhập mật khẩu.");
                ok = false;
            }
            if (!ok)
                return;

            try
            {
                TaiKhoan = dal.DangNhap(txtUser.Text.Trim(), txtPassword.Text);

                if (TaiKhoan != null)
                {
                    lblMessage.Text = "";
                    DialogResult = DialogResult.OK;
                    Close();
                    return;
                }

                failures++;
                txtPassword.Clear();
                txtPassword.Focus();
                lblMessage.Text =
                    "Sai tên đăng nhập hoặc mật khẩu (" + failures + "/3).";

                if (failures >= 3)
                {
                    btnLogin.Enabled = false;
                    unlockAt = DateTime.Now.AddSeconds(30);
                    lblMessage.Text = "Sai 3 lần liên tiếp. Thử lại sau 30 giây.";
                    timer.Start();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DatabaseHelper.MoTaLoi(ex), "Lỗi kết nối",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            int remaining = Math.Max(0,
                (int)Math.Ceiling((unlockAt - DateTime.Now).TotalSeconds));

            lblMessage.Text = remaining == 0
                ? "Bạn có thể đăng nhập lại."
                : "Sai 3 lần liên tiếp. Thử lại sau " + remaining + " giây.";

            if (remaining == 0)
            {
                timer.Stop();
                failures = 0;
                btnLogin.Enabled = true;
            }
        }

        private void lnkDangKy_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (var dk = new frmDangKy())
            {
                if (dk.ShowDialog(this) == DialogResult.OK)
                {
                    txtUser.Text = dk.UsernameMoi;
                    txtPassword.Clear();
                    txtPassword.Focus();
                    lblMessage.Text = "Đăng ký thành công. Mời đăng nhập.";
                }
            }
        }

        private void frmDangNhap_Load(object sender, EventArgs e)
        {

        }

        private void lblMessage_Click(object sender, EventArgs e)
        {

        }
    }
}
