using System;
using System.Data;
using System.Windows.Forms;
using QuanLyNganHang.DAL;
using QuanLyNganHang.Entities;

namespace QuanLyNganHang.QLKH_TKNH.Forms
{
    public partial class frmMoTaiKhoan : Form
    {
        private readonly TKNH dal;

        public frmMoTaiKhoan()
        {
            InitializeComponent();

            dal = new TKNH();

            cboKhachHangg.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiTaiKhoan.DropDownStyle = ComboBoxStyle.DropDownList;

            cboLoaiTaiKhoan.Items.Clear();
            cboLoaiTaiKhoan.Items.Add(LoaiTaiKhoan.ThanhToan);
            cboLoaiTaiKhoan.Items.Add(LoaiTaiKhoan.TietKiem);
            cboLoaiTaiKhoan.SelectedIndex = 0;

            TaiDanhSachKhachHang();

            
        }

        private void TaiDanhSachKhachHang()
        {
            try
            {
                DataTable danhSach = dal.LayKhachHang();

                if (danhSach == null || danhSach.Rows.Count == 0)
                {
                    MessageBox.Show("Chưa có khách hàng trong cơ sở dữ liệu.");
                    btnLuu.Enabled = false;
                    return;
                }

                cboKhachHangg.DataSource = danhSach;
                cboKhachHangg.DisplayMember = "TenHienThi";
                cboKhachHangg.ValueMember = "MaKhachHang";
                cboKhachHangg.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách khách hàng: " + ex.Message);
                btnLuu.Enabled = false;
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSoTaiKhoan.Text))
            {
                MessageBox.Show("Vui lòng nhập số tài khoản.");
                txtSoTaiKhoan.Focus();
                return;
            }

            if (cboKhachHangg.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng.");
                return;
            }

            if (cboLoaiTaiKhoan.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn loại tài khoản.");
                return;
            }

            decimal soDu;
            if (!decimal.TryParse(txtDu.Text.Trim(), out soDu) || soDu < 0)
            {
                MessageBox.Show("Số dư phải là số hợp lệ và không âm.");
                txtDu.Focus();
                return;
            }

            try
            {
                string soTaiKhoan = txtSoTaiKhoan.Text.Trim();
                string maKhachHang = cboKhachHangg.SelectedValue.ToString();
                LoaiTaiKhoan loaiTK =
                    (LoaiTaiKhoan)cboLoaiTaiKhoan.SelectedItem;

                dal.Them(soTaiKhoan, maKhachHang, loaiTK, soDu);

                MessageBox.Show("Mở tài khoản thành công.");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi mở tài khoản: " + ex.Message);
            }
        }

        private void btnHuyy_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }


    }
}