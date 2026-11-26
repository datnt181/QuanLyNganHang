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
    public partial class frmMuonTra : Form
    {
        private readonly PhieuMuonDAL phieuDal = new PhieuMuonDAL();
        private readonly SachDAL sachDal = new SachDAL();

        private DataTable bang;
        private PhieuMuon phieuChon;
        private bool dangNap;

        public frmMuonTra()
        {
            InitializeComponent();

            errors.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errors.ContainerControl = this;
            cboBooks.DisplayMember = "TenSach";
            cboBooks.ValueMember = "MaSach";

            SuKien.DuLieuThayDoi += OnDataChanged;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            dateBorrow.MaxDate = DateTime.Today;
            dateReturn.MaxDate = DateTime.Today;
            CapNhatHanTra();
            NapDuLieu();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            SuKien.DuLieuThayDoi -= OnDataChanged;
            base.OnFormClosed(e);
        }

        private void dateBorrow_ValueChanged(object sender, EventArgs e) { CapNhatHanTra(); }
        private void dateReturn_ValueChanged(object sender, EventArgs e) { TinhPhat(); }
        private void txtReader_Leave(object sender, EventArgs e)
        {
            txtReader.Text = Validator.ChuanHoaTen(txtReader.Text);
        }
        private void chkHienDaTra_CheckedChanged(object sender, EventArgs e) { LocDuLieu(); }

        private void CapNhatHanTra()
        {
            txtDue.Text = Ui.Date(dateBorrow.Value.Date.AddDays(14));
        }

        private void NapDuLieu()
        {
            if (dangNap)
                return;
            dangNap = true;
            try
            {
                string maGiu = cboBooks.SelectedValue as string;
                DataTable dtSach = sachDal.LaySachConBan();
                cboBooks.DataSource = dtSach;
                if (maGiu != null)
                    cboBooks.SelectedValue = maGiu;
                btnBorrow.Enabled = dtSach.Rows.Count > 0;

                string maPhieuGiu = phieuChon != null ? phieuChon.MaPhieu : null;
                bang = phieuDal.LayTatCa();
                dgvPhieu.DataSource = bang.DefaultView;
                LocDuLieu();
                if (maPhieuGiu != null)
                    ChonLaiPhieu(maPhieuGiu);
            }
            catch (SqlException ex)
            {
                Ui.Error(new Exception(DatabaseHelper.MoTaLoi(ex)));
            }
            finally
            {
                dangNap = false;
            }
            TinhPhat();
        }

        private void LocDuLieu()
        {
            if (bang == null)
                return;

            bang.DefaultView.RowFilter = chkHienDaTra.Checked ? "" : "NgayTra IS NULL";

            int chuaTra = 0, quaHan = 0;
            foreach (DataRow r in bang.Rows)
            {
                if (r["NgayTra"] == DBNull.Value)
                {
                    chuaTra++;
                    if (Convert.ToDateTime(r["HanTra"]).Date < DateTime.Today)
                        quaHan++;
                }
            }
            lblSummary.Text = chuaTra + " phiếu chưa trả • " + quaHan
                + " phiếu quá hạn (chữ đỏ)";
        }

        private void dgvPhieu_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var drv = dgvPhieu.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (drv == null)
                return;

            if (drv["NgayTra"] == DBNull.Value
                && Convert.ToDateTime(drv["HanTra"]).Date < DateTime.Today)
            {
                e.CellStyle.ForeColor = Color.Firebrick;
            }
        }

        private void dgvPhieu_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNap || dgvPhieu.CurrentRow == null)
                return;

            var drv = dgvPhieu.CurrentRow.DataBoundItem as DataRowView;
            phieuChon = drv == null ? null : PhieuMuon.FromRow(drv.Row);

            if (phieuChon != null && !phieuChon.DaTra)
            {
                lblSelected.Text = phieuChon.MaPhieu + " – " + phieuChon.TenSach;
                dateReturn.MinDate = phieuChon.NgayMuon.Date;
                if (dateReturn.Value.Date < phieuChon.NgayMuon.Date)
                    dateReturn.Value = DateTime.Today;
                btnReturn.Enabled = true;
            }
            else
            {
                lblSelected.Text = phieuChon != null && phieuChon.DaTra
                    ? "Phiếu đã trả"
                    : "Chọn phiếu bên phải";
                btnReturn.Enabled = false;
            }
            TinhPhat();
        }

        private void TinhPhat()
        {
            if (phieuChon == null || phieuChon.DaTra)
            {
                txtLate.Text = "0";
                lblFine.Text = Ui.Money(0);
                return;
            }

            txtLate.Text = Validator.SoNgayTre(phieuChon.HanTra, dateReturn.Value).ToString();
            lblFine.Text = Ui.Money(Validator.TienPhat(phieuChon.HanTra, dateReturn.Value));
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            errors.Clear();
            txtReader.Text = Validator.ChuanHoaTen(txtReader.Text);

            string maSach = cboBooks.SelectedValue as string;
            string maThe = txtCard.Text.Trim();
            string banDoc = txtReader.Text.Trim();
            bool ok = true;

            if (string.IsNullOrEmpty(maSach))
            {
                errors.SetError(cboBooks, "Chọn sách còn bản.");
                ok = false;
            }
            if (!Validator.MaTheHopLe(maThe))
            {
                errors.SetError(txtCard, "Mã thẻ gồm đúng 8 chữ số.");
                ok = false;
            }
            if (string.IsNullOrWhiteSpace(banDoc))
            {
                errors.SetError(txtReader, "Nhập tên bạn đọc.");
                ok = false;
            }
            if (!ok)
                return;

            try
            {
                if (phieuDal.DemChuaTraTheoThe(maThe) >= 3)
                    throw new MuonVuotHanMucException(
                        "Thẻ " + maThe + " đang giữ 3 cuốn chưa trả. Không thể mượn thêm.");

                if (phieuDal.DangMuonSach(maThe, maSach))
                    throw new MuonVuotHanMucException(
                        "Thẻ " + maThe + " đang mượn đầu sách này và chưa trả.");

                string maPhieu = phieuDal.SinhMaPhieu(dateBorrow.Value);
                phieuDal.LapPhieu(maPhieu, maSach, maThe, banDoc, dateBorrow.Value);

                MessageBox.Show("Đã lập phiếu " + maPhieu + ".\nHạn trả: "
                    + Ui.Date(dateBorrow.Value.Date.AddDays(14)) + ".", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtCard.Clear();
                txtReader.Clear();
                NapDuLieu();
                SuKien.BaoThayDoi();
            }
            catch (MuonVuotHanMucException ex)
            {
                MessageBox.Show(ex.Message, "Cảnh báo mượn sách",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                Ui.Error(new Exception(DatabaseHelper.MoTaLoi(ex)));
            }
            catch (Exception ex)
            {
                Ui.Error(ex);
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (phieuChon == null || phieuChon.DaTra)
                return;

            decimal phat = Validator.TienPhat(phieuChon.HanTra, dateReturn.Value);

            if (MessageBox.Show("Xác nhận trả phiếu " + phieuChon.MaPhieu
                + "?\nTiền phạt: " + Ui.Money(phat), "Trả sách",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                phieuDal.TraSach(phieuChon.MaPhieu, phieuChon.MaSach,
                    dateReturn.Value, phat);

                MessageBox.Show("Đã nhận trả sách. Số bản còn đã được cập nhật.",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                phieuChon = null;
                NapDuLieu();
                SuKien.BaoThayDoi();
            }
            catch (SqlException ex)
            {
                Ui.Error(new Exception(DatabaseHelper.MoTaLoi(ex)));
            }
        }

        private void ChonLaiPhieu(string maPhieu)
        {
            foreach (DataGridViewRow row in dgvPhieu.Rows)
            {
                var drv = row.DataBoundItem as DataRowView;
                if (drv != null && drv["MaPhieu"].ToString().Trim() == maPhieu)
                {
                    row.Selected = true;
                    dgvPhieu.CurrentCell = row.Cells[0];
                    return;
                }
            }
        }

        private void OnDataChanged(object sender, EventArgs e) { NapDuLieu(); }
    }
}
