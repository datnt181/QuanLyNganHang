namespace QuanLyNganHang.Forms
{
	partial class frmLichSuGiaoDich
	{
		private System.ComponentModel.IContainer components = null;

		private System.Windows.Forms.Panel pnlHeader;
		private System.Windows.Forms.Label lblTieuDe;
		private System.Windows.Forms.Panel pnlLoc;
		private System.Windows.Forms.Label lblSoTK;
		private System.Windows.Forms.ComboBox cboSoTK;
		private System.Windows.Forms.Label lblLoai;
		private System.Windows.Forms.ComboBox cboLoai;
		private System.Windows.Forms.CheckBox chkTuNgay;
		private System.Windows.Forms.DateTimePicker dtpTuNgay;
		private System.Windows.Forms.CheckBox chkDenNgay;
		private System.Windows.Forms.DateTimePicker dtpDenNgay;
		private System.Windows.Forms.Button btnXem;
		private System.Windows.Forms.DataGridView dgvLichSu;
		private System.Windows.Forms.Label lblTong;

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
			this.pnlHeader = new System.Windows.Forms.Panel();
			this.lblTieuDe = new System.Windows.Forms.Label();
			this.pnlLoc = new System.Windows.Forms.Panel();
			this.lblSoTK = new System.Windows.Forms.Label();
			this.cboSoTK = new System.Windows.Forms.ComboBox();
			this.lblLoai = new System.Windows.Forms.Label();
			this.cboLoai = new System.Windows.Forms.ComboBox();
			this.chkTuNgay = new System.Windows.Forms.CheckBox();
			this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
			this.chkDenNgay = new System.Windows.Forms.CheckBox();
			this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
			this.btnXem = new System.Windows.Forms.Button();
			this.dgvLichSu = new System.Windows.Forms.DataGridView();
			this.lblTong = new System.Windows.Forms.Label();
			this.pnlHeader.SuspendLayout();
			this.pnlLoc.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvLichSu)).BeginInit();
			this.SuspendLayout();
			// 
			// pnlHeader
			// 
			this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(0, 90, 158);
			this.pnlHeader.Controls.Add(this.lblTieuDe);
			this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlHeader.Location = new System.Drawing.Point(0, 0);
			this.pnlHeader.Name = "pnlHeader";
			this.pnlHeader.Size = new System.Drawing.Size(1000, 64);
			this.pnlHeader.TabIndex = 0;
			// 
			// lblTieuDe
			// 
			this.lblTieuDe.AutoSize = true;
			this.lblTieuDe.BackColor = System.Drawing.Color.Transparent;
			this.lblTieuDe.Font = new System.Drawing.Font("Times New Roman", 16F);
			this.lblTieuDe.ForeColor = System.Drawing.Color.White;
			this.lblTieuDe.Location = new System.Drawing.Point(24, 16);
			this.lblTieuDe.Name = "lblTieuDe";
			this.lblTieuDe.Text = "LỊCH SỬ GIAO DỊCH";
			// 
			// pnlLoc
			// 
			this.pnlLoc.BackColor = System.Drawing.Color.WhiteSmoke;
			this.pnlLoc.Controls.Add(this.lblSoTK);
			this.pnlLoc.Controls.Add(this.cboSoTK);
			this.pnlLoc.Controls.Add(this.lblLoai);
			this.pnlLoc.Controls.Add(this.cboLoai);
			this.pnlLoc.Controls.Add(this.chkTuNgay);
			this.pnlLoc.Controls.Add(this.dtpTuNgay);
			this.pnlLoc.Controls.Add(this.chkDenNgay);
			this.pnlLoc.Controls.Add(this.dtpDenNgay);
			this.pnlLoc.Controls.Add(this.btnXem);
			this.pnlLoc.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlLoc.Location = new System.Drawing.Point(0, 64);
			this.pnlLoc.Name = "pnlLoc";
			this.pnlLoc.Size = new System.Drawing.Size(1000, 100);
			this.pnlLoc.TabIndex = 1;
			// 
			// lblSoTK
			// 
			this.lblSoTK.AutoSize = true;
			this.lblSoTK.Location = new System.Drawing.Point(20, 19);
			this.lblSoTK.Name = "lblSoTK";
			this.lblSoTK.Text = "Số tài khoản:";
			// 
			// cboSoTK
			// 
			this.cboSoTK.FormattingEnabled = true;
			this.cboSoTK.Location = new System.Drawing.Point(125, 15);
			this.cboSoTK.MaxLength = 20;
			this.cboSoTK.Name = "cboSoTK";
			this.cboSoTK.Size = new System.Drawing.Size(200, 25);
			this.cboSoTK.TabIndex = 0;
			// 
			// lblLoai
			// 
			this.lblLoai.AutoSize = true;
			this.lblLoai.Location = new System.Drawing.Point(350, 19);
			this.lblLoai.Name = "lblLoai";
			this.lblLoai.Text = "Loại giao dịch:";
			// 
			// cboLoai
			// 
			this.cboLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboLoai.FormattingEnabled = true;
			this.cboLoai.Location = new System.Drawing.Point(465, 15);
			this.cboLoai.Name = "cboLoai";
			this.cboLoai.Size = new System.Drawing.Size(160, 25);
			this.cboLoai.TabIndex = 1;
			// 
			// chkTuNgay
			// 
			this.chkTuNgay.AutoSize = true;
			this.chkTuNgay.Location = new System.Drawing.Point(20, 58);
			this.chkTuNgay.Name = "chkTuNgay";
			this.chkTuNgay.TabIndex = 2;
			this.chkTuNgay.Text = "Từ ngày";
			this.chkTuNgay.UseVisualStyleBackColor = true;
			this.chkTuNgay.CheckedChanged += new System.EventHandler(this.chkTuNgay_CheckedChanged);
			// 
			// dtpTuNgay
			// 
			this.dtpTuNgay.Enabled = false;
			this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
			this.dtpTuNgay.Location = new System.Drawing.Point(125, 55);
			this.dtpTuNgay.Name = "dtpTuNgay";
			this.dtpTuNgay.Size = new System.Drawing.Size(200, 25);
			this.dtpTuNgay.TabIndex = 3;
			// 
			// chkDenNgay
			// 
			this.chkDenNgay.AutoSize = true;
			this.chkDenNgay.Location = new System.Drawing.Point(350, 58);
			this.chkDenNgay.Name = "chkDenNgay";
			this.chkDenNgay.TabIndex = 4;
			this.chkDenNgay.Text = "Đến ngày";
			this.chkDenNgay.UseVisualStyleBackColor = true;
			this.chkDenNgay.CheckedChanged += new System.EventHandler(this.chkDenNgay_CheckedChanged);
			// 
			// dtpDenNgay
			// 
			this.dtpDenNgay.Enabled = false;
			this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
			this.dtpDenNgay.Location = new System.Drawing.Point(465, 55);
			this.dtpDenNgay.Name = "dtpDenNgay";
			this.dtpDenNgay.Size = new System.Drawing.Size(160, 25);
			this.dtpDenNgay.TabIndex = 5;
			// 
			// btnXem
			// 
			this.btnXem.BackColor = System.Drawing.Color.FromArgb(0, 90, 158);
			this.btnXem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnXem.ForeColor = System.Drawing.Color.White;
			this.btnXem.Location = new System.Drawing.Point(660, 30);
			this.btnXem.Name = "btnXem";
			this.btnXem.Size = new System.Drawing.Size(130, 38);
			this.btnXem.TabIndex = 6;
			this.btnXem.Text = "Xem lịch sử";
			this.btnXem.UseVisualStyleBackColor = false;
			this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
			// 
			// dgvLichSu
			// 
			this.dgvLichSu.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvLichSu.Location = new System.Drawing.Point(0, 164);
			this.dgvLichSu.Name = "dgvLichSu";
			this.dgvLichSu.TabIndex = 2;
			this.dgvLichSu.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvLichSu_CellFormatting);
			// 
			// lblTong
			// 
			this.lblTong.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.lblTong.Location = new System.Drawing.Point(0, 570);
			this.lblTong.Name = "lblTong";
			this.lblTong.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
			this.lblTong.Size = new System.Drawing.Size(1000, 30);
			this.lblTong.TabIndex = 3;
			this.lblTong.Text = "Tổng cộng: 0 giao dịch";
			this.lblTong.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// frmLichSuGiaoDich
			// 
			this.ClientSize = new System.Drawing.Size(1000, 600);
			this.Controls.Add(this.dgvLichSu);
			this.Controls.Add(this.lblTong);
			this.Controls.Add(this.pnlLoc);
			this.Controls.Add(this.pnlHeader);
			this.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.Name = "frmLichSuGiaoDich";
			this.Text = "Lịch sử giao dịch";
			this.pnlHeader.ResumeLayout(false);
			this.pnlHeader.PerformLayout();
			this.pnlLoc.ResumeLayout(false);
			this.pnlLoc.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvLichSu)).EndInit();
			this.ResumeLayout(false);

		}
	}
}