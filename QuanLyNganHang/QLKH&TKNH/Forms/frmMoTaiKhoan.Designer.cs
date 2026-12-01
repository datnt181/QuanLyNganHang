namespace QuanLyNganHang.QLKH_TKNH.Forms
{
    partial class frmMoTaiKhoan
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cboKhachHangg = new System.Windows.Forms.ComboBox();
            this.cboLoaiTaiKhoan = new System.Windows.Forms.ComboBox();
            this.btLuu = new System.Windows.Forms.Button();
            this.btnHuyy = new System.Windows.Forms.Button();
            this.txtDu = new System.Windows.Forms.TextBox();
            this.lblSoTaiKhoan = new System.Windows.Forms.Label();
            this.txtSoTaiKhoan = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label1.Location = new System.Drawing.Point(73, 67);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(103, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Khách Hàng";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label2.Location = new System.Drawing.Point(73, 147);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(120, 23);
            this.label2.TabIndex = 1;
            this.label2.Text = "Loại Tài Khoản";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label3.Location = new System.Drawing.Point(73, 271);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(126, 23);
            this.label3.TabIndex = 2;
            this.label3.Text = "Số Dư Ban Đầu";
            // 
            // cboKhachHangg
            // 
            this.cboKhachHangg.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.cboKhachHangg.FormattingEnabled = true;
            this.cboKhachHangg.Location = new System.Drawing.Point(265, 69);
            this.cboKhachHangg.Name = "cboKhachHangg";
            this.cboKhachHangg.Size = new System.Drawing.Size(215, 31);
            this.cboKhachHangg.TabIndex = 3;
            // 
            // cboLoaiTaiKhoan
            // 
            this.cboLoaiTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.cboLoaiTaiKhoan.FormattingEnabled = true;
            this.cboLoaiTaiKhoan.Location = new System.Drawing.Point(265, 147);
            this.cboLoaiTaiKhoan.Name = "cboLoaiTaiKhoan";
            this.cboLoaiTaiKhoan.Size = new System.Drawing.Size(189, 31);
            this.cboLoaiTaiKhoan.TabIndex = 4;
            // 
            // btLuu
            // 
            this.btLuu.Location = new System.Drawing.Point(124, 337);
            this.btLuu.Name = "btLuu";
            this.btLuu.Size = new System.Drawing.Size(75, 23);
            this.btLuu.TabIndex = 5;
            this.btLuu.Text = "Lưu";
            this.btLuu.UseVisualStyleBackColor = true;
            this.btLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnHuyy
            // 
            this.btnHuyy.Location = new System.Drawing.Point(311, 337);
            this.btnHuyy.Name = "btnHuyy";
            this.btnHuyy.Size = new System.Drawing.Size(75, 23);
            this.btnHuyy.TabIndex = 8;
            this.btnHuyy.Text = "Hủy";
            this.btnHuyy.UseVisualStyleBackColor = true;
            this.btnHuyy.Click += new System.EventHandler(this.btnHuyy_Click);
            // 
            // txtDu
            // 
            this.txtDu.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtDu.Location = new System.Drawing.Point(265, 273);
            this.txtDu.Name = "txtDu";
            this.txtDu.Size = new System.Drawing.Size(189, 30);
            this.txtDu.TabIndex = 9;
            // 
            // lblSoTaiKhoan
            // 
            this.lblSoTaiKhoan.AutoSize = true;
            this.lblSoTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblSoTaiKhoan.Location = new System.Drawing.Point(77, 213);
            this.lblSoTaiKhoan.Name = "lblSoTaiKhoan";
            this.lblSoTaiKhoan.Size = new System.Drawing.Size(108, 23);
            this.lblSoTaiKhoan.TabIndex = 10;
            this.lblSoTaiKhoan.Text = "Số Tài Khoản";
            // 
            // txtSoTaiKhoan
            // 
            this.txtSoTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtSoTaiKhoan.Location = new System.Drawing.Point(265, 213);
            this.txtSoTaiKhoan.Name = "txtSoTaiKhoan";
            this.txtSoTaiKhoan.Size = new System.Drawing.Size(189, 30);
            this.txtSoTaiKhoan.TabIndex = 11;
            // 
            // frmMoTaiKhoan
            // 
            this.ClientSize = new System.Drawing.Size(516, 415);
            this.Controls.Add(this.txtSoTaiKhoan);
            this.Controls.Add(this.lblSoTaiKhoan);
            this.Controls.Add(this.txtDu);
            this.Controls.Add(this.btnHuyy);
            this.Controls.Add(this.btLuu);
            this.Controls.Add(this.cboLoaiTaiKhoan);
            this.Controls.Add(this.cboKhachHangg);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "frmMoTaiKhoan";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblLoaiTaiKhoan;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Label lblMaKH;
        private System.Windows.Forms.ComboBox cboKhachHang;
        private System.Windows.Forms.TextBox txtSoDu;
        private System.Windows.Forms.ComboBox cboLoaiTaiKoan;
        private System.Windows.Forms.Label lblSoDu;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cboKhachHangg;
        private System.Windows.Forms.ComboBox cboLoaiTaiKhoan;
        private System.Windows.Forms.Button btLuu;
        private System.Windows.Forms.Button btnHuyy;
        private System.Windows.Forms.TextBox txtDu;
        private System.Windows.Forms.Label lblSoTaiKhoan;
        private System.Windows.Forms.TextBox txtSoTaiKhoan;
    }
}