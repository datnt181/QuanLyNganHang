namespace QuanLyNganHang.QLKH_TKNH.Forms
{
    partial class frmQuanLyTKNH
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
            this.lblDanhSachKhachHang = new System.Windows.Forms.Label();
            this.btnQuayLai = new System.Windows.Forms.Button();
            this.dgvDanhSachTaiKhoan = new System.Windows.Forms.DataGridView();
            this.colMaKhachHang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenKhachHang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoTaiKhoan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoaiTaiKhoan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoDu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgayMo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnThemTKNH = new System.Windows.Forms.Button();
            this.btnMoKhoaTKNH = new System.Windows.Forms.Button();
            this.btnKhoaTKNH = new System.Windows.Forms.Button();
            this.btnSuaTKNH = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSachTaiKhoan)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblDanhSachKhachHang
            // 
            this.lblDanhSachKhachHang.AutoSize = true;
            this.lblDanhSachKhachHang.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblDanhSachKhachHang.Location = new System.Drawing.Point(376, 308);
            this.lblDanhSachKhachHang.Name = "lblDanhSachKhachHang";
            this.lblDanhSachKhachHang.Size = new System.Drawing.Size(306, 23);
            this.lblDanhSachKhachHang.TabIndex = 9;
            this.lblDanhSachKhachHang.Text = "DANH SÁCH TÀI KHOẢN NGÂN HÀNG";
            this.lblDanhSachKhachHang.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnQuayLai
            // 
            this.btnQuayLai.Location = new System.Drawing.Point(1, -2);
            this.btnQuayLai.Name = "btnQuayLai";
            this.btnQuayLai.Size = new System.Drawing.Size(75, 29);
            this.btnQuayLai.TabIndex = 8;
            this.btnQuayLai.Text = "Quay lại";
            this.btnQuayLai.UseVisualStyleBackColor = true;
            this.btnQuayLai.Click += new System.EventHandler(this.btnQuayLai_Click);
            // 
            // dgvDanhSachTaiKhoan
            // 
            this.dgvDanhSachTaiKhoan.AllowUserToAddRows = false;
            this.dgvDanhSachTaiKhoan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDanhSachTaiKhoan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDanhSachTaiKhoan.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaKhachHang,
            this.colTenKhachHang,
            this.colSoTaiKhoan,
            this.colLoaiTaiKhoan,
            this.colSoDu,
            this.colTrangThai,
            this.colNgayMo});
            this.dgvDanhSachTaiKhoan.Location = new System.Drawing.Point(-2, 339);
            this.dgvDanhSachTaiKhoan.MultiSelect = false;
            this.dgvDanhSachTaiKhoan.Name = "dgvDanhSachTaiKhoan";
            this.dgvDanhSachTaiKhoan.RowHeadersVisible = false;
            this.dgvDanhSachTaiKhoan.RowHeadersWidth = 51;
            this.dgvDanhSachTaiKhoan.RowTemplate.Height = 24;
            this.dgvDanhSachTaiKhoan.Size = new System.Drawing.Size(1081, 338);
            this.dgvDanhSachTaiKhoan.TabIndex = 7;
            // 
            // colMaKhachHang
            // 
            this.colMaKhachHang.HeaderText = "Mã Khách Hàng";
            this.colMaKhachHang.MinimumWidth = 6;
            this.colMaKhachHang.Name = "colMaKhachHang";
            // 
            // colTenKhachHang
            // 
            this.colTenKhachHang.HeaderText = "Tên Khách Hàng";
            this.colTenKhachHang.MinimumWidth = 6;
            this.colTenKhachHang.Name = "colTenKhachHang";
            // 
            // colSoTaiKhoan
            // 
            this.colSoTaiKhoan.HeaderText = "Số Tài Khoản";
            this.colSoTaiKhoan.MinimumWidth = 6;
            this.colSoTaiKhoan.Name = "colSoTaiKhoan";
            // 
            // colLoaiTaiKhoan
            // 
            this.colLoaiTaiKhoan.HeaderText = "Loại Tài Khoản";
            this.colLoaiTaiKhoan.MinimumWidth = 6;
            this.colLoaiTaiKhoan.Name = "colLoaiTaiKhoan";
            // 
            // colSoDu
            // 
            this.colSoDu.HeaderText = "Số Dư";
            this.colSoDu.MinimumWidth = 6;
            this.colSoDu.Name = "colSoDu";
            // 
            // colTrangThai
            // 
            this.colTrangThai.HeaderText = "Trạng Thái";
            this.colTrangThai.MinimumWidth = 6;
            this.colTrangThai.Name = "colTrangThai";
            // 
            // colNgayMo
            // 
            this.colNgayMo.HeaderText = "Ngày Mở";
            this.colNgayMo.MinimumWidth = 6;
            this.colNgayMo.Name = "colNgayMo";
            // 
            // btnThemTKNH
            // 
            this.btnThemTKNH.Location = new System.Drawing.Point(64, 48);
            this.btnThemTKNH.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnThemTKNH.Name = "btnThemTKNH";
            this.btnThemTKNH.Size = new System.Drawing.Size(180, 50);
            this.btnThemTKNH.TabIndex = 7;
            this.btnThemTKNH.Text = "Thêm Tài Khoản";
            this.btnThemTKNH.UseVisualStyleBackColor = true;
            this.btnThemTKNH.Click += new System.EventHandler(this.btnThemTKNH_Click);
            // 
            // btnMoKhoaTKNH
            // 
            this.btnMoKhoaTKNH.Location = new System.Drawing.Point(809, 48);
            this.btnMoKhoaTKNH.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnMoKhoaTKNH.Name = "btnMoKhoaTKNH";
            this.btnMoKhoaTKNH.Size = new System.Drawing.Size(180, 50);
            this.btnMoKhoaTKNH.TabIndex = 6;
            this.btnMoKhoaTKNH.Text = "Mở Khóa Tài Khoản";
            this.btnMoKhoaTKNH.UseVisualStyleBackColor = true;
            this.btnMoKhoaTKNH.Click += new System.EventHandler(this.btnMoKhoaTKNH_Click);
            // 
            // btnKhoaTKNH
            // 
            this.btnKhoaTKNH.Location = new System.Drawing.Point(568, 48);
            this.btnKhoaTKNH.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnKhoaTKNH.Name = "btnKhoaTKNH";
            this.btnKhoaTKNH.Size = new System.Drawing.Size(180, 50);
            this.btnKhoaTKNH.TabIndex = 5;
            this.btnKhoaTKNH.Text = "Khóa Tài Khoản";
            this.btnKhoaTKNH.UseVisualStyleBackColor = true;
            this.btnKhoaTKNH.Click += new System.EventHandler(this.btnKhoaTKNH_Click);
            // 
            // btnSuaTKNH
            // 
            this.btnSuaTKNH.Location = new System.Drawing.Point(318, 48);
            this.btnSuaTKNH.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSuaTKNH.Name = "btnSuaTKNH";
            this.btnSuaTKNH.Size = new System.Drawing.Size(180, 50);
            this.btnSuaTKNH.TabIndex = 4;
            this.btnSuaTKNH.Text = "Sửa Tài Khoản";
            this.btnSuaTKNH.UseVisualStyleBackColor = true;
            this.btnSuaTKNH.Click += new System.EventHandler(this.btnSuaTKNH_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnThemTKNH);
            this.panel1.Controls.Add(this.btnSuaTKNH);
            this.panel1.Controls.Add(this.btnKhoaTKNH);
            this.panel1.Controls.Add(this.btnMoKhoaTKNH);
            this.panel1.Location = new System.Drawing.Point(8, 126);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1074, 178);
            this.panel1.TabIndex = 10;
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 28.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblTieuDe.Location = new System.Drawing.Point(3, -2);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(1093, 125);
            this.lblTieuDe.TabIndex = 5;
            this.lblTieuDe.Text = "QUẢN LÝ TÀI KHOẢN NGÂN HÀNG";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmQuanLyTKNH
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1082, 816);
            this.Controls.Add(this.lblDanhSachKhachHang);
            this.Controls.Add(this.btnQuayLai);
            this.Controls.Add(this.dgvDanhSachTaiKhoan);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmQuanLyTKNH";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSachTaiKhoan)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblDanhSachKhachHang;
        private System.Windows.Forms.Button btnQuayLai;
        private System.Windows.Forms.DataGridView dgvDanhSachTaiKhoan;
        private System.Windows.Forms.Button btnThemTKNH;
        private System.Windows.Forms.Button btnMoKhoaTKNH;
        private System.Windows.Forms.Button btnKhoaTKNH;
        private System.Windows.Forms.Button btnSuaTKNH;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaKhachHang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenKhachHang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoTaiKhoan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoaiTaiKhoan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoDu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgayMo;
    }
}
