namespace QuanLyNganHang.Forms
{
    partial class frmRutTien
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
        private System.Windows.Forms.Button btnRut;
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
            this.btnRut = new System.Windows.Forms.Button();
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
            this.lblTieuDe.Text = "RÚT TIỀN TỪ TÀI KHOẢN";
            // 
            // lblSoTK
            // 
            this.lblSoTK.AutoSize = true;
            this.lblSoTK.Location = new System.Drawing.Point(30, 98);
            this.lblSoTK.Name = "lblSoTK";
            this.lblSoTK.Text = "Số tài khoản:";
            // 
            // cboSoTK
            // 
            this.cboSoTK.FormattingEnabled = true;
            this.cboSoTK.Location = new System.Drawing.Point(180, 95);
            this.cboSoTK.MaxLength = 20;
            this.cboSoTK.Name = "cboSoTK";
            this.cboSoTK.Size = new System.Drawing.Size(300, 25);
            this.cboSoTK.TabIndex = 1;
            this.cboSoTK.TextChanged += new System.EventHandler(this.cboSoTK_TextChanged);
            // 
            // lblChuTK
            // 
            this.lblChuTK.AutoSize = true;
            this.lblChuTK.Location = new System.Drawing.Point(30, 138);
            this.lblChuTK.Name = "lblChuTK";
            this.lblChuTK.Text = "Chủ tài khoản:";
            // 
            // txtChuTK
            // 
            this.txtChuTK.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtChuTK.Location = new System.Drawing.Point(180, 135);
            this.txtChuTK.Name = "txtChuTK";
            this.txtChuTK.ReadOnly = true;
            this.txtChuTK.Size = new System.Drawing.Size(300, 25);
            this.txtChuTK.TabStop = false;
            // 
            // lblSoDu
            // 
            this.lblSoDu.AutoSize = true;
            this.lblSoDu.Location = new System.Drawing.Point(30, 178);
            this.lblSoDu.Name = "lblSoDu";
            this.lblSoDu.Text = "Số dư hiện tại:";
            // 
            // txtSoDu
            // 
            this.txtSoDu.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtSoDu.Location = new System.Drawing.Point(180, 175);
            this.txtSoDu.Name = "txtSoDu";
            this.txtSoDu.ReadOnly = true;
            this.txtSoDu.Size = new System.Drawing.Size(300, 25);
            this.txtSoDu.TabStop = false;
            this.txtSoDu.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblSoTien
            // 
            this.lblSoTien.AutoSize = true;
            this.lblSoTien.Location = new System.Drawing.Point(30, 218);
            this.lblSoTien.Name = "lblSoTien";
            this.lblSoTien.Text = "Số tiền rút (đ):";
            // 
            // nudSoTien
            // 
            this.nudSoTien.Increment = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudSoTien.Location = new System.Drawing.Point(180, 215);
            this.nudSoTien.Maximum = 1000000000000m;
            this.nudSoTien.Name = "nudSoTien";
            this.nudSoTien.Size = new System.Drawing.Size(300, 25);
            this.nudSoTien.TabIndex = 2;
            this.nudSoTien.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudSoTien.ThousandsSeparator = true;
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Location = new System.Drawing.Point(30, 258);
            this.lblGhiChu.Name = "lblGhiChu";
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
            // btnRut
            // 
            this.btnRut.BackColor = System.Drawing.Color.FromArgb(0, 90, 158);
            this.btnRut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRut.ForeColor = System.Drawing.Color.White;
            this.btnRut.Location = new System.Drawing.Point(180, 355);
            this.btnRut.Name = "btnRut";
            this.btnRut.Size = new System.Drawing.Size(140, 38);
            this.btnRut.TabIndex = 4;
            this.btnRut.Text = "Rút tiền";
            this.btnRut.UseVisualStyleBackColor = false;
            this.btnRut.Click += new System.EventHandler(this.btnRut_Click);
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
            // frmRutTien
            // 
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(520, 420);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.btnRut);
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
            this.Name = "frmRutTien";
            this.Text = "Rút tiền";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoTien)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}