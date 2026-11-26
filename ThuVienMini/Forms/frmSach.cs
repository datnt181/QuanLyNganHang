using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using ThuVienMini.DAL;
using ThuVienMini.Entities;
using ThuVienMini.Helpers;

namespace ThuVienMini.Forms
{
    public partial class frmSach : Form
    {
        private readonly SachDAL dal = new SachDAL();
        private readonly bool laAdmin;

        private DataTable bang;
        private bool dangChon;
        private string maDangSua;

        /// <summary>Hàm dựng không tham số cho trình Designer.</summary>
        public frmSach() : this(true) { }

        public frmSach(bool laAdmin)
        {
            InitializeComponent();
            this.laAdmin = laAdmin;

            errors.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errors.ContainerControl = this;

            lblHint.Text = laAdmin
                ? "Mã: S + 3 chữ số (ví dụ S006).\nChọn một dòng để sửa hoặc xóa.\nNhấn Làm mới để thêm đầu sách khác."
                : "Tài khoản Nhân viên chỉ được xem danh mục.\nChức năng Thêm/Sửa/Xóa bị vô hiệu hóa.";

            if (!laAdmin)
            {
                btnAdd.Enabled = btnEdit.Enabled = btnDelete.Enabled = false;
                grpThongTin.Enabled = false;
            }

            SuKien.DuLieuThayDoi += OnDataChanged;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            cboFilter.SelectedIndex = 0;
            NapLuoi();
            XoaForm();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            SuKien.DuLieuThayDoi -= OnDataChanged;
            base.OnFormClosed(e);
        }

        private void NapLuoi()
        {
            try
            {
                bang = dal.LayDanhSach();
                dgvSach.DataSource = bang.DefaultView;
                LocDuLieu();
            }
            catch (SqlException ex)
            {
                Ui.Error(new Exception(DatabaseHelper.MoTaLoi(ex)));
            }
        }

        private void LocDuLieu()
        {
            if (bang == null)
                return;

            string tuKhoa = txtSearch.Text.Trim().Replace("'", "''");
            string theLoai = cboFilter.SelectedItem as string;

            string loc = "(TenSach LIKE '%" + tuKhoa + "%' OR TacGia LIKE '%" + tuKhoa + "%')";
            if (theLoai != null && theLoai != "(Tất cả)")
                loc += " AND TheLoai = '" + theLoai + "'";

            bang.DefaultView.RowFilter = loc;
            lblSummary.Text = "Hiển thị " + bang.DefaultView.Count + "/" + bang.Rows.Count
                + " đầu sách • Bấm tiêu đề cột để sắp xếp • Chữ xám: hết bản";
        }

        private void dgvSach_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var drv = dgvSach.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (drv != null && Convert.ToInt32(drv["SoLuongCon"]) == 0)
                e.CellStyle.ForeColor = Color.Gray;
        }

        private void dgvSach_SelectionChanged(object sender, EventArgs e)
        {
            if (dangChon || dgvSach.CurrentRow == null)
                return;

            var drv = dgvSach.CurrentRow.DataBoundItem as DataRowView;
            if (drv == null)
                return;

            var sach = Sach.FromRow(drv.Row);
            maDangSua = sach.MaSach;
            txtCode.ReadOnly = true;
            txtCode.Text = sach.MaSach;
            txtTitle.Text = sach.TenSach;
            txtAuthor.Text = sach.TacGia;
            cboCategory.SelectedItem = sach.TheLoai;
            txtYear.Text = sach.NamXB.ToString();
            txtQuantity.Text = sach.SoLuong.ToString();
            errors.Clear();

            if (laAdmin)
            {
                btnAdd.Enabled = false;
                btnEdit.Enabled = btnDelete.Enabled = true;
            }
        }

        private void XoaForm()
        {
            maDangSua = null;
            txtCode.ReadOnly = false;
            dangChon = true;
            dgvSach.ClearSelection();
            dangChon = false;

            txtCode.Clear();
            txtTitle.Clear();
            txtAuthor.Clear();
            cboCategory.SelectedIndex = -1;
            txtYear.Text = DateTime.Today.Year.ToString();
            txtQuantity.Text = "1";
            errors.Clear();

            if (laAdmin)
            {
                btnAdd.Enabled = true;
                btnEdit.Enabled = btnDelete.Enabled = false;
                txtCode.Focus();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e) { LuuSach(false); }
        private void btnEdit_Click(object sender, EventArgs e) { LuuSach(true); }
        private void btnNew_Click(object sender, EventArgs e) { XoaForm(); }
        private void txtSearch_TextChanged(object sender, EventArgs e) { LocDuLieu(); }
        private void cboFilter_SelectedIndexChanged(object sender, EventArgs e) { LocDuLieu(); }
        private void txtAuthor_Leave(object sender, EventArgs e)
        {
            txtAuthor.Text = Validator.ChuanHoaTen(txtAuthor.Text);
        }

        private void LuuSach(bool sua)
        {
            errors.Clear();
            txtAuthor.Text = Validator.ChuanHoaTen(txtAuthor.Text);

            string ma = txtCode.Text.Trim();
            int nam, soLuong;
            bool namOk = int.TryParse(txtYear.Text.Trim(), out nam);
            bool soLuongOk = int.TryParse(txtQuantity.Text.Trim(), out soLuong);
            bool ok = true;

            if (!Validator.MaSachHopLe(ma))
            {
                errors.SetError(txtCode, "Mã dạng S + 3 chữ số (ví dụ S006).");
                ok = false;
            }
            else if (!sua && dal.TonTai(ma))
            {
                errors.SetError(txtCode, "Mã sách đã tồn tại.");
                ok = false;
            }
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                errors.SetError(txtTitle, "Tên sách không được rỗng.");
                ok = false;
            }
            if (string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                errors.SetError(txtAuthor, "Tác giả không được rỗng.");
                ok = false;
            }
            if (cboCategory.SelectedIndex < 0)
            {
                errors.SetError(cboCategory, "Chọn thể loại.");
                ok = false;
            }
            if (!namOk || nam < 1900 || nam > DateTime.Today.Year)
            {
                errors.SetError(txtYear, "Năm XB từ 1900 đến " + DateTime.Today.Year + ".");
                ok = false;
            }
            if (!soLuongOk || soLuong < 1)
            {
                errors.SetError(txtQuantity, "Số lượng là số nguyên ≥ 1.");
                ok = false;
            }
            if (!ok)
                return;

            var sach = new Sach
            {
                MaSach = ma,
                TenSach = txtTitle.Text.Trim(),
                TacGia = txtAuthor.Text.Trim(),
                TheLoai = cboCategory.SelectedItem.ToString(),
                NamXB = nam,
                SoLuong = soLuong,
                SoLuongCon = soLuong
            };

            try
            {
                if (sua)
                {
                    int dangMuon = dal.DemPhieuChuaTra(ma);
                    if (soLuong < dangMuon)
                    {
                        errors.SetError(txtQuantity,
                            "Không được giảm tổng số bản xuống dưới số bản đang cho mượn ("
                            + dangMuon + ").");
                        return;
                    }
                    sach.SoLuongCon = soLuong - dangMuon;
                    dal.SuaSach(sach);
                }
                else
                {
                    dal.ThemSach(sach);
                }

                NapLuoi();
                ChonDong(ma);
                SuKien.BaoThayDoi();
            }
            catch (SqlException ex)
            {
                Ui.Error(new Exception(DatabaseHelper.MoTaLoi(ex)));
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (maDangSua == null)
                return;

            try
            {
                int dangMuon = dal.DemPhieuChuaTra(maDangSua);
                if (dangMuon > 0)
                {
                    Ui.Error(new InvalidOperationException(
                        "Không thể xóa: đầu sách đang có " + dangMuon + " phiếu mượn chưa trả."));
                    return;
                }

                if (MessageBox.Show("Xóa đầu sách " + maDangSua + "?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                dal.XoaSach(maDangSua);
                NapLuoi();
                XoaForm();
                SuKien.BaoThayDoi();
            }
            catch (SqlException ex)
            {
                Ui.Error(new Exception(DatabaseHelper.MoTaLoi(ex)));
            }
        }

        private void ChonDong(string maSach)
        {
            foreach (DataGridViewRow row in dgvSach.Rows)
            {
                var drv = row.DataBoundItem as DataRowView;
                if (drv != null && drv["MaSach"].ToString().Trim() == maSach)
                {
                    row.Selected = true;
                    dgvSach.CurrentCell = row.Cells[0];
                    return;
                }
            }
            XoaForm();
        }

        private void OnDataChanged(object sender, EventArgs e)
        {
            string ma = maDangSua;
            NapLuoi();
            if (ma != null)
                ChonDong(ma);
        }
    }
}
