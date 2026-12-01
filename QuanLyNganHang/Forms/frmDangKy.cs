using System;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using QuanLyNganHang.DAL;
using QuanLyNganHang.Entities;
using QuanLyNganHang.Helpers;

namespace QuanLyNganHang.Forms
{
    public partial class frmDangKy : Form
    {
        private readonly TaiKhoanDAL tkDal = new TaiKhoanDAL();
        private readonly KhachHangDAL khDal = new KhachHangDAL();

        public frmDangKy()
        {
            InitializeComponent();
            errors.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errors.ContainerControl = this;

            cboLoaiTK.Items.Clear();
            cboLoaiTK.Items.Add("Thanh toán");
            cboLoaiTK.Items.Add("Tiết kiệm");
            cboLoaiTK.SelectedIndex = 0;

            dtpNgaySinh.MaxDate = DateTime.Today;
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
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
                errors.SetError(txtUsername, tkDal.TrungUsername(u) ? "Tên đăng nhập đã tồn tại." : "");
            }
            catch (SqlException) { }
        }

        private void txtCCCD_Leave(object sender, EventArgs e)
        {
            string c = txtCCCD.Text.Trim();
            if (!Validator.CccdHopLe(c))
                return;
            try
            {
                errors.SetError(txtCCCD, khDal.TrungCccd(c) ? "CCCD đã tồn tại." : "");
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

            string hoTen = txtHoTen.Text.Trim();
            string cccd = txtCCCD.Text.Trim();
            string sdt = txtSDT.Text.Trim();
            string email = txtEmail.Text.Trim();
            string username = txtUsername.Text.Trim();
            bool ok = true;

            // --- Thông tin khách hàng ---
            if (string.IsNullOrWhiteSpace(hoTen) || hoTen.Length > 50)
            {
                errors.SetError(txtHoTen, "Họ tên không rỗng, tối đa 50 ký tự.");
                ok = false;
            }
            if (!Validator.CccdHopLe(cccd))
            {
                errors.SetError(txtCCCD, "CCCD gồm 9–12 chữ số.");
                ok = false;
            }
            if (!rdoNam.Checked && !rdoNu.Checked)
            {
                errors.SetError(grpGioiTinh, "Chọn giới tính.");
                ok = false;
            }
            if (sdt.Length > 0 && !Validator.SdtHopLe(sdt))
            {
                errors.SetError(txtSDT, "Số điện thoại gồm 9–15 chữ số.");
                ok = false;
            }
            if (email.Length > 0 && !Validator.EmailHopLe(email))
            {
                errors.SetError(txtEmail, "Email sai định dạng.");
                ok = false;
            }

            // --- Tài khoản đăng nhập ---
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

            // --- Tài khoản ngân hàng ---
            decimal soDu;
            if (!TryDocSoDu(out soDu))
            {
                errors.SetError(txtSoDu, "Số dư ban đầu phải là số nguyên không âm.");
                ok = false;
            }

            if (!ok)
                return;

            try
            {
                if (khDal.TrungCccd(cccd))
                {
                    errors.SetError(txtCCCD, "CCCD đã tồn tại.");
                    return;
                }
                if (tkDal.TrungUsername(username))
                {
                    errors.SetError(txtUsername, "Tên đăng nhập đã tồn tại.");
                    return;
                }
                if (email.Length > 0 && tkDal.TrungEmail(email))
                {
                    errors.SetError(txtEmail, "Email đã tồn tại.");
                    return;
                }

                var kh = new KhachHang
                {
                    HoTen = hoTen,
                    CCCD = cccd,
                    NgaySinh = dtpNgaySinh.Value.Date,
                    GioiTinh = rdoNam.Checked,
                    SDT = sdt.Length == 0 ? null : sdt,
                    DiaChi = txtDiaChi.Text.Trim().Length == 0 ? null : txtDiaChi.Text.Trim(),
                    Email = email.Length == 0 ? null : email
                };

                LoaiTaiKhoan loai = cboLoaiTK.SelectedIndex == 1
                    ? LoaiTaiKhoan.TietKiem : LoaiTaiKhoan.ThanhToan;

                var kq = khDal.DangKyKhachHang(kh, username, txtPassword.Text, loai, soDu);

                MessageBox.Show(
                    "Đăng ký khách hàng thành công!\n\n"
                    + "Mã khách hàng: " + kq.MaKhachHang + "\n"
                    + "Tài khoản đăng nhập: " + username + " (mã " + kq.MaTaiKhoan + ")\n"
                    + "Số tài khoản ngân hàng: " + kq.SoTaiKhoanNganHang + "\n"
                    + "Số dư ban đầu: " + Ui.Money(soDu),
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show("Dữ liệu bị trùng (tên đăng nhập, email hoặc CCCD đã tồn tại).",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show(DatabaseHelper.MoTaLoi(ex), "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Doc so du ban dau: bo dau phan cach, chi chap nhan so nguyen khong am.</summary>
        private bool TryDocSoDu(out decimal soDu)
        {
            soDu = 0m;
            string raw = new string((txtSoDu.Text ?? "").Where(char.IsDigit).ToArray());
            if (txtSoDu.Text != null && txtSoDu.Text.Trim().Length == 0)
                return true; // để trống = 0
            return decimal.TryParse(raw, out soDu) && soDu >= 0;
        }
    }
}
