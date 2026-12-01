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
    public partial class frmLichSuGiaoDich : Form
    {
        private readonly GiaoDichDAL dal = new GiaoDichDAL();
        private TaiKhoan taiKhoan;

        /// <summary>Hàm dựng không tham số cho trình Designer.</summary>
        public frmLichSuGiaoDich() { InitializeComponent(); }

        public frmLichSuGiaoDich(TaiKhoan taiKhoan) : this()
        {
            this.taiKhoan = taiKhoan;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            CauHinhLuoi();

            cboLoai.Items.AddRange(new object[] { "Tất cả", "Nap", "Rut", "ChuyenDi", "ChuyenDen" });
            cboLoai.SelectedIndex = 0;

            NapDanhSachTK();
            TaiLichSu();
        }

        private void CauHinhLuoi()
        {
            dgvLichSu.AutoGenerateColumns = true;
            dgvLichSu.AllowUserToAddRows = false;
            dgvLichSu.AllowUserToDeleteRows = false;
            dgvLichSu.ReadOnly = true;
            dgvLichSu.RowHeadersVisible = false;
            dgvLichSu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLichSu.MultiSelect = false;
            dgvLichSu.BackgroundColor = Color.White;
            dgvLichSu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLichSu.EnableHeadersVisualStyles = false;
            dgvLichSu.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvLichSu.ColumnHeadersHeight = 34;
            dgvLichSu.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 90, 158);
            dgvLichSu.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 90, 158);
            dgvLichSu.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvLichSu.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvLichSu.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 246, 252);
        }

        private void NapDanhSachTK()
        {
            try
            {
                bool laKhach = taiKhoan != null && taiKhoan.LaKhachHang;
                // Lịch sử: hiện cả TK đã khóa/đóng (chiHoatDong = false).
                DataTable dt = dal.LayDanhSachSoTaiKhoan(
                    laKhach ? taiKhoan.MaKhachHang : null, false);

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
                if (!laKhach)
                {
                    cboSoTK.SelectedIndex = -1;
                    cboSoTK.Text = "";
                }
            }
            catch (Exception ex) { Ui.Error(ex); }
        }

        private void chkTuNgay_CheckedChanged(object sender, EventArgs e)
        {
            dtpTuNgay.Enabled = chkTuNgay.Checked;
        }

        private void chkDenNgay_CheckedChanged(object sender, EventArgs e)
        {
            dtpDenNgay.Enabled = chkDenNgay.Checked;
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            TaiLichSu();
        }

        private void TaiLichSu()
        {
            string so = cboSoTK.Text.Trim();

            if (taiKhoan != null && taiKhoan.LaKhachHang && so.Length == 0)
            {
                Ui.Warn("Bạn chưa có tài khoản ngân hàng nào.");
                return;
            }

            DateTime? tu = chkTuNgay.Checked ? (DateTime?)dtpTuNgay.Value.Date : null;
            DateTime? den = chkDenNgay.Checked ? (DateTime?)dtpDenNgay.Value.Date : null;

            if (tu.HasValue && den.HasValue && tu.Value > den.Value)
            {
                Ui.Warn("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
                return;
            }

            string loai = cboLoai.SelectedIndex <= 0 ? null : cboLoai.Text;

            try
            {
                DataTable dt = dal.LayLichSuGiaoDich(so.Length == 0 ? null : so, tu, den, loai);
                dgvLichSu.DataSource = dt;
                DinhDangCot();
                lblTong.Text = "Tổng cộng: " + dt.Rows.Count + " giao dịch";
            }
            catch (Exception ex) { Ui.Error(ex); }
        }

        private void DinhDangCot()
        {
            dgvLichSu.Columns["MaGD"].HeaderText = "Mã GD";
            dgvLichSu.Columns["MaGD"].FillWeight = 45;
            dgvLichSu.Columns["SoTaiKhoan"].HeaderText = "Số tài khoản";
            dgvLichSu.Columns["Loai"].HeaderText = "Loại giao dịch";
            dgvLichSu.Columns["SoTien"].HeaderText = "Số tiền";
            dgvLichSu.Columns["SoTien"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvLichSu.Columns["SoDuSau"].HeaderText = "Số dư sau";
            dgvLichSu.Columns["SoDuSau"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvLichSu.Columns["ThoiGian"].HeaderText = "Thời gian";
            dgvLichSu.Columns["ThoiGian"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";
            dgvLichSu.Columns["GhiChu"].HeaderText = "Ghi chú";
            dgvLichSu.Columns["GhiChu"].FillWeight = 160;
        }

        private static string TenLoai(string loai)
        {
            switch (loai)
            {
                case "Nap": return "Nạp tiền";
                case "Rut": return "Rút tiền";
                case "ChuyenDi": return "Chuyển đi";
                case "ChuyenDen": return "Nhận chuyển khoản";
                default: return loai;
            }
        }

        private void dgvLichSu_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null || e.Value == DBNull.Value) return;

            string cot = dgvLichSu.Columns[e.ColumnIndex].Name;
            string loai = Convert.ToString(dgvLichSu.Rows[e.RowIndex].Cells["Loai"].Value);

            if (cot == "Loai")
            {
                e.Value = TenLoai(loai);
                e.FormattingApplied = true;
            }
            else if (cot == "SoTien")
            {
                bool tru = loai == "Rut" || loai == "ChuyenDi";
                e.Value = (tru ? "- " : "+ ") + Ui.Money(Convert.ToDecimal(e.Value));
                e.CellStyle.ForeColor = tru ? Color.Firebrick : Color.SeaGreen;
                e.FormattingApplied = true;
            }
            else if (cot == "SoDuSau")
            {
                e.Value = Ui.Money(Convert.ToDecimal(e.Value));
                e.FormattingApplied = true;
            }
        }
    }
}