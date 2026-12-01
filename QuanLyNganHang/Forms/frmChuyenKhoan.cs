using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyNganHang.DAL;
using QuanLyNganHang.Entities;
using QuanLyNganHang.Forms;

namespace QuanLyNganHang.Forms
{
    public partial class frmChuyenKhoan : Form
    {
        private readonly GiaoDichDAL dal = new GiaoDichDAL();
        private TaiKhoan taiKhoan;
        private TaiKhoanNganHang tkNguon;
        private TaiKhoanNganHang tkDich;
        private string tenNguon;
        private string tenDich;

        /// <summary>Hàm dựng không tham số cho trình Designer.</summary>
        public frmChuyenKhoan() { InitializeComponent(); }

        public frmChuyenKhoan(TaiKhoan taiKhoan) : this()
        {
            this.taiKhoan = taiKhoan;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            NapDanhSachNguon();
        }

        private void NapDanhSachNguon()
        {
            try
            {
                bool laKhach = taiKhoan != null && taiKhoan.LaKhachHang;
                DataTable dt = dal.LayDanhSachSoTaiKhoan(
                    laKhach ? taiKhoan.MaKhachHang : null, true);

                cboNguon.DropDownStyle = laKhach
                    ? ComboBoxStyle.DropDownList : ComboBoxStyle.DropDown;
                if (!laKhach)
                {
                    cboNguon.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    cboNguon.AutoCompleteSource = AutoCompleteSource.ListItems;
                }

                cboNguon.DisplayMember = "SoTaiKhoan";
                cboNguon.ValueMember = "SoTaiKhoan";
                cboNguon.DataSource = dt;
                if (!laKhach) cboNguon.SelectedIndex = -1;
            }
            catch (Exception ex) { Ui.Error(ex); }
        }

        // ---------- Tra cứu tài khoản nguồn ----------
        private void cboNguon_TextChanged(object sender, EventArgs e)
        {
            TraCuuNguon();
        }

        private void TraCuuNguon()
        {
            tkNguon = null;
            tenNguon = null;
            txtChuNguon.Text = "";
            txtChuNguon.ForeColor = SystemColors.WindowText;
            txtSoDuNguon.Text = "";

            string so = cboNguon.Text.Trim();
            if (so.Length < 6) return;

            try
            {
                tkNguon = dal.TraCuuTaiKhoan(so, out tenNguon);
                if (tkNguon == null)
                {
                    txtChuNguon.Text = "Không tìm thấy tài khoản";
                    txtChuNguon.ForeColor = Color.Firebrick;
                    return;
                }

                txtChuNguon.Text = tenNguon.ToUpper(Ui.Vietnamese);
                txtChuNguon.ForeColor = Color.ForestGreen;
                txtSoDuNguon.Text = Ui.Money(tkNguon.SoDu);

                if (tkNguon.TrangThai != "HoatDong")
                {
                    txtChuNguon.Text += " (" + tkNguon.TrangThai + ")";
                    txtChuNguon.ForeColor = Color.Firebrick;
                }
            }
            catch (Exception ex) { Ui.Error(ex); }
        }

        // ---------- Tự động tra cứu tên người nhận ----------
        private void txtDich_TextChanged(object sender, EventArgs e)
        {
            TraCuuDich();
        }

        private void TraCuuDich()
        {
            tkDich = null;
            tenDich = null;
            txtNguoiNhan.Text = "";
            txtNguoiNhan.ForeColor = SystemColors.WindowText;

            string so = txtDich.Text.Trim();
            if (so.Length < 6) return;

            try
            {
                tkDich = dal.TraCuuTaiKhoan(so, out tenDich);
                if (tkDich == null)
                {
                    txtNguoiNhan.Text = "Không tìm thấy tài khoản";
                    txtNguoiNhan.ForeColor = Color.Firebrick;
                    return;
                }

                txtNguoiNhan.Text = tenDich.ToUpper(Ui.Vietnamese);
                txtNguoiNhan.ForeColor = Color.ForestGreen;

                if (tkDich.TrangThai != "HoatDong")
                {
                    txtNguoiNhan.Text += " (" + tkDich.TrangThai + ")";
                    txtNguoiNhan.ForeColor = Color.Firebrick;
                }
            }
            catch (Exception ex) { Ui.Error(ex); }
        }

        private void btnChuyen_Click(object sender, EventArgs e)
        {
            if (tkNguon == null)
            {
                Ui.Warn("Vui lòng nhập/chọn tài khoản nguồn hợp lệ.");
                cboNguon.Focus();
                return;
            }
            if (tkNguon.TrangThai != "HoatDong")
            {
                Ui.Warn("Tài khoản nguồn không ở trạng thái hoạt động.");
                return;
            }
            if (tkDich == null)
            {
                Ui.Warn("Không tìm thấy tài khoản người nhận. Vui lòng kiểm tra lại số tài khoản đích.");
                txtDich.Focus();
                return;
            }
            if (tkDich.TrangThai != "HoatDong")
            {
                Ui.Warn("Tài khoản người nhận không ở trạng thái hoạt động.");
                txtDich.Focus();
                return;
            }
            if (tkNguon.SoTaiKhoan == tkDich.SoTaiKhoan)
            {
                Ui.Warn("Tài khoản nguồn và tài khoản đích không được trùng nhau.");
                txtDich.Focus();
                return;
            }

            decimal soTien = nudSoTien.Value;
            if (soTien <= 0)
            {
                Ui.Warn("Số tiền chuyển phải lớn hơn 0.");
                nudSoTien.Focus();
                return;
            }
            if (soTien > tkNguon.SoDu)
            {
                Ui.Warn("Số dư tài khoản nguồn không đủ.\nSố dư hiện tại: "
                    + Ui.Money(tkNguon.SoDu));
                nudSoTien.Focus();
                return;
            }

            if (!Ui.Confirm("XÁC NHẬN CHUYỂN KHOẢN"
                + "\n\nTừ: " + tkNguon.SoTaiKhoan + " - " + tenNguon.ToUpper(Ui.Vietnamese)
                + "\nĐến: " + tkDich.SoTaiKhoan + " - " + tenDich.ToUpper(Ui.Vietnamese)
                + "\nSố tiền: " + Ui.Money(soTien)
                + "\n\nBạn có chắc chắn muốn chuyển?"))
                return;

            try
            {
                decimal soDuSau = dal.ChuyenKhoan(tkNguon.SoTaiKhoan, tkDich.SoTaiKhoan,
                    soTien, txtGhiChu.Text);

                Ui.Info("Chuyển khoản thành công!\nSố dư tài khoản nguồn: " + Ui.Money(soDuSau));

                nudSoTien.Value = 0;
                txtGhiChu.Clear();
                txtDich.Clear();
                TraCuuNguon();
            }
            catch (Exception ex)
            {
                Ui.Error(ex);
                TraCuuNguon();
                TraCuuDich();
            }
        }

        private void btnDong_Click(object sender, EventArgs e) { Close(); }
    }
}