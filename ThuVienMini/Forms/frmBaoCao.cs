using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using ThuVienMini.DAL;
using ThuVienMini.Helpers;

namespace ThuVienMini.Forms
{
    public partial class frmBaoCao : Form
    {
        private readonly PhieuMuonDAL phieuDal = new PhieuMuonDAL();

        public frmBaoCao()
        {
            InitializeComponent();
            SuKien.DuLieuThayDoi += OnDataChanged;
            NapDuLieu();
        }

        private void NapDuLieu()
        {
            try
            {
                DataTable dt = phieuDal.LayPhieuQuaHan();
                dt.Columns.Add("SoNgayTre", typeof(int));
                dt.Columns.Add("PhatHienThi", typeof(string));

                decimal tongPhat = 0;
                foreach (DataRow row in dt.Rows)
                {
                    DateTime hanTra = Convert.ToDateTime(row["HanTra"]);
                    int tre = Validator.SoNgayTre(hanTra, DateTime.Today);
                    decimal phat = Validator.TienPhat(hanTra, DateTime.Today);
                    tongPhat += phat;

                    row["SoNgayTre"] = tre;
                    row["PhatHienThi"] = Ui.Money(phat);
                }

                dgvQuaHan.DataSource = dt;
                foreach (DataGridViewRow row in dgvQuaHan.Rows)
                    row.DefaultCellStyle.ForeColor = Color.Firebrick;

                lblSummary.Text = "Ngày báo cáo: " + Ui.Date(DateTime.Today) + " • "
                    + dt.Rows.Count + " phiếu quá hạn • Tổng phạt tạm tính: "
                    + Ui.Money(tongPhat);
            }
            catch (SqlException ex)
            {
                Ui.Error(new Exception(DatabaseHelper.MoTaLoi(ex)));
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) { NapDuLieu(); }

        private void OnDataChanged(object sender, EventArgs e) { NapDuLieu(); }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            SuKien.DuLieuThayDoi -= OnDataChanged;
            base.OnFormClosed(e);
        }
    }
}
