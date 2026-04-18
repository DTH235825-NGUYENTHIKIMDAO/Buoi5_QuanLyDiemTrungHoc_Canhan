namespace QuanLyDiemTrungHoc.Forms
{
    partial class frmMain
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
            components = new System.ComponentModel.Container();
            menuHeThong = new ToolStripMenuItem();
            menuDangNhap = new ToolStripMenuItem();
            mnuDangXuat = new ToolStripMenuItem();
            menuDoiMatKhau = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            mnuQuanLy = new ToolStripMenuItem();
            tổChứcTrườngHọcToolStripMenuItem = new ToolStripMenuItem();
            menuNamHoc = new ToolStripMenuItem();
            menuKhoi = new ToolStripMenuItem();
            mnuLop = new ToolStripMenuItem();
            menuMonHoc = new ToolStripMenuItem();
            menuLoaiDiem = new ToolStripMenuItem();
            hồSơNhânSựToolStripMenuItem = new ToolStripMenuItem();
            mnuGiaoVien = new ToolStripMenuItem();
            mnuHocSinh = new ToolStripMenuItem();
            phânCôngCôngTácToolStripMenuItem = new ToolStripMenuItem();
            menyPhanCong = new ToolStripMenuItem();
            mnuNghiepVu = new ToolStripMenuItem();
            menuSoDiem = new ToolStripMenuItem();
            menuKetQuaHocTap = new ToolStripMenuItem();
            menuThongKe = new ToolStripMenuItem();
            menuThongKeDiemLop = new ToolStripMenuItem();
            menuInPhieu = new ToolStripMenuItem();
            menuStrip1 = new MenuStrip();
            statusStrip1 = new StatusStrip();
            lblNguoiDung = new ToolStripStatusLabel();
            lblQuyen = new ToolStripStatusLabel();
            lblSpring = new ToolStripStatusLabel();
            lblNamHoc = new ToolStripStatusLabel();
            lblThoiGian = new ToolStripStatusLabel();
            pnlContent = new Panel();
            timer1 = new System.Windows.Forms.Timer(components);
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuHeThong
            // 
            menuHeThong.DropDownItems.AddRange(new ToolStripItem[] { menuDangNhap, mnuDangXuat, menuDoiMatKhau, mnuThoat });
            menuHeThong.Name = "menuHeThong";
            menuHeThong.Size = new Size(85, 24);
            menuHeThong.Text = "Hệ thống";
            // 
            // menuDangNhap
            // 
            menuDangNhap.Name = "menuDangNhap";
            menuDangNhap.Size = new Size(224, 26);
            menuDangNhap.Text = "Đăng nhập";
            // 
            // mnuDangXuat
            // 
            mnuDangXuat.Name = "mnuDangXuat";
            mnuDangXuat.Size = new Size(224, 26);
            mnuDangXuat.Text = "Đăng xuất";
            mnuDangXuat.Click += mnuDangXuat_Click;
            // 
            // menuDoiMatKhau
            // 
            menuDoiMatKhau.Name = "menuDoiMatKhau";
            menuDoiMatKhau.Size = new Size(224, 26);
            menuDoiMatKhau.Text = "Đổi mật khẩu";
            // 
            // mnuThoat
            // 
            mnuThoat.Name = "mnuThoat";
            mnuThoat.Size = new Size(224, 26);
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click;
            // 
            // mnuQuanLy
            // 
            mnuQuanLy.DropDownItems.AddRange(new ToolStripItem[] { tổChứcTrườngHọcToolStripMenuItem, hồSơNhânSựToolStripMenuItem, phânCôngCôngTácToolStripMenuItem });
            mnuQuanLy.Name = "mnuQuanLy";
            mnuQuanLy.Size = new Size(73, 24);
            mnuQuanLy.Text = "Quản lý";
            // 
            // tổChứcTrườngHọcToolStripMenuItem
            // 
            tổChứcTrườngHọcToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuNamHoc, menuKhoi, mnuLop, menuMonHoc, menuLoaiDiem });
            tổChứcTrườngHọcToolStripMenuItem.Name = "tổChứcTrườngHọcToolStripMenuItem";
            tổChứcTrườngHọcToolStripMenuItem.Size = new Size(224, 26);
            tổChứcTrườngHọcToolStripMenuItem.Text = "Tổ chức trường học";
            // 
            // menuNamHoc
            // 
            menuNamHoc.Name = "menuNamHoc";
            menuNamHoc.Size = new Size(224, 26);
            menuNamHoc.Text = "Năm học";
            // 
            // menuKhoi
            // 
            menuKhoi.Name = "menuKhoi";
            menuKhoi.Size = new Size(224, 26);
            menuKhoi.Text = "Khối";
            // 
            // mnuLop
            // 
            mnuLop.Name = "mnuLop";
            mnuLop.Size = new Size(224, 26);
            mnuLop.Text = "Lớp";
            mnuLop.Click += mnuLop_Click;
            // 
            // menuMonHoc
            // 
            menuMonHoc.Name = "menuMonHoc";
            menuMonHoc.Size = new Size(224, 26);
            menuMonHoc.Text = "Môn Học";
            // 
            // menuLoaiDiem
            // 
            menuLoaiDiem.Name = "menuLoaiDiem";
            menuLoaiDiem.Size = new Size(224, 26);
            menuLoaiDiem.Text = "Loại điểm";
            // 
            // hồSơNhânSựToolStripMenuItem
            // 
            hồSơNhânSựToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuGiaoVien, mnuHocSinh });
            hồSơNhânSựToolStripMenuItem.Name = "hồSơNhânSựToolStripMenuItem";
            hồSơNhânSựToolStripMenuItem.Size = new Size(224, 26);
            hồSơNhânSựToolStripMenuItem.Text = "Hồ sơ nhân sự";
            // 
            // mnuGiaoVien
            // 
            mnuGiaoVien.Name = "mnuGiaoVien";
            mnuGiaoVien.Size = new Size(154, 26);
            mnuGiaoVien.Text = "Giáo viên";
            mnuGiaoVien.Click += mnuGiaoVien_Click;
            // 
            // mnuHocSinh
            // 
            mnuHocSinh.Name = "mnuHocSinh";
            mnuHocSinh.Size = new Size(154, 26);
            mnuHocSinh.Text = "Học sinh";
            mnuHocSinh.Click += mnuHocSinh_Click;
            // 
            // phânCôngCôngTácToolStripMenuItem
            // 
            phânCôngCôngTácToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menyPhanCong });
            phânCôngCôngTácToolStripMenuItem.Name = "phânCôngCôngTácToolStripMenuItem";
            phânCôngCôngTácToolStripMenuItem.Size = new Size(224, 26);
            phânCôngCôngTácToolStripMenuItem.Text = "Phân công công tác";
            // 
            // menyPhanCong
            // 
            menyPhanCong.Name = "menyPhanCong";
            menyPhanCong.Size = new Size(231, 26);
            menyPhanCong.Text = "Phân công giảng dạy";
            // 
            // mnuNghiepVu
            // 
            mnuNghiepVu.DropDownItems.AddRange(new ToolStripItem[] { menuSoDiem, menuKetQuaHocTap });
            mnuNghiepVu.Name = "mnuNghiepVu";
            mnuNghiepVu.Size = new Size(91, 24);
            mnuNghiepVu.Text = "Nghiệp vụ";
            // 
            // menuSoDiem
            // 
            menuSoDiem.Name = "menuSoDiem";
            menuSoDiem.Size = new Size(197, 26);
            menuSoDiem.Text = "Sổ điểm";
            // 
            // menuKetQuaHocTap
            // 
            menuKetQuaHocTap.Name = "menuKetQuaHocTap";
            menuKetQuaHocTap.Size = new Size(197, 26);
            menuKetQuaHocTap.Text = "Kết quả học tập";
            // 
            // menuThongKe
            // 
            menuThongKe.DropDownItems.AddRange(new ToolStripItem[] { menuThongKeDiemLop, menuInPhieu });
            menuThongKe.Name = "menuThongKe";
            menuThongKe.Size = new Size(152, 24);
            menuThongKe.Text = "Báo cáo - Thống kê";
            // 
            // menuThongKeDiemLop
            // 
            menuThongKeDiemLop.Name = "menuThongKeDiemLop";
            menuThongKeDiemLop.Size = new Size(217, 26);
            menuThongKeDiemLop.Text = "Thống kê điểm lớp";
            // 
            // menuInPhieu
            // 
            menuInPhieu.Name = "menuInPhieu";
            menuInPhieu.Size = new Size(217, 26);
            menuInPhieu.Text = "In phiếu liên lạc";
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuHeThong, mnuQuanLy, mnuNghiepVu, menuThongKe });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(981, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblNguoiDung, lblQuyen, lblSpring, lblNamHoc, lblThoiGian });
            statusStrip1.Location = new Point(0, 451);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(981, 26);
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblNguoiDung
            // 
            lblNguoiDung.Name = "lblNguoiDung";
            lblNguoiDung.Size = new Size(89, 20);
            lblNguoiDung.Text = "Người dùng";
            // 
            // lblQuyen
            // 
            lblQuyen.Name = "lblQuyen";
            lblQuyen.Size = new Size(79, 20);
            lblQuyen.Text = "Quyền hạn";
            // 
            // lblSpring
            // 
            lblSpring.Name = "lblSpring";
            lblSpring.Size = new Size(658, 20);
            lblSpring.Spring = true;
            // 
            // lblNamHoc
            // 
            lblNamHoc.Name = "lblNamHoc";
            lblNamHoc.Size = new Size(69, 20);
            lblNamHoc.Text = "Năm học";
            // 
            // lblThoiGian
            // 
            lblThoiGian.Name = "lblThoiGian";
            lblThoiGian.Size = new Size(71, 20);
            lblThoiGian.Text = "Thời gian";
            // 
            // pnlContent
            // 
            pnlContent.BorderStyle = BorderStyle.FixedSingle;
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 28);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(981, 423);
            pnlContent.TabIndex = 3;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Tick += timer1_Tick;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(981, 477);
            Controls.Add(pnlContent);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý điểm";
            WindowState = FormWindowState.Maximized;
            Load += frmMain_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStripMenuItem menuHeThong;
        private ToolStripMenuItem menuDangNhap;
        private ToolStripMenuItem mnuDangXuat;
        private ToolStripMenuItem menuDoiMatKhau;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem mnuQuanLy;
        private ToolStripMenuItem tổChứcTrườngHọcToolStripMenuItem;
        private ToolStripMenuItem menuNamHoc;
        private ToolStripMenuItem menuKhoi;
        private ToolStripMenuItem mnuLop;
        private ToolStripMenuItem menuMonHoc;
        private ToolStripMenuItem menuLoaiDiem;
        private ToolStripMenuItem hồSơNhânSựToolStripMenuItem;
        private ToolStripMenuItem mnuGiaoVien;
        private ToolStripMenuItem mnuHocSinh;
        private ToolStripMenuItem phânCôngCôngTácToolStripMenuItem;
        private ToolStripMenuItem menyPhanCong;
        private ToolStripMenuItem mnuNghiepVu;
        private ToolStripMenuItem menuSoDiem;
        private ToolStripMenuItem menuKetQuaHocTap;
        private ToolStripMenuItem menuThongKe;
        private ToolStripMenuItem menuThongKeDiemLop;
        private ToolStripMenuItem menuInPhieu;
        private MenuStrip menuStrip1;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblNguoiDung;
        private ToolStripStatusLabel lblQuyen;
        private ToolStripStatusLabel lblSpring;
        private ToolStripStatusLabel lblNamHoc;
        private ToolStripStatusLabel lblThoiGian;
        private Panel pnlContent;
        private System.Windows.Forms.Timer timer1;
    }
}