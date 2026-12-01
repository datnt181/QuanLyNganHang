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
    public partial class frmRutTien : Form
    {
        private readonly GiaoDichDAL dal = new GiaoDichDAL();
        private TaiKhoan taiKhoan;
        private TaiKhoanNganHang tkChon;
        private string tenChu;

        /// <summary>Hàm dựng không tham số cho trình Designer.</summary>
        public frmRutTien() { InitializeComponent(); }

        public frmRutTien(TaiKhoan taiKhoan) : this()
        {
            this.taiKhoan = taiKhoan;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            NapDanhSachTK();
        }

        private void NapDanhSachTK()
        {
            try
            {
                bool laKhach = taiKhoan != null && taiKhoan.LaKhachHang;
                DataTable dt = dal.LayDanhSachSoTaiKhoan(
                    laKhach ? taiKhoan.MaKhachHang : null, true);

                cboSoTK.DropDownStyle = laKhach
                    ? ComboBoxStyle.DropDownList : ComboBoxStyle.DropDown;
                if (!laKhach)
                {
                    cboSoTK.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    cboSoTK.AutoCompleteSource = AutoCompleteSource.ListItems;
                }

                cboSoTK.DisplayMember = "SoTaiKhoan";
                cboSoTK.ValueMember = "SoTaiKhoan";
                cboSoTK.DataSource = dt;
                if (!laKhach) cboSoTK.SelectedIndex = -1;
            }
            catch (Exception ex) { Ui.Error(ex); }
        }

        private void cboSoTK_TextChanged(object sender, EventArgs e)
        {
            TraCuuTaiKhoan();
        }

        private void TraCuuTaiKhoan()
        {
            tkChon = null;
            tenChu = null;
            txtChuTK.Text = "";
            txtChuTK.ForeColor = SystemColors.WindowText;
            txtSoDu.Text = "";

            string so = cboSoTK.Text.Trim();
            if (so.Length < 6) return;

            try
            {
                tkChon = dal.TraCuuTaiKhoan(so, out tenChu);
                if (tkChon == null)
                {
                    txtChuTK.Text = "Không tìm thấy tài khoản";
                    txtChuTK.ForeColor = Color.Firebrick;
                    return;
                }

                txtChuTK.Text = tenChu.ToUpper(Ui.Vietnamese);
                txtChuTK.ForeColor = Color.ForestGreen;
                txtSoDu.Text = Ui.Money(tkChon.SoDu);

                if (tkChon.TrangThai != "HoatDong")
                {
                    txtChuTK.Text += " (" + tkChon.TrangThai + ")";
                    txtChuTK.ForeColor = Color.Firebrick;
                }
            }
            catch (Exception ex) { Ui.Error(ex); }
        }

        private void btnRut_Click(object sender, EventArgs e)
        {
            if (tkChon == null)
            {
                Ui.Warn("Vui lòng nhập/chọn một số tài khoản hợp lệ.");
                cboSoTK.Focus();
                return;
            }
            if (tkChon.TrangThai != "HoatDong")
            {
                Ui.Warn("Tài khoản không ở trạng thái hoạt động nên không thể rút tiền.");
                return;
            }

            decimal soTien = nudSoTien.Value;
            if (soTien <= 0)
            {
                Ui.Warn("Số tiền rút phải lớn hơn 0.");
                nudSoTien.Focus();
                return;
            }
            if (soTien > tkChon.SoDu)
            {
                Ui.Warn("Số dư không đủ để rút.\nSố dư hiện tại: " + Ui.Money(tkChon.SoDu));
                nudSoTien.Focus();
                return;
            }

            if (!Ui.Confirm("Xác nhận rút " + Ui.Money(soTien)
                + "\ntừ tài khoản " + tkChon.SoTaiKhoan
                + "\nChủ tài khoản: " + tenChu.ToUpper(Ui.Vietnamese) + " ?"))
                return;

            try
            {
                decimal soDuSau = dal.RutTien(tkChon.SoTaiKhoan, soTien, txtGhiChu.Text);
                Ui.Info("Rút tiền thành công!\nSố dư còn lại: " + Ui.Money(soDuSau));

                nudSoTien.Value = 0;
                txtGhiChu.Clear();
                TraCuuTaiKhoan();
            }
            catch (Exception ex)
            {
                Ui.Error(ex);
                TraCuuTaiKhoan(); // số dư có thể đã thay đổi
            }
        }

        private void btnDong_Click(object sender, EventArgs e) { Close(); }
    }
}