using System;
using System.Windows.Forms;
using QuanLyNganHang.Entities;

namespace QuanLyNganHang.QLKH_TKNH.Forms
{
    public partial class frmThemKhachHang : Form
    {
        public KhachHang KhachHangDuLieu { get; private set; }

        // Constructor không tham số để WinForms Designer sử dụng.
        public frmThemKhachHang()
        {
            InitializeComponent();
            ChuanBiForm();
        }

        // Dùng khi thêm khách hàng.
        public frmThemKhachHang(string maKhachHangMoi)
            : this()
        {
            Text = "Thêm khách hàng";
            txtMaKH.Text = maKhachHangMoi;
            txtMaKH.ReadOnly = true;
        }

        // Dùng khi sửa khách hàng.
        public frmThemKhachHang(KhachHang kh)
            : this()
        {
            if (kh == null)
                throw new ArgumentNullException("kh");

            Text = "Sửa thông tin khách hàng";
            btnLuu.Text = "Cập nhật";

            txtMaKH.Text = kh.MaKhachHang;
            txtMaKH.ReadOnly = true;
            txtTenKH.Text = kh.HoTen;
            txtCCCD.Text = kh.CCCD;
            txtSoDienThoai.Text = kh.SDT;
            txtEmail.Text = kh.Email;
            txtDiaChi.Text = kh.DiaChi;
            cboGioiTinh.SelectedIndex = kh.GioiTinh ? 0 : 1;

            dateTimePicker1.Checked = kh.NgaySinh.HasValue;
            if (kh.NgaySinh.HasValue)
                dateTimePicker1.Value = kh.NgaySinh.Value;
        }

        private void ChuanBiForm()
        {
            dateTimePicker1.ShowCheckBox = true;
            dateTimePicker1.Checked = false;

            if (cboGioiTinh.Items.Count > 0)
                cboGioiTinh.SelectedIndex = 0;

            btnLuu.Click += btnLuu_Click;
            btnHuy.Click += btnHuy_Click;

            AcceptButton = btnLuu;
            CancelButton = btnHuy;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenKH.Text) ||
                string.IsNullOrWhiteSpace(txtCCCD.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập họ tên và CCCD.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            KhachHangDuLieu = new KhachHang
            {
                MaKhachHang = txtMaKH.Text.Trim(),
                HoTen = txtTenKH.Text.Trim(),
                CCCD = txtCCCD.Text.Trim(),
                SDT = txtSoDienThoai.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim(),
                GioiTinh = cboGioiTinh.SelectedIndex == 0,
                NgaySinh = dateTimePicker1.Checked
                    ? (DateTime?)dateTimePicker1.Value.Date
                    : null
            };

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        // Designer của bạn đang nối sự kiện Load tới hàm này.
        private void frmThemKhachHang_Load(object sender, EventArgs e)
        {
        }
    }
}