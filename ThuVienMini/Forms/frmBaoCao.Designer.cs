namespace ThuVienMini.Forms
{
    partial class frmBaoCao
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvQuaHan;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaPhieu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaThe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenBanDoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenSach;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHanTra;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoNgayTre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPhatHienThi;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgvQuaHan = new System.Windows.Forms.DataGridView();
            this.lblSummary = new System.Windows.Forms.Label();
            this.colMaPhieu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaThe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenBanDoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenSach = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHanTra = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoNgayTre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPhatHienThi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuaHan)).BeginInit();
            this.SuspendLayout();
            //
            // btnRefresh
            //
            this.btnRefresh.Location = new System.Drawing.Point(12, 12);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 32);
            this.btnRefresh.TabIndex = 0;
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // dgvQuaHan
            //
            this.dgvQuaHan.AllowUserToAddRows = false;
            this.dgvQuaHan.AllowUserToDeleteRows = false;
            this.dgvQuaHan.AllowUserToResizeRows = false;
            this.dgvQuaHan.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvQuaHan.AutoGenerateColumns = false;
            this.dgvQuaHan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvQuaHan.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvQuaHan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvQuaHan.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colMaPhieu, this.colMaThe, this.colTenBanDoc, this.colTenSach,
                this.colHanTra, this.colSoNgayTre, this.colPhatHienThi});
            this.dgvQuaHan.Location = new System.Drawing.Point(12, 52);
            this.dgvQuaHan.MultiSelect = false;
            this.dgvQuaHan.Name = "dgvQuaHan";
            this.dgvQuaHan.ReadOnly = true;
            this.dgvQuaHan.RowHeadersVisible = false;
            this.dgvQuaHan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvQuaHan.Size = new System.Drawing.Size(876, 400);
            this.dgvQuaHan.TabIndex = 1;
            //
            // colMaPhieu
            //
            this.colMaPhieu.DataPropertyName = "MaPhieu";
            this.colMaPhieu.FillWeight = 115F;
            this.colMaPhieu.HeaderText = "Mã phiếu";
            this.colMaPhieu.Name = "colMaPhieu";
            this.colMaPhieu.ReadOnly = true;
            //
            // colMaThe
            //
            this.colMaThe.DataPropertyName = "MaThe";
            this.colMaThe.FillWeight = 80F;
            this.colMaThe.HeaderText = "Mã thẻ";
            this.colMaThe.Name = "colMaThe";
            this.colMaThe.ReadOnly = true;
            //
            // colTenBanDoc
            //
            this.colTenBanDoc.DataPropertyName = "TenBanDoc";
            this.colTenBanDoc.FillWeight = 150F;
            this.colTenBanDoc.HeaderText = "Bạn đọc";
            this.colTenBanDoc.Name = "colTenBanDoc";
            this.colTenBanDoc.ReadOnly = true;
            //
            // colTenSach
            //
            this.colTenSach.DataPropertyName = "TenSach";
            this.colTenSach.FillWeight = 190F;
            this.colTenSach.HeaderText = "Tên sách";
            this.colTenSach.Name = "colTenSach";
            this.colTenSach.ReadOnly = true;
            //
            // colHanTra
            //
            this.colHanTra.DataPropertyName = "HanTra";
            this.colHanTra.FillWeight = 85F;
            this.colHanTra.HeaderText = "Hạn trả";
            this.colHanTra.Name = "colHanTra";
            this.colHanTra.ReadOnly = true;
            this.colHanTra.DefaultCellStyle.Format = "dd/MM/yyyy";
            //
            // colSoNgayTre
            //
            this.colSoNgayTre.DataPropertyName = "SoNgayTre";
            this.colSoNgayTre.FillWeight = 75F;
            this.colSoNgayTre.HeaderText = "Trễ (ngày)";
            this.colSoNgayTre.Name = "colSoNgayTre";
            this.colSoNgayTre.ReadOnly = true;
            //
            // colPhatHienThi
            //
            this.colPhatHienThi.DataPropertyName = "PhatHienThi";
            this.colPhatHienThi.FillWeight = 110F;
            this.colPhatHienThi.HeaderText = "Phạt tạm tính";
            this.colPhatHienThi.Name = "colPhatHienThi";
            this.colPhatHienThi.ReadOnly = true;
            //
            // lblSummary
            //
            this.lblSummary.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSummary.AutoSize = true;
            this.lblSummary.Location = new System.Drawing.Point(12, 464);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(0, 19);
            this.lblSummary.TabIndex = 2;
            //
            // frmBaoCao
            //
            this.ClientSize = new System.Drawing.Size(900, 500);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.dgvQuaHan);
            this.Controls.Add(this.lblSummary);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(760, 420);
            this.Name = "frmBaoCao";
            this.Text = "Báo cáo phiếu quá hạn";
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuaHan)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
