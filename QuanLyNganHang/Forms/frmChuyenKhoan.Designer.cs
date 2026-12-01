namespace QuanLyNganHang.Forms
{
    partial class frmChuyenKhoan
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblNguon;
        private System.Windows.Forms.ComboBox cboNguon;
        private System.Windows.Forms.Label lblChuNguon;
        private System.Windows.Forms.TextBox txtChuNguon;
        private System.Windows.Forms.Label lblSoDuNguon;
        private System.Windows.Forms.TextBox txtSoDuNguon;
        private System.Windows.Forms.Label lblDich;
        private System.Windows.Forms.TextBox txtDich;
        private System.Windows.Forms.Label lblNguoiNhan;
        private System.Windows.Forms.TextBox txtNguoiNhan;
        private System.Windows.Forms.Label lblSoTien;
        private System.Windows.Forms.NumericUpDown nudSoTien;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Button btnChuyen;
        private System.Windows.Forms.Button btnDong;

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
            this.lblNguon = new System.Windows.Forms.Label();
            this.cboNguon = new System.Windows.Forms.ComboBox();
            this.lblChuNguon = new System.Windows.Forms.Label();
            this.txtChuNguon = new System.Windows.Forms.TextBox();
            this.lblSoDuNguon = new System.Windows.Forms.Label();
            this.txtSoDuNguon = new System.Windows.Forms.TextBox();
            this.lblDich = new System.Windows.Forms.Label();
            this.txtDich = new System.Windows.Forms.TextBox();
            this.lblNguoiNhan = new System.Windows.Forms.Label();
            this.txtNguoiNhan = new System.Windows.Forms.TextBox();
            this.lblSoTien = new System.Windows.Forms.Label();
            this.nudSoTien = new System.Windows.Forms.NumericUpDown();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.btnChuyen = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoTien)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(0, 90, 158);
            this.pnlHeader.Controls.Add(this.lblTieuDe);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(540, 64);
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
            this.lblTieuDe.Text = "CHUYỂN KHOẢN";
            // 
            // lblNguon
            // 
            this.lblNguon.AutoSize = true;
            this.lblNguon.Location = new System.Drawing.Point(30, 98);
            this.lblNguon.Name = "lblNguon";
            this.lblNguon.Text = "TK nguồn:";
            // 
            // cboNguon
            // 
            this.cboNguon.FormattingEnabled = true;
            this.cboNguon.Location = new System.Drawing.Point(190, 95);
            this.cboNguon.MaxLength = 20;
            this.cboNguon.Name = "cboNguon";
            this.cboNguon.Size = new System.Drawing.Size(310, 25);
            this.cboNguon.TabIndex = 1;
            this.cboNguon.TextChanged += new System.EventHandler(this.cboNguon_TextChanged);
            // 
            // lblChuNguon
            // 
            this.lblChuNguon.AutoSize = true;
            this.lblChuNguon.Location = new System.Drawing.Point(30, 138);
            this.lblChuNguon.Name = "lblChuNguon";
            this.lblChuNguon.Text = "Chủ TK nguồn:";
            // 
            // txtChuNguon
            // 
            this.txtChuNguon.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtChuNguon.Location = new System.Drawing.Point(190, 135);
            this.txtChuNguon.Name = "txtChuNguon";
            this.txtChuNguon.ReadOnly = true;
            this.txtChuNguon.Size = new System.Drawing.Size(310, 25);
            this.txtChuNguon.TabStop = false;
            // 
            // lblSoDuNguon
            // 
            this.lblSoDuNguon.AutoSize = true;
            this.lblSoDuNguon.Location = new System.Drawing.Point(30, 178);
            this.lblSoDuNguon.Name = "lblSoDuNguon";
            this.lblSoDuNguon.Text = "Số dư khả dụng:";
            // 
            // txtSoDuNguon
            // 
            this.txtSoDuNguon.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtSoDuNguon.Location = new System.Drawing.Point(190, 175);
            this.txtSoDuNguon.Name = "txtSoDuNguon";
            this.txtSoDuNguon.ReadOnly = true;
            this.txtSoDuNguon.Size = new System.Drawing.Size(310, 25);
            this.txtSoDuNguon.TabStop = false;
            this.txtSoDuNguon.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblDich
            // 
            this.lblDich.AutoSize = true;
            this.lblDich.Location = new System.Drawing.Point(30, 228);
            this.lblDich.Name = "lblDich";
            this.lblDich.Text = "TK đích:";
            // 
            // txtDich
            // 
            this.txtDich.Location = new System.Drawing.Point(190, 225);
            this.txtDich.MaxLength = 20;
            this.txtDich.Name = "txtDich";
            this.txtDich.Size = new System.Drawing.Size(310, 25);
            this.txtDich.TabIndex = 2;
            this.txtDich.TextChanged += new System.EventHandler(this.txtDich_TextChanged);
            // 
            // lblNguoiNhan
            // 
            this.lblNguoiNhan.AutoSize = true;
            this.lblNguoiNhan.Location = new System.Drawing.Point(30, 268);
            this.lblNguoiNhan.Name = "lblNguoiNhan";
            this.lblNguoiNhan.Text = "Người nhận:";
            // 
            // txtNguoiNhan
            // 
            this.txtNguoiNhan.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtNguoiNhan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.txtNguoiNhan.Location = new System.Drawing.Point(190, 265);
            this.txtNguoiNhan.Name = "txtNguoiNhan";
            this.txtNguoiNhan.ReadOnly = true;
            this.txtNguoiNhan.Size = new System.Drawing.Size(310, 25);
            this.txtNguoiNhan.TabStop = false;
            // 
            // lblSoTien
            // 
            this.lblSoTien.AutoSize = true;
            this.lblSoTien.Location = new System.Drawing.Point(30, 318);
            this.lblSoTien.Name = "lblSoTien";
            this.lblSoTien.Text = "Số tiền (đ):";
            // 
            // nudSoTien
            // 
            this.nudSoTien.Increment = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudSoTien.Location = new System.Drawing.Point(190, 315);
            this.nudSoTien.Maximum = 1000000000000m;
            this.nudSoTien.Name = "nudSoTien";
            this.nudSoTien.Size = new System.Drawing.Size(310, 25);
            this.nudSoTien.TabIndex = 3;
            this.nudSoTien.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudSoTien.ThousandsSeparator = true;
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Location = new System.Drawing.Point(30, 358);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Text = "Nội dung / ghi chú:";
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Location = new System.Drawing.Point(190, 355);
            this.txtGhiChu.MaxLength = 200;
            this.txtGhiChu.Multiline = true;
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(310, 80);
            this.txtGhiChu.TabIndex = 4;
            // 
            // btnChuyen
            // 
            this.btnChuyen.BackColor = System.Drawing.Color.FromArgb(0, 90, 158);
            this.btnChuyen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChuyen.ForeColor = System.Drawing.Color.White;
            this.btnChuyen.Location = new System.Drawing.Point(190, 455);
            this.btnChuyen.Name = "btnChuyen";
            this.btnChuyen.Size = new System.Drawing.Size(150, 38);
            this.btnChuyen.TabIndex = 5;
            this.btnChuyen.Text = "Chuyển khoản";
            this.btnChuyen.UseVisualStyleBackColor = false;
            this.btnChuyen.Click += new System.EventHandler(this.btnChuyen_Click);
            // 
            // btnDong
            // 
            this.btnDong.Location = new System.Drawing.Point(360, 455);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(140, 38);
            this.btnDong.TabIndex = 6;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // frmChuyenKhoan
            // 
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(540, 520);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.btnChuyen);
            this.Controls.Add(this.txtGhiChu);
            this.Controls.Add(this.lblGhiChu);
            this.Controls.Add(this.nudSoTien);
            this.Controls.Add(this.lblSoTien);
            this.Controls.Add(this.txtNguoiNhan);
            this.Controls.Add(this.lblNguoiNhan);
            this.Controls.Add(this.txtDich);
            this.Controls.Add(this.lblDich);
            this.Controls.Add(this.txtSoDuNguon);
            this.Controls.Add(this.lblSoDuNguon);
            this.Controls.Add(this.txtChuNguon);
            this.Controls.Add(this.lblChuNguon);
            this.Controls.Add(this.cboNguon);
            this.Controls.Add(this.lblNguon);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "frmChuyenKhoan";
            this.Text = "Chuyển khoản";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoTien)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}