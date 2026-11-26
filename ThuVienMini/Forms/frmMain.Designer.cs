namespace ThuVienMini.Forms
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem mnuHeThong;
        private System.Windows.Forms.ToolStripMenuItem mnuDangXuat;
        private System.Windows.Forms.ToolStripMenuItem mnuThoat;
        private System.Windows.Forms.ToolStripMenuItem mnuDanhMuc;
        private System.Windows.Forms.ToolStripMenuItem mnuDauSach;
        private System.Windows.Forms.ToolStripMenuItem mnuNghiepVu;
        private System.Windows.Forms.ToolStripMenuItem mnuMuonTra;
        private System.Windows.Forms.ToolStripMenuItem mnuBaoCao;
        private System.Windows.Forms.ToolStripMenuItem mnuQuaHan;
        private System.Windows.Forms.ToolStripMenuItem mnuCuaSo;
        private System.Windows.Forms.ToolStripMenuItem mnuCascade;
        private System.Windows.Forms.ToolStripMenuItem mnuTileH;
        private System.Windows.Forms.ToolStripMenuItem mnuTileV;
        private System.Windows.Forms.ToolStripMenuItem mnuTroGiup;
        private System.Windows.Forms.ToolStripMenuItem mnuGioiThieu;
        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.ToolStripButton tbnDauSach;
        private System.Windows.Forms.ToolStripButton tbnMuonTra;
        private System.Windows.Forms.ToolStripButton tbnBaoCao;
        private System.Windows.Forms.ToolStripButton tbnGioiThieu;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblUser;
        private System.Windows.Forms.ToolStripStatusLabel lblForm;
        private System.Windows.Forms.ToolStripStatusLabel lblCount;
        private System.Windows.Forms.ToolStripStatusLabel lblSpring;
        private System.Windows.Forms.ToolStripStatusLabel lblDb;
        private System.Windows.Forms.ToolStripStatusLabel lblClock;
        private System.Windows.Forms.Timer clock;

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
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.mnuHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDangXuat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThoat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDanhMuc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDauSach = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNghiepVu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMuonTra = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBaoCao = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQuaHan = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCuaSo = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCascade = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTileH = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTileV = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTroGiup = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGioiThieu = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip = new System.Windows.Forms.ToolStrip();
            this.tbnDauSach = new System.Windows.Forms.ToolStripButton();
            this.tbnMuonTra = new System.Windows.Forms.ToolStripButton();
            this.tbnBaoCao = new System.Windows.Forms.ToolStripButton();
            this.tbnGioiThieu = new System.Windows.Forms.ToolStripButton();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblUser = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblForm = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblSpring = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblDb = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblClock = new System.Windows.Forms.ToolStripStatusLabel();
            this.clock = new System.Windows.Forms.Timer(this.components);
            this.aaaaaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip.SuspendLayout();
            this.toolStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHeThong,
            this.mnuDanhMuc,
            this.mnuNghiepVu,
            this.mnuBaoCao,
            this.mnuCuaSo,
            this.mnuTroGiup});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.MdiWindowListItem = this.mnuCuaSo;
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(1200, 24);
            this.menuStrip.TabIndex = 0;
            // 
            // mnuHeThong
            // 
            this.mnuHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDangXuat,
            this.mnuThoat});
            this.mnuHeThong.Name = "mnuHeThong";
            this.mnuHeThong.Size = new System.Drawing.Size(69, 20);
            this.mnuHeThong.Text = "&Hệ thống";
            // 
            // mnuDangXuat
            // 
            this.mnuDangXuat.Name = "mnuDangXuat";
            this.mnuDangXuat.Size = new System.Drawing.Size(148, 22);
            this.mnuDangXuat.Text = "Đăng &xuất";
            this.mnuDangXuat.Click += new System.EventHandler(this.mnuDangXuat_Click);
            // 
            // mnuThoat
            // 
            this.mnuThoat.Name = "mnuThoat";
            this.mnuThoat.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Q)));
            this.mnuThoat.Size = new System.Drawing.Size(148, 22);
            this.mnuThoat.Text = "&Thoát";
            this.mnuThoat.Click += new System.EventHandler(this.mnuThoat_Click);
            // 
            // mnuDanhMuc
            // 
            this.mnuDanhMuc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDauSach});
            this.mnuDanhMuc.Name = "mnuDanhMuc";
            this.mnuDanhMuc.Size = new System.Drawing.Size(74, 20);
            this.mnuDanhMuc.Text = "&Danh mục";
            // 
            // mnuDauSach
            // 
            this.mnuDauSach.Name = "mnuDauSach";
            this.mnuDauSach.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D1)));
            this.mnuDauSach.Size = new System.Drawing.Size(162, 22);
            this.mnuDauSach.Text = "&Đầu sách";
            this.mnuDauSach.Click += new System.EventHandler(this.mnuDauSach_Click);
            // 
            // mnuNghiepVu
            // 
            this.mnuNghiepVu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuMuonTra});
            this.mnuNghiepVu.Name = "mnuNghiepVu";
            this.mnuNghiepVu.Size = new System.Drawing.Size(74, 20);
            this.mnuNghiepVu.Text = "&Nghiệp vụ";
            // 
            // mnuMuonTra
            // 
            this.mnuMuonTra.Name = "mnuMuonTra";
            this.mnuMuonTra.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D2)));
            this.mnuMuonTra.Size = new System.Drawing.Size(172, 22);
            this.mnuMuonTra.Text = "&Mượn – trả";
            this.mnuMuonTra.Click += new System.EventHandler(this.mnuMuonTra_Click);
            // 
            // mnuBaoCao
            // 
            this.mnuBaoCao.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuQuaHan});
            this.mnuBaoCao.Name = "mnuBaoCao";
            this.mnuBaoCao.Size = new System.Drawing.Size(61, 20);
            this.mnuBaoCao.Text = "&Báo cáo";
            // 
            // mnuQuaHan
            // 
            this.mnuQuaHan.Name = "mnuQuaHan";
            this.mnuQuaHan.Size = new System.Drawing.Size(150, 22);
            this.mnuQuaHan.Text = "Phiếu &quá hạn";
            this.mnuQuaHan.Click += new System.EventHandler(this.mnuQuaHan_Click);
            // 
            // mnuCuaSo
            // 
            this.mnuCuaSo.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuCascade,
            this.mnuTileH,
            this.mnuTileV});
            this.mnuCuaSo.Name = "mnuCuaSo";
            this.mnuCuaSo.Size = new System.Drawing.Size(55, 20);
            this.mnuCuaSo.Text = "&Cửa sổ";
            // 
            // mnuCascade
            // 
            this.mnuCascade.Name = "mnuCascade";
            this.mnuCascade.Size = new System.Drawing.Size(219, 22);
            this.mnuCascade.Text = "&Xếp tầng (Cascade)";
            this.mnuCascade.Click += new System.EventHandler(this.mnuCascade_Click);
            // 
            // mnuTileH
            // 
            this.mnuTileH.Name = "mnuTileH";
            this.mnuTileH.Size = new System.Drawing.Size(219, 22);
            this.mnuTileH.Text = "Xếp &ngang (Tile Horizontal)";
            this.mnuTileH.Click += new System.EventHandler(this.mnuTileH_Click);
            // 
            // mnuTileV
            // 
            this.mnuTileV.Name = "mnuTileV";
            this.mnuTileV.Size = new System.Drawing.Size(219, 22);
            this.mnuTileV.Text = "Xếp &dọc (Tile Vertical)";
            this.mnuTileV.Click += new System.EventHandler(this.mnuTileV_Click);
            // 
            // mnuTroGiup
            // 
            this.mnuTroGiup.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuGioiThieu,
            this.aaaaaToolStripMenuItem});
            this.mnuTroGiup.Name = "mnuTroGiup";
            this.mnuTroGiup.Size = new System.Drawing.Size(63, 20);
            this.mnuTroGiup.Text = "&Trợ giúp";
            // 
            // mnuGioiThieu
            // 
            this.mnuGioiThieu.Name = "mnuGioiThieu";
            this.mnuGioiThieu.Size = new System.Drawing.Size(180, 22);
            this.mnuGioiThieu.Text = "&Giới thiệu";
            this.mnuGioiThieu.Click += new System.EventHandler(this.mnuGioiThieu_Click);
            // 
            // toolStrip
            // 
            this.toolStrip.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tbnDauSach,
            this.tbnMuonTra,
            this.tbnBaoCao,
            this.tbnGioiThieu});
            this.toolStrip.Location = new System.Drawing.Point(0, 24);
            this.toolStrip.Name = "toolStrip";
            this.toolStrip.Size = new System.Drawing.Size(1200, 25);
            this.toolStrip.TabIndex = 1;
            // 
            // tbnDauSach
            // 
            this.tbnDauSach.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tbnDauSach.Name = "tbnDauSach";
            this.tbnDauSach.Size = new System.Drawing.Size(59, 22);
            this.tbnDauSach.Text = "Đầu sách";
            this.tbnDauSach.Click += new System.EventHandler(this.mnuDauSach_Click);
            // 
            // tbnMuonTra
            // 
            this.tbnMuonTra.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tbnMuonTra.Name = "tbnMuonTra";
            this.tbnMuonTra.Size = new System.Drawing.Size(69, 22);
            this.tbnMuonTra.Text = "Mượn – trả";
            this.tbnMuonTra.Click += new System.EventHandler(this.mnuMuonTra_Click);
            // 
            // tbnBaoCao
            // 
            this.tbnBaoCao.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tbnBaoCao.Name = "tbnBaoCao";
            this.tbnBaoCao.Size = new System.Drawing.Size(99, 22);
            this.tbnBaoCao.Text = "Báo cáo quá hạn";
            this.tbnBaoCao.Click += new System.EventHandler(this.mnuQuaHan_Click);
            // 
            // tbnGioiThieu
            // 
            this.tbnGioiThieu.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tbnGioiThieu.Name = "tbnGioiThieu";
            this.tbnGioiThieu.Size = new System.Drawing.Size(62, 22);
            this.tbnGioiThieu.Text = "Giới thiệu";
            this.tbnGioiThieu.Click += new System.EventHandler(this.mnuGioiThieu_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblUser,
            this.lblForm,
            this.lblCount,
            this.lblSpring,
            this.lblDb,
            this.lblClock});
            this.statusStrip.Location = new System.Drawing.Point(0, 646);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1200, 24);
            this.statusStrip.TabIndex = 2;
            // 
            // lblUser
            // 
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(71, 19);
            this.lblUser.Text = "Người dùng";
            // 
            // lblForm
            // 
            this.lblForm.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.lblForm.Name = "lblForm";
            this.lblForm.Size = new System.Drawing.Size(57, 19);
            this.lblForm.Text = "Form: —";
            // 
            // lblCount
            // 
            this.lblCount.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(86, 19);
            this.lblCount.Text = "Số đầu sách: 0";
            // 
            // lblSpring
            // 
            this.lblSpring.Name = "lblSpring";
            this.lblSpring.Size = new System.Drawing.Size(893, 19);
            this.lblSpring.Spring = true;
            // 
            // lblDb
            // 
            this.lblDb.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.lblDb.Name = "lblDb";
            this.lblDb.Size = new System.Drawing.Size(39, 19);
            this.lblDb.Text = "CSDL";
            // 
            // lblClock
            // 
            this.lblClock.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.lblClock.Name = "lblClock";
            this.lblClock.Size = new System.Drawing.Size(39, 19);
            this.lblClock.Text = "clock";
            // 
            // clock
            // 
            this.clock.Interval = 1000;
            this.clock.Tick += new System.EventHandler(this.clock_Tick);
            // 
            // aaaaaToolStripMenuItem
            // 
            this.aaaaaToolStripMenuItem.Name = "aaaaaToolStripMenuItem";
            this.aaaaaToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.aaaaaToolStripMenuItem.Text = "aaaaa";
            this.aaaaaToolStripMenuItem.Click += new System.EventHandler(this.aaaaaToolStripMenuItem_Click);
            // 
            // frmMain
            // 
            this.ClientSize = new System.Drawing.Size(1200, 670);
            this.Controls.Add(this.toolStrip);
            this.Controls.Add(this.menuStrip);
            this.Controls.Add(this.statusStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip;
            this.MinimumSize = new System.Drawing.Size(1000, 680);
            this.Name = "frmMain";
            this.Text = "Thư viện mini — Mượn trả sách";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.ToolStripMenuItem aaaaaToolStripMenuItem;
    }
}
