using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyNganHang.DAL;
using QuanLyNganHang.Entities;
using QuanLyNganHang.Helpers;

namespace QuanLyNganHang.Forms
{
    public partial class frmDangKy : Form
    {
        private readonly TaiKhoanDAL dal = new TaiKhoanDAL();

        /// <summary>Username vua dang ky thanh cong (de frmDangNhap dien san).</summary>
        public string UsernameMoi { get; private set; }

        public frmDangKy()
        {
            InitializeComponent();
            errors.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errors.ContainerControl = this;
        }

        private void chkHien_CheckedChanged(object sender, EventArgs e)
        {
            char ch = chkHien.Checked ? '\0' : '●';
            txtPassword.PasswordChar = ch;
            txtNhapLai.PasswordChar = ch;
        }

        private void txtHoTen_Leave(object sender, EventArgs e)
        {
            txtHoTen.Text = Validator.ChuanHoaTen(txtHoTen.Text);
        }

        private void txtUsername_Leave(object sender, EventArgs e)
        {
            string u = txtUsername.Text.Trim();
            if (!Validator.UsernameHopLe(u))
                return;
            try
            {
                errors.SetError(txtUsername, dal.TrungUsername(u) ? "Tên đăng nhập đã tồn tại." : "");
            }
            catch (SqlException) { /* se kiem tra lai khi bam Dang ky */ }
        }

        private void txtEmail_Leave(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            if (!Validator.EmailHopLe(email))
                return;
            try
            {
                errors.SetError(txtEmail, dal.TrungEmail(email) ? "Email đã tồn tại." : "");
            }
            catch (SqlException) { }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            errors.Clear();
            txtHoTen.Text = Validator.ChuanHoaTen(txtHoTen.Text);

            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            bool ok = true;

            if (!Validator.UsernameHopLe(username))
            {
                errors.SetError(txtUsername,
                    "4–30 ký tự, chỉ gồm chữ, số, dấu . hoặc _, không khoảng trắng.");
                ok = false;
            }
            if (!Validator.MatKhauHopLe(txtPassword.Text))
            {
                errors.SetError(txtPassword, "Mật khẩu 6–64 ký tự, không chứa ';' hay xuống dòng.");
                ok = false;
            }
            else if (txtPassword.Text != txtNhapLai.Text)
            {
                errors.SetError(txtNhapLai, "Nhập lại mật khẩu không khớp.");
                ok = false;
            }
            if (string.IsNullOrWhiteSpace(txtHoTen.Text) || txtHoTen.Text.Length > 50)
            {
                errors.SetError(txtHoTen, "Họ tên không rỗng, tối đa 50 ký tự.");
                ok = false;
            }
            if (!rdoNam.Checked && !rdoNu.Checked)
            {
                errors.SetError(grpGioiTinh, "Chọn giới tính.");
                ok = false;
            }
            if (!Validator.EmailHopLe(email))
            {
                errors.SetError(txtEmail, "Email sai định dạng.");
                ok = false;
            }
            if (!ok)
                return;

            try
            {
                if (dal.TrungUsername(username))
                {
                    errors.SetError(txtUsername, "Tên đăng nhập đã tồn tại.");
                    return;
                }
                if (dal.TrungEmail(email))
                {
                    errors.SetError(txtEmail, "Email đã tồn tại.");
                    return;
                }

                var tk = new TaiKhoan
                {
                    Username = username,
                    HoTen = txtHoTen.Text,
                    GioiTinh = rdoNam.Checked,
                    Email = email
                };

                string ma = dal.ThemTaiKhoan(tk, txtPassword.Text);
                UsernameMoi = username;

                MessageBox.Show("Đăng ký thành công – mã " + ma + ".",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    errors.SetError(txtUsername, "Tên đăng nhập hoặc email đã tồn tại.");
                    return;
                }
                MessageBox.Show(DatabaseHelper.MoTaLoi(ex), "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
