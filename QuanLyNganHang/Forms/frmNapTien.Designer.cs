namespace QuanLyNganHang.Forms
{
    partial class frmNapTien
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblSoTK;
        private System.Windows.Forms.ComboBox cboSoTK;
        private System.Windows.Forms.Label lblChuTK;
        private System.Windows.Forms.TextBox txtChuTK;
        private System.Windows.Forms.Label lblSoDu;
        private System.Windows.Forms.TextBox txtSoDu;
        private System.Windows.Forms.Label lblSoTien;
        private System.Windows.Forms.NumericUpDown nudSoTien;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Button btnNap;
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
            this.lblSoTK = new System.Windows.Forms.Label();
            this.cboSoTK = new System.Windows.Forms.ComboBox();
            this.lblChuTK = new System.Windows.Forms.Label();
            this.txtChuTK = new System.Windows.Forms.TextBox();
            this.lblSoDu = new System.Windows.Forms.Label();
            this.txtSoDu = new System.Windows.Forms.TextBox();
            this.lblSoTien = new System.Windows.Forms.Label();
            this.nudSoTien = new System.Windows.Forms.NumericUpDown();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.btnNap = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoTien)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(90)))), ((int)(((byte)(158)))));
            this.pnlHeader.Controls.Add(this.lblTieuDe);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(520, 64);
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
            this.lblTieuDe.Size = new System.Drawing.Size(349, 31);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "NẠP TIỀN VÀO TÀI KHOẢN";
            // 
            // lblSoTK
            // 
            this.lblSoTK.AutoSize = true;
            this.lblSoTK.Location = new System.Drawing.Point(30, 98);
            this.lblSoTK.Name = "lblSoTK";
            this.lblSoTK.Size = new System.Drawing.Size(109, 23);
            this.lblSoTK.TabIndex = 12;
            this.lblSoTK.Text = "Số tài khoản:";
            // 
            // cboSoTK
            // 
            this.cboSoTK.FormattingEnabled = true;
            this.cboSoTK.Location = new System.Drawing.Point(180, 95);
            this.cboSoTK.MaxLength = 20;
            this.cboSoTK.Name = "cboSoTK";
            this.cboSoTK.Size = new System.Drawing.Size(300, 31);
            this.cboSoTK.TabIndex = 1;
            this.cboSoTK.TextChanged += new System.EventHandler(this.cboSoTK_TextChanged);
            // 
            // lblChuTK
            // 
            this.lblChuTK.AutoSize = true;
            this.lblChuTK.Location = new System.Drawing.Point(30, 138);
            this.lblChuTK.Name = "lblChuTK";
            this.lblChuTK.Size = new System.Drawing.Size(121, 23);
            this.lblChuTK.TabIndex = 11;
            this.lblChuTK.Text = "Chủ tài khoản:";
            // 
            // txtChuTK
            // 
            this.txtChuTK.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtChuTK.Location = new System.Drawing.Point(180, 135);
            this.txtChuTK.Name = "txtChuTK";
            this.txtChuTK.ReadOnly = true;
            this.txtChuTK.Size = new System.Drawing.Size(300, 30);
            this.txtChuTK.TabIndex = 10;
            this.txtChuTK.TabStop = false;
            // 
            // lblSoDu
            // 
            this.lblSoDu.AutoSize = true;
            this.lblSoDu.Location = new System.Drawing.Point(30, 178);
            this.lblSoDu.Name = "lblSoDu";
            this.lblSoDu.Size = new System.Drawing.Size(120, 23);
            this.lblSoDu.TabIndex = 9;
            this.lblSoDu.Text = "Số dư hiện tại:";
            // 
            // txtSoDu
            // 
            this.txtSoDu.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtSoDu.Location = new System.Drawing.Point(180, 175);
            this.txtSoDu.Name = "txtSoDu";
            this.txtSoDu.ReadOnly = true;
            this.txtSoDu.Size = new System.Drawing.Size(300, 30);
            this.txtSoDu.TabIndex = 8;
            this.txtSoDu.TabStop = false;
            this.txtSoDu.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblSoTien
            // 
            this.lblSoTien.AutoSize = true;
            this.lblSoTien.Location = new System.Drawing.Point(30, 218);
            this.lblSoTien.Name = "lblSoTien";
            this.lblSoTien.Size = new System.Drawing.Size(126, 23);
            this.lblSoTien.TabIndex = 7;
            this.lblSoTien.Text = "Số tiền nạp (đ):";
            // 
            // nudSoTien
            // 
            this.nudSoTien.Increment = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudSoTien.Location = new System.Drawing.Point(180, 215);
            this.nudSoTien.Maximum = new decimal(new int[] {
            -727379968,
            232,
            0,
            0});
            this.nudSoTien.Name = "nudSoTien";
            this.nudSoTien.Size = new System.Drawing.Size(300, 30);
            this.nudSoTien.TabIndex = 2;
            this.nudSoTien.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudSoTien.ThousandsSeparator = true;
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Location = new System.Drawing.Point(30, 258);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(73, 23);
            this.lblGhiChu.TabIndex = 6;
            this.lblGhiChu.Text = "Ghi chú:";
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Location = new System.Drawing.Point(180, 255);
            this.txtGhiChu.MaxLength = 255;
            this.txtGhiChu.Multiline = true;
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(300, 80);
            this.txtGhiChu.TabIndex = 3;
            // 
            // btnNap
            // 
            this.btnNap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(90)))), ((int)(((byte)(158)))));
            this.btnNap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNap.ForeColor = System.Drawing.Color.White;
            this.btnNap.Location = new System.Drawing.Point(180, 355);
            this.btnNap.Name = "btnNap";
            this.btnNap.Size = new System.Drawing.Size(140, 38);
            this.btnNap.TabIndex = 4;
            this.btnNap.Text = "Nạp tiền";
            this.btnNap.UseVisualStyleBackColor = false;
            this.btnNap.Click += new System.EventHandler(this.btnNap_Click);
            // 
            // btnDong
            // 
            this.btnDong.Location = new System.Drawing.Point(340, 355);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(140, 38);
            this.btnDong.TabIndex = 5;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // frmNapTien
            // 
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(520, 420);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.btnNap);
            this.Controls.Add(this.txtGhiChu);
            this.Controls.Add(this.lblGhiChu);
            this.Controls.Add(this.nudSoTien);
            this.Controls.Add(this.lblSoTien);
            this.Controls.Add(this.txtSoDu);
            this.Controls.Add(this.lblSoDu);
            this.Controls.Add(this.txtChuTK);
            this.Controls.Add(this.lblChuTK);
            this.Controls.Add(this.cboSoTK);
            this.Controls.Add(this.lblSoTK);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "frmNapTien";
            this.Text = "Nạp tiền";
            this.Load += new System.EventHandler(this.frmNapTien_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoTien)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}