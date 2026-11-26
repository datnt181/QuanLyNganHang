namespace ThuVienMini.Forms
{
    partial class frmMuonTra
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox grpLapPhieu;
        private System.Windows.Forms.Label lblSach;
        private System.Windows.Forms.Label lblMaThe;
        private System.Windows.Forms.Label lblBanDoc;
        private System.Windows.Forms.Label lblNgayMuon;
        private System.Windows.Forms.Label lblHanTra;
        private System.Windows.Forms.ComboBox cboBooks;
        private System.Windows.Forms.TextBox txtCard;
        private System.Windows.Forms.TextBox txtReader;
        private System.Windows.Forms.DateTimePicker dateBorrow;
        private System.Windows.Forms.TextBox txtDue;
        private System.Windows.Forms.Button btnBorrow;
        private System.Windows.Forms.GroupBox grpTraSach;
        private System.Windows.Forms.Label lblPhieuLabel;
        private System.Windows.Forms.Label lblSelected;
        private System.Windows.Forms.Label lblNgayTra;
        private System.Windows.Forms.Label lblNgayTre;
        private System.Windows.Forms.Label lblTienPhat;
        private System.Windows.Forms.DateTimePicker dateReturn;
        private System.Windows.Forms.TextBox txtLate;
        private System.Windows.Forms.Label lblFine;
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.Label lblRules;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.CheckBox chkHienDaTra;
        private System.Windows.Forms.DataGridView dgvPhieu;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaPhieu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaThe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenBanDoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenSach;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgayMuon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHanTra;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgayTra;
        private System.Windows.Forms.ErrorProvider errors;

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
            this.components = new System.ComponentModel.Container();
            this.grpLapPhieu = new System.Windows.Forms.GroupBox();
            this.lblSach = new System.Windows.Forms.Label();
            this.lblMaThe = new System.Windows.Forms.Label();
            this.lblBanDoc = new System.Windows.Forms.Label();
            this.lblNgayMuon = new System.Windows.Forms.Label();
            this.lblHanTra = new System.Windows.Forms.Label();
            this.cboBooks = new System.Windows.Forms.ComboBox();
            this.txtCard = new System.Windows.Forms.TextBox();
            this.txtReader = new System.Windows.Forms.TextBox();
            this.dateBorrow = new System.Windows.Forms.DateTimePicker();
            this.txtDue = new System.Windows.Forms.TextBox();
            this.btnBorrow = new System.Windows.Forms.Button();
            this.grpTraSach = new System.Windows.Forms.GroupBox();
            this.lblPhieuLabel = new System.Windows.Forms.Label();
            this.lblSelected = new System.Windows.Forms.Label();
            this.lblNgayTra = new System.Windows.Forms.Label();
            this.lblNgayTre = new System.Windows.Forms.Label();
            this.lblTienPhat = new System.Windows.Forms.Label();
            this.dateReturn = new System.Windows.Forms.DateTimePicker();
            this.txtLate = new System.Windows.Forms.TextBox();
            this.lblFine = new System.Windows.Forms.Label();
            this.btnReturn = new System.Windows.Forms.Button();
            this.lblRules = new System.Windows.Forms.Label();
            this.lblHeader = new System.Windows.Forms.Label();
            this.chkHienDaTra = new System.Windows.Forms.CheckBox();
            this.dgvPhieu = new System.Windows.Forms.DataGridView();
            this.lblSummary = new System.Windows.Forms.Label();
            this.colMaPhieu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaThe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenBanDoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenSach = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgayMuon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHanTra = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgayTra = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.errors = new System.Windows.Forms.ErrorProvider(this.components);
            this.grpLapPhieu.SuspendLayout();
            this.grpTraSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errors)).BeginInit();
            this.SuspendLayout();
            //
            // grpLapPhieu
            //
            this.grpLapPhieu.Controls.Add(this.lblSach);
            this.grpLapPhieu.Controls.Add(this.cboBooks);
            this.grpLapPhieu.Controls.Add(this.lblMaThe);
            this.grpLapPhieu.Controls.Add(this.txtCard);
            this.grpLapPhieu.Controls.Add(this.lblBanDoc);
            this.grpLapPhieu.Controls.Add(this.txtReader);
            this.grpLapPhieu.Controls.Add(this.lblNgayMuon);
            this.grpLapPhieu.Controls.Add(this.dateBorrow);
            this.grpLapPhieu.Controls.Add(this.lblHanTra);
            this.grpLapPhieu.Controls.Add(this.txtDue);
            this.grpLapPhieu.Location = new System.Drawing.Point(12, 12);
            this.grpLapPhieu.Name = "grpLapPhieu";
            this.grpLapPhieu.Size = new System.Drawing.Size(350, 210);
            this.grpLapPhieu.TabIndex = 0;
            this.grpLapPhieu.TabStop = false;
            this.grpLapPhieu.Text = "Lập phiếu mượn";
            //
            // lblSach
            //
            this.lblSach.AutoSize = true;
            this.lblSach.Location = new System.Drawing.Point(16, 33);
            this.lblSach.Name = "lblSach";
            this.lblSach.Size = new System.Drawing.Size(38, 19);
            this.lblSach.Text = "Sách";
            //
            // cboBooks
            //
            this.cboBooks.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBooks.Location = new System.Drawing.Point(120, 30);
            this.cboBooks.Name = "cboBooks";
            this.cboBooks.Size = new System.Drawing.Size(210, 27);
            this.cboBooks.TabIndex = 0;
            //
            // lblMaThe
            //
            this.lblMaThe.AutoSize = true;
            this.lblMaThe.Location = new System.Drawing.Point(16, 68);
            this.lblMaThe.Name = "lblMaThe";
            this.lblMaThe.Size = new System.Drawing.Size(50, 19);
            this.lblMaThe.Text = "Mã thẻ";
            //
            // txtCard
            //
            this.txtCard.Location = new System.Drawing.Point(120, 65);
            this.txtCard.MaxLength = 8;
            this.txtCard.Name = "txtCard";
            this.txtCard.Size = new System.Drawing.Size(210, 27);
            this.txtCard.TabIndex = 1;
            //
            // lblBanDoc
            //
            this.lblBanDoc.AutoSize = true;
            this.lblBanDoc.Location = new System.Drawing.Point(16, 103);
            this.lblBanDoc.Name = "lblBanDoc";
            this.lblBanDoc.Size = new System.Drawing.Size(56, 19);
            this.lblBanDoc.Text = "Bạn đọc";
            //
            // txtReader
            //
            this.txtReader.Location = new System.Drawing.Point(120, 100);
            this.txtReader.MaxLength = 50;
            this.txtReader.Name = "txtReader";
            this.txtReader.Size = new System.Drawing.Size(210, 27);
            this.txtReader.TabIndex = 2;
            this.txtReader.Leave += new System.EventHandler(this.txtReader_Leave);
            //
            // lblNgayMuon
            //
            this.lblNgayMuon.AutoSize = true;
            this.lblNgayMuon.Location = new System.Drawing.Point(16, 138);
            this.lblNgayMuon.Name = "lblNgayMuon";
            this.lblNgayMuon.Size = new System.Drawing.Size(74, 19);
            this.lblNgayMuon.Text = "Ngày mượn";
            //
            // dateBorrow
            //
            this.dateBorrow.CustomFormat = "dd/MM/yyyy";
            this.dateBorrow.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateBorrow.Location = new System.Drawing.Point(120, 135);
            this.dateBorrow.Name = "dateBorrow";
            this.dateBorrow.Size = new System.Drawing.Size(210, 27);
            this.dateBorrow.TabIndex = 3;
            this.dateBorrow.ValueChanged += new System.EventHandler(this.dateBorrow_ValueChanged);
            //
            // lblHanTra
            //
            this.lblHanTra.AutoSize = true;
            this.lblHanTra.Location = new System.Drawing.Point(16, 173);
            this.lblHanTra.Name = "lblHanTra";
            this.lblHanTra.Size = new System.Drawing.Size(50, 19);
            this.lblHanTra.Text = "Hạn trả";
            //
            // txtDue
            //
            this.txtDue.Location = new System.Drawing.Point(120, 170);
            this.txtDue.Name = "txtDue";
            this.txtDue.ReadOnly = true;
            this.txtDue.Size = new System.Drawing.Size(210, 27);
            this.txtDue.TabIndex = 4;
            this.txtDue.TabStop = false;
            //
            // btnBorrow
            //
            this.btnBorrow.Location = new System.Drawing.Point(132, 230);
            this.btnBorrow.Name = "btnBorrow";
            this.btnBorrow.Size = new System.Drawing.Size(150, 34);
            this.btnBorrow.TabIndex = 1;
            this.btnBorrow.Text = "Lập phiếu";
            this.btnBorrow.Click += new System.EventHandler(this.btnBorrow_Click);
            //
            // grpTraSach
            //
            this.grpTraSach.Controls.Add(this.lblPhieuLabel);
            this.grpTraSach.Controls.Add(this.lblSelected);
            this.grpTraSach.Controls.Add(this.lblNgayTra);
            this.grpTraSach.Controls.Add(this.dateReturn);
            this.grpTraSach.Controls.Add(this.lblNgayTre);
            this.grpTraSach.Controls.Add(this.txtLate);
            this.grpTraSach.Controls.Add(this.lblTienPhat);
            this.grpTraSach.Controls.Add(this.lblFine);
            this.grpTraSach.Location = new System.Drawing.Point(12, 278);
            this.grpTraSach.Name = "grpTraSach";
            this.grpTraSach.Size = new System.Drawing.Size(350, 185);
            this.grpTraSach.TabIndex = 2;
            this.grpTraSach.TabStop = false;
            this.grpTraSach.Text = "Trả sách";
            //
            // lblPhieuLabel
            //
            this.lblPhieuLabel.AutoSize = true;
            this.lblPhieuLabel.Location = new System.Drawing.Point(16, 33);
            this.lblPhieuLabel.Name = "lblPhieuLabel";
            this.lblPhieuLabel.Size = new System.Drawing.Size(41, 19);
            this.lblPhieuLabel.Text = "Phiếu";
            //
            // lblSelected
            //
            this.lblSelected.AutoSize = true;
            this.lblSelected.Location = new System.Drawing.Point(120, 33);
            this.lblSelected.MaximumSize = new System.Drawing.Size(215, 0);
            this.lblSelected.Name = "lblSelected";
            this.lblSelected.Size = new System.Drawing.Size(126, 19);
            this.lblSelected.Text = "Chọn phiếu bên phải";
            //
            // lblNgayTra
            //
            this.lblNgayTra.AutoSize = true;
            this.lblNgayTra.Location = new System.Drawing.Point(16, 73);
            this.lblNgayTra.Name = "lblNgayTra";
            this.lblNgayTra.Size = new System.Drawing.Size(58, 19);
            this.lblNgayTra.Text = "Ngày trả";
            //
            // dateReturn
            //
            this.dateReturn.CustomFormat = "dd/MM/yyyy";
            this.dateReturn.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateReturn.Location = new System.Drawing.Point(120, 70);
            this.dateReturn.Name = "dateReturn";
            this.dateReturn.Size = new System.Drawing.Size(170, 27);
            this.dateReturn.TabIndex = 5;
            this.dateReturn.ValueChanged += new System.EventHandler(this.dateReturn_ValueChanged);
            //
            // lblNgayTre
            //
            this.lblNgayTre.AutoSize = true;
            this.lblNgayTre.Location = new System.Drawing.Point(16, 108);
            this.lblNgayTre.Name = "lblNgayTre";
            this.lblNgayTre.Size = new System.Drawing.Size(80, 19);
            this.lblNgayTre.Text = "Số ngày trễ";
            //
            // txtLate
            //
            this.txtLate.Location = new System.Drawing.Point(120, 105);
            this.txtLate.Name = "txtLate";
            this.txtLate.ReadOnly = true;
            this.txtLate.Size = new System.Drawing.Size(170, 27);
            this.txtLate.TabIndex = 6;
            this.txtLate.TabStop = false;
            this.txtLate.Text = "0";
            //
            // lblTienPhat
            //
            this.lblTienPhat.AutoSize = true;
            this.lblTienPhat.Location = new System.Drawing.Point(16, 148);
            this.lblTienPhat.Name = "lblTienPhat";
            this.lblTienPhat.Size = new System.Drawing.Size(63, 19);
            this.lblTienPhat.Text = "Tiền phạt";
            //
            // lblFine
            //
            this.lblFine.AutoSize = true;
            this.lblFine.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblFine.ForeColor = System.Drawing.Color.Firebrick;
            this.lblFine.Location = new System.Drawing.Point(116, 145);
            this.lblFine.Name = "lblFine";
            this.lblFine.Size = new System.Drawing.Size(30, 21);
            this.lblFine.Text = "0 đ";
            //
            // btnReturn
            //
            this.btnReturn.Enabled = false;
            this.btnReturn.Location = new System.Drawing.Point(132, 472);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(150, 34);
            this.btnReturn.TabIndex = 3;
            this.btnReturn.Text = "Xác nhận trả";
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            //
            // lblRules
            //
            this.lblRules.ForeColor = System.Drawing.Color.DimGray;
            this.lblRules.Location = new System.Drawing.Point(12, 515);
            this.lblRules.Name = "lblRules";
            this.lblRules.Size = new System.Drawing.Size(350, 80);
            this.lblRules.TabIndex = 4;
            this.lblRules.Text = "Hạn mượn: 14 ngày • Tối đa 3 cuốn/thẻ\r\nKhông mượn trùng đầu sách đang giữ.\r\nPhạt 5.000 đ/ngày, tối đa 200.000 đ.";
            //
            // lblHeader
            //
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblHeader.Location = new System.Drawing.Point(378, 15);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(103, 20);
            this.lblHeader.Text = "PHIẾU MƯỢN";
            //
            // chkHienDaTra
            //
            this.chkHienDaTra.AutoSize = true;
            this.chkHienDaTra.Location = new System.Drawing.Point(520, 16);
            this.chkHienDaTra.Name = "chkHienDaTra";
            this.chkHienDaTra.Size = new System.Drawing.Size(165, 23);
            this.chkHienDaTra.TabIndex = 5;
            this.chkHienDaTra.Text = "Hiện cả phiếu đã trả";
            this.chkHienDaTra.CheckedChanged += new System.EventHandler(this.chkHienDaTra_CheckedChanged);
            //
            // dgvPhieu
            //
            this.dgvPhieu.AllowUserToAddRows = false;
            this.dgvPhieu.AllowUserToDeleteRows = false;
            this.dgvPhieu.AllowUserToResizeRows = false;
            this.dgvPhieu.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPhieu.AutoGenerateColumns = false;
            this.dgvPhieu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPhieu.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvPhieu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPhieu.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colMaPhieu, this.colMaThe, this.colTenBanDoc, this.colTenSach,
                this.colNgayMuon, this.colHanTra, this.colNgayTra});
            this.dgvPhieu.Location = new System.Drawing.Point(378, 52);
            this.dgvPhieu.MultiSelect = false;
            this.dgvPhieu.Name = "dgvPhieu";
            this.dgvPhieu.ReadOnly = true;
            this.dgvPhieu.RowHeadersVisible = false;
            this.dgvPhieu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPhieu.Size = new System.Drawing.Size(670, 530);
            this.dgvPhieu.TabIndex = 6;
            this.dgvPhieu.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvPhieu_CellFormatting);
            this.dgvPhieu.SelectionChanged += new System.EventHandler(this.dgvPhieu_SelectionChanged);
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
            this.colTenBanDoc.FillWeight = 130F;
            this.colTenBanDoc.HeaderText = "Bạn đọc";
            this.colTenBanDoc.Name = "colTenBanDoc";
            this.colTenBanDoc.ReadOnly = true;
            //
            // colTenSach
            //
            this.colTenSach.DataPropertyName = "TenSach";
            this.colTenSach.FillWeight = 170F;
            this.colTenSach.HeaderText = "Sách";
            this.colTenSach.Name = "colTenSach";
            this.colTenSach.ReadOnly = true;
            //
            // colNgayMuon
            //
            this.colNgayMuon.DataPropertyName = "NgayMuon";
            this.colNgayMuon.FillWeight = 85F;
            this.colNgayMuon.HeaderText = "Ngày mượn";
            this.colNgayMuon.Name = "colNgayMuon";
            this.colNgayMuon.ReadOnly = true;
            this.colNgayMuon.DefaultCellStyle.Format = "dd/MM/yyyy";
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
            // colNgayTra
            //
            this.colNgayTra.DataPropertyName = "NgayTra";
            this.colNgayTra.FillWeight = 85F;
            this.colNgayTra.HeaderText = "Ngày trả";
            this.colNgayTra.Name = "colNgayTra";
            this.colNgayTra.ReadOnly = true;
            this.colNgayTra.DefaultCellStyle.Format = "dd/MM/yyyy";
            //
            // lblSummary
            //
            this.lblSummary.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSummary.AutoSize = true;
            this.lblSummary.Location = new System.Drawing.Point(378, 592);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(0, 19);
            this.lblSummary.TabIndex = 7;
            //
            // frmMuonTra
            //
            this.ClientSize = new System.Drawing.Size(1060, 620);
            this.Controls.Add(this.grpLapPhieu);
            this.Controls.Add(this.btnBorrow);
            this.Controls.Add(this.grpTraSach);
            this.Controls.Add(this.btnReturn);
            this.Controls.Add(this.lblRules);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.chkHienDaTra);
            this.Controls.Add(this.dgvPhieu);
            this.Controls.Add(this.lblSummary);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "frmMuonTra";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Mượn – trả sách";
            this.grpLapPhieu.ResumeLayout(false);
            this.grpLapPhieu.PerformLayout();
            this.grpTraSach.ResumeLayout(false);
            this.grpTraSach.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errors)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
