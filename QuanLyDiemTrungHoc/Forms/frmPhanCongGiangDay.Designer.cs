namespace QuanLyDiemTrungHoc.Forms
{
    partial class frmPhanCongGiangDay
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
            groupBox2 = new GroupBox();
            dataGridView = new DataGridView();
            PCGDID = new DataGridViewTextBoxColumn();
            TenGV = new DataGridViewTextBoxColumn();
            TenLop = new DataGridViewTextBoxColumn();
            TenMon = new DataGridViewTextBoxColumn();
            TenHocKy = new DataGridViewTextBoxColumn();
            label6 = new Label();
            btnXuat = new Button();
            btnNhap = new Button();
            btnTimKiem = new Button();
            cboLop = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            btnThoat = new Button();
            btnHuyBo = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            label1 = new Label();
            groupBox1 = new GroupBox();
            cboHocKy = new ComboBox();
            cboMonHoc = new ComboBox();
            cboGiaoVien = new ComboBox();
            label4 = new Label();
            cboLocLopPhanCong = new ComboBox();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dataGridView);
            groupBox2.Location = new Point(-4, 201);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(988, 266);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách giảng dạy";
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { PCGDID, TenGV, TenLop, TenMon, TenHocKy });
            dataGridView.Location = new Point(6, 26);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.RowHeadersWidth = 51;
            dataGridView.Size = new Size(982, 234);
            dataGridView.TabIndex = 0;
            // 
            // PCGDID
            // 
            PCGDID.DataPropertyName = "PCGDID";
            PCGDID.HeaderText = "ID";
            PCGDID.MinimumWidth = 6;
            PCGDID.Name = "PCGDID";
            // 
            // TenGV
            // 
            TenGV.DataPropertyName = "TenGV";
            TenGV.HeaderText = "Giáo viên";
            TenGV.MinimumWidth = 6;
            TenGV.Name = "TenGV";
            // 
            // TenLop
            // 
            TenLop.DataPropertyName = "TenLop";
            TenLop.HeaderText = "Lớp";
            TenLop.MinimumWidth = 6;
            TenLop.Name = "TenLop";
            // 
            // TenMon
            // 
            TenMon.DataPropertyName = "TenMon";
            TenMon.HeaderText = "Môn học";
            TenMon.MinimumWidth = 6;
            TenMon.Name = "TenMon";
            // 
            // TenHocKy
            // 
            TenHocKy.DataPropertyName = "TenHocKy";
            TenHocKy.HeaderText = "Học kỳ";
            TenHocKy.MinimumWidth = 6;
            TenHocKy.Name = "TenHocKy";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(16, 119);
            label6.Name = "label6";
            label6.Size = new Size(75, 19);
            label6.TabIndex = 17;
            label6.Text = "Môn học:";
            // 
            // btnXuat
            // 
            btnXuat.BackColor = SystemColors.ControlLight;
            btnXuat.Location = new Point(888, 110);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(94, 36);
            btnXuat.TabIndex = 14;
            btnXuat.Text = "Xuất...";
            btnXuat.UseVisualStyleBackColor = false;
            // 
            // btnNhap
            // 
            btnNhap.BackColor = SystemColors.ControlLight;
            btnNhap.Location = new Point(888, 68);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(94, 34);
            btnNhap.TabIndex = 13;
            btnNhap.Text = "Nhập...";
            btnNhap.UseVisualStyleBackColor = false;
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = SystemColors.ControlLight;
            btnTimKiem.Location = new Point(888, 26);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(94, 36);
            btnTimKiem.TabIndex = 12;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = false;
            // 
            // cboLop
            // 
            cboLop.FormattingEnabled = true;
            cboLop.Location = new Point(499, 45);
            cboLop.Name = "cboLop";
            cboLop.Size = new Size(162, 27);
            cboLop.TabIndex = 11;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(452, 48);
            label3.Name = "label3";
            label3.Size = new Size(41, 19);
            label3.TabIndex = 10;
            label3.Text = "Lớp:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(270, 119);
            label2.Name = "label2";
            label2.Size = new Size(63, 19);
            label2.TabIndex = 8;
            label2.Text = "Học kỳ:";
            // 
            // btnThoat
            // 
            btnThoat.BackColor = SystemColors.ControlLight;
            btnThoat.Location = new Point(777, 110);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(94, 33);
            btnThoat.TabIndex = 7;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnHuyBo
            // 
            btnHuyBo.BackColor = SystemColors.ControlLight;
            btnHuyBo.Location = new Point(777, 66);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(94, 36);
            btnHuyBo.TabIndex = 6;
            btnHuyBo.Text = "Hủy bỏ";
            btnHuyBo.UseVisualStyleBackColor = false;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = SystemColors.ControlLight;
            btnLuu.ForeColor = Color.Blue;
            btnLuu.Location = new Point(777, 28);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 34);
            btnLuu.TabIndex = 5;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = SystemColors.ControlLight;
            btnXoa.ForeColor = Color.Red;
            btnXoa.Location = new Point(667, 110);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 36);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = SystemColors.ControlLight;
            btnSua.Location = new Point(667, 68);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 34);
            btnSua.TabIndex = 3;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = SystemColors.ControlLight;
            btnThem.Location = new Point(667, 26);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 36);
            btnThem.TabIndex = 2;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(16, 48);
            label1.Name = "label1";
            label1.Size = new Size(160, 19);
            label1.TabIndex = 0;
            label1.Text = "Nhập tên giáo viên(*):";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cboLocLopPhanCong);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(cboHocKy);
            groupBox1.Controls.Add(cboMonHoc);
            groupBox1.Controls.Add(cboGiaoVien);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(btnXuat);
            groupBox1.Controls.Add(btnNhap);
            groupBox1.Controls.Add(btnTimKiem);
            groupBox1.Controls.Add(cboLop);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(btnHuyBo);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(-4, 9);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(988, 168);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin giảng dạy";
            // 
            // cboHocKy
            // 
            cboHocKy.FormattingEnabled = true;
            cboHocKy.Location = new Point(339, 116);
            cboHocKy.Name = "cboHocKy";
            cboHocKy.Size = new Size(113, 27);
            cboHocKy.TabIndex = 20;
            // 
            // cboMonHoc
            // 
            cboMonHoc.FormattingEnabled = true;
            cboMonHoc.Location = new Point(97, 116);
            cboMonHoc.Name = "cboMonHoc";
            cboMonHoc.Size = new Size(151, 27);
            cboMonHoc.TabIndex = 19;
            // 
            // cboGiaoVien
            // 
            cboGiaoVien.FormattingEnabled = true;
            cboGiaoVien.Location = new Point(182, 45);
            cboGiaoVien.Name = "cboGiaoVien";
            cboGiaoVien.Size = new Size(251, 27);
            cboGiaoVien.TabIndex = 18;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(471, 119);
            label4.Name = "label4";
            label4.Size = new Size(67, 19);
            label4.TabIndex = 21;
            label4.Text = "Lọc lớp:";
            // 
            // cboLocLopPhanCong
            // 
            cboLocLopPhanCong.FormattingEnabled = true;
            cboLocLopPhanCong.Location = new Point(544, 116);
            cboLocLopPhanCong.Name = "cboLocLopPhanCong";
            cboLocLopPhanCong.Size = new Size(117, 27);
            cboLocLopPhanCong.TabIndex = 22;
            cboLocLopPhanCong.SelectedIndexChanged += cboLocLopPhanCong_SelectedIndexChanged;
            // 
            // frmPhanCongGiangDay
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(981, 477);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmPhanCongGiangDay";
            Text = "Phân công giảng dạy";
            Load += frmPhanCongGiangDay_Load;
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox2;
        private DataGridView dataGridView;
        private Label label6;
        private Button btnXuat;
        private Button btnNhap;
        private Button btnTimKiem;
        private ComboBox cboLop;
        private Label label3;
        private Label label2;
        private Button btnThoat;
        private Button btnHuyBo;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private Label label1;
        private GroupBox groupBox1;
        private ComboBox cboHocKy;
        private ComboBox cboMonHoc;
        private ComboBox cboGiaoVien;
        private DataGridViewTextBoxColumn PCGDID;
        private DataGridViewTextBoxColumn TenGV;
        private DataGridViewTextBoxColumn TenLop;
        private DataGridViewTextBoxColumn TenMon;
        private DataGridViewTextBoxColumn TenHocKy;
        private ComboBox cboLocLopPhanCong;
        private Label label4;
    }
}