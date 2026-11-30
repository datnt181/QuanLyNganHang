using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyNganHang.DAL;
using QuanLyNganHang.Entities;

namespace QuanLyNganHang.QLKH_TKNH.Forms
{
    public partial class frmQuanLyTKNH : Form
    {
        private readonly TKNH dal = new TKNH();

        public frmQuanLyTKNH()
        {
            InitializeComponent();
            CauHinhCot();
            LoadDanhSachTaiKhoan();
        }

        private void CauHinhCot()
        {
            dgvDanhSachTaiKhoan.AutoGenerateColumns = false;

            colMaKhachHang.DataPropertyName = "MaKhachHang";
            colTenKhachHang.DataPropertyName = "TenKhachHang";
            colSoTaiKhoan.DataPropertyName = "SoTaiKhoan";
            colLoaiTaiKhoan.DataPropertyName = "LoaiTKHienThi";
            colSoDu.DataPropertyName = "SoDu";
            colTrangThai.DataPropertyName = "TrangThaiHienThi";
            colNgayMo.DataPropertyName = "NgayMo";

            dgvDanhSachTaiKhoan.ReadOnly = true;
            dgvDanhSachTaiKhoan.AllowUserToAddRows = false;
            dgvDanhSachTaiKhoan.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvDanhSachTaiKhoan.MultiSelect = false;
            dgvDanhSachTaiKhoan.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadDanhSachTaiKhoan()
        {
            try
            {
                dgvDanhSachTaiKhoan.DataSource =
                    dal.LayDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải danh sách tài khoản: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private DataRowView LayTaiKhoanDangChon()
        {
            if (dgvDanhSachTaiKhoan.CurrentRow == null ||
                dgvDanhSachTaiKhoan.CurrentRow.DataBoundItem == null)
            {
                throw new Exception("Hãy chọn tài khoản trong danh sách.");
            }

            DataRowView dong =
                dgvDanhSachTaiKhoan.CurrentRow.DataBoundItem as DataRowView;

            if (dong == null)
                throw new Exception("Không đọc được tài khoản đang chọn.");

            return dong;
        }

        private void btnThemTKNH_Click(object sender, EventArgs e)
        {
            using (frmMoTaiKhoan form = new frmMoTaiKhoan())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadDanhSachTaiKhoan();
                }
            }
        }

        private void btnSuaTKNH_Click(object sender, EventArgs e)
        {
            try
            {
                DataRowView dong = LayTaiKhoanDangChon();

                string soTaiKhoan =
                    Convert.ToString(dong["SoTaiKhoan"]);
                string maKhachHang =
                    Convert.ToString(dong["MaKhachHang"]);
                string loaiTK =
                    Convert.ToString(dong["LoaiTK"]);
                decimal soDu =
                    Convert.ToDecimal(dong["SoDu"]);

                using (FrmNhapTaiKhoan form =
                    new FrmNhapTaiKhoan(
                        dal.LayKhachHang(),
                        maKhachHang,
                        loaiTK,
                        soDu))
                {
                    if (form.ShowDialog(this) != DialogResult.OK)
                        return;

                    dal.Sua(
                        soTaiKhoan,
                        form.LoaiTK,
                        form.SoDu);

                    LoadDanhSachTaiKhoan();
                    MessageBox.Show("Đã sửa tài khoản.", "Thành công");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi sửa tài khoản: " + ex.Message,
                    "Lỗi");
            }
        }

        private void btnKhoaTKNH_Click(object sender, EventArgs e)
        {
            DoiTrangThaiDangChon("Khoa");
        }

        private void btnMoKhoaTKNH_Click(object sender, EventArgs e)
        {
            DoiTrangThaiDangChon("HoatDong");
        }

        private void DoiTrangThaiDangChon(string trangThai)
        {
            try
            {
                DataRowView dong = LayTaiKhoanDangChon();
                string soTaiKhoan =
                    Convert.ToString(dong["SoTaiKhoan"]);

                string cauHoi = trangThai == "Khoa"
                    ? "Bạn có muốn khóa tài khoản này không?"
                    : "Bạn có muốn mở khóa tài khoản này không?";

                if (MessageBox.Show(
                    cauHoi,
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                dal.DoiTrangThai(soTaiKhoan, trangThai);
                LoadDanhSachTaiKhoan();

                MessageBox.Show(
                    trangThai == "Khoa"
                        ? "Đã khóa tài khoản."
                        : "Đã mở khóa tài khoản.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi đổi trạng thái: " + ex.Message,
                    "Lỗi");
            }
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            Close();
        }
    }

    // Hộp nhập thông tin dùng chung cho chức năng thêm và sửa.
    // Hộp nhập thông tin dùng chung cho chức năng thêm và sửa.
    internal sealed class FrmNhapTaiKhoan : Form
    {
        private readonly ComboBox cboKhachHang = new ComboBox();
        private readonly ComboBox cboLoaiTK = new ComboBox();
        private readonly TextBox txtSoDu = new TextBox();
        private readonly string maKhachHangBanDau;

        public string MaKhachHang
        {
            get
            {
                if (cboKhachHang.DataSource != null)
                    return Convert.ToString(cboKhachHang.SelectedValue);

                return Convert.ToString(cboKhachHang.SelectedItem);
            }
        }

        public LoaiTaiKhoan LoaiTK
        {
            get
            {
                return Convert.ToString(cboLoaiTK.SelectedValue) == "TietKiem"
                    ? LoaiTaiKhoan.TietKiem
                    : LoaiTaiKhoan.ThanhToan;
            }
        }

        public decimal SoDu { get; private set; }

        public FrmNhapTaiKhoan(
            DataTable danhSachKhachHang,
            string maKhachHang = null,
            string loaiTK = null,
            decimal soDu = 0)
        {
            maKhachHangBanDau = maKhachHang;

            Text = maKhachHang == null
                ? "Thêm tài khoản ngân hàng"
                : "Sửa tài khoản ngân hàng";

            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(430, 230);

            TableLayoutPanel bang = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12),
                ColumnCount = 2,
                RowCount = 4
            };

            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            for (int i = 0; i < 4; i++)
            {
                bang.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
            }

            Controls.Add(bang);

            // Khi thêm tài khoản thì cho chọn khách hàng.
            // Khi sửa, giữ nguyên mã khách hàng của tài khoản hiện tại.
            if (maKhachHang == null)
            {
                if (danhSachKhachHang == null ||
                    danhSachKhachHang.Rows.Count == 0)
                {
                    throw new Exception("Chưa có khách hàng để mở tài khoản.");
                }

                cboKhachHang.DataSource = danhSachKhachHang;
                cboKhachHang.DisplayMember = "TenHienThi";
                cboKhachHang.ValueMember = "MaKhachHang";
            }
            else
            {
                cboKhachHang.Items.Add(maKhachHang);
                cboKhachHang.SelectedIndex = 0;
                cboKhachHang.Enabled = false;
            }

            cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhachHang.Dock = DockStyle.Fill;

            DataTable cacLoai = new DataTable();
            cacLoai.Columns.Add("Ma", typeof(string));
            cacLoai.Columns.Add("Ten", typeof(string));
            cacLoai.Rows.Add("ThanhToan", "Thanh toán");
            cacLoai.Rows.Add("TietKiem", "Tiết kiệm");

            cboLoaiTK.DataSource = cacLoai;
            cboLoaiTK.DisplayMember = "Ten";
            cboLoaiTK.ValueMember = "Ma";
            cboLoaiTK.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiTK.Dock = DockStyle.Fill;

            if (loaiTK != null)
            {
                cboLoaiTK.SelectedValue = loaiTK;
            }
            else
            {
                cboLoaiTK.SelectedIndex = 0;
            }

            // Ô nhập số dư dạng văn bản, không có nút tăng/giảm.
            txtSoDu.Dock = DockStyle.Fill;
            txtSoDu.Text = soDu.ToString("0");
            txtSoDu.TextAlign = HorizontalAlignment.Right;

            bang.Controls.Add(TaoNhan("Khách hàng:"), 0, 0);
            bang.Controls.Add(cboKhachHang, 1, 0);

            bang.Controls.Add(TaoNhan("Loại tài khoản:"), 0, 1);
            bang.Controls.Add(cboLoaiTK, 1, 1);

            bang.Controls.Add(TaoNhan("Số dư:"), 0, 2);
            bang.Controls.Add(txtSoDu, 1, 2);

            FlowLayoutPanel nut = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft
            };

            Button btnLuu = new Button
            {
                Text = "Lưu",
                Width = 85
            };

            Button btnHuy = new Button
            {
                Text = "Hủy",
                Width = 85,
                DialogResult = DialogResult.Cancel
            };

            btnLuu.Click += delegate
            {
                // Chỉ yêu cầu chọn khách hàng khi thêm mới.
                if (maKhachHangBanDau == null &&
                    cboKhachHang.SelectedValue == null)
                {
                    MessageBox.Show("Hãy chọn khách hàng.");
                    return;
                }

                decimal soDuNhap;

                if (!decimal.TryParse(txtSoDu.Text.Trim(), out soDuNhap) ||
                    soDuNhap < 0 ||
                    decimal.Truncate(soDuNhap) != soDuNhap)
                {
                    MessageBox.Show("Số dư phải là số nguyên không âm.");
                    txtSoDu.Focus();
                    txtSoDu.SelectAll();
                    return;
                }

                SoDu = soDuNhap;
                DialogResult = DialogResult.OK;
                Close();
            };

            nut.Controls.Add(btnLuu);
            nut.Controls.Add(btnHuy);
            bang.Controls.Add(nut, 0, 3);
            bang.SetColumnSpan(nut, 2);

            AcceptButton = btnLuu;
            CancelButton = btnHuy;
        }

        private static Label TaoNhan(string noiDung)
        {
            return new Label
            {
                Text = noiDung,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
        }
    }
}
  