using QuanLyDiemTrungHoc.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace QuanLyDiemTrungHoc.Forms
{
    public partial class frmPhanCongGiangDay : Form
    {
        QLDTHDbContext context = new QLDTHDbContext();
        bool xuLyThem = false;
        int id;
        public frmPhanCongGiangDay()
        {
            InitializeComponent();
        }

        void BatTatChucNang(bool value)
        {
            btnLuu.Enabled = value;
            btnHuyBo.Enabled = value;

            cboGiaoVien.Enabled = value;
            cboLop.Enabled = value;
            cboMonHoc.Enabled = value;
            cboHocKy.Enabled = value;

            btnThem.Enabled = !value;
            btnSua.Enabled = !value;
            btnXoa.Enabled = !value;
        }
        private void frmPhanCongGiangDay_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            dataGridView.AutoGenerateColumns = false;

            // ===== Load Combo =====
            cboGiaoVien.DataSource = context.GiaoVien.ToList();
            cboGiaoVien.DisplayMember = "HoTen";
            cboGiaoVien.ValueMember = "GiaoVienID";

            cboLop.DataSource = context.Lop.ToList();
            cboLop.DisplayMember = "TenLop";
            cboLop.ValueMember = "LopID";

            cboMonHoc.DataSource = context.MonHoc.ToList();
            cboMonHoc.DisplayMember = "TenMon";
            cboMonHoc.ValueMember = "MonHocID";

            cboHocKy.DataSource = context.HocKy.ToList();
            cboHocKy.DisplayMember = "TenHocKy";
            cboHocKy.ValueMember = "HocKyID";

            // ===== Load phân công =====
            var list = context.PhanCongGiangDay
                .Include(pc => pc.GiaoVien)
                .Include(pc => pc.Lop)
                .Include(pc => pc.MonHoc)
                .Include(pc => pc.HocKy)
                .Select(pc => new
                {
                    pc.PCGDID,
                    pc.GiaoVienID,
                    pc.LopID,
                    pc.MonHocID,
                    pc.HocKyID,

                    TenGV = pc.GiaoVien.HoTen,
                    TenLop = pc.Lop.TenLop,
                    TenMon = pc.MonHoc.TenMon,
                    TenHocKy = pc.HocKy.TenHocKy
                })
                .ToList();

            BindingSource bs = new BindingSource();
            bs.DataSource = list;

            // ===== Binding Combo =====
            cboGiaoVien.DataBindings.Clear();
            cboGiaoVien.DataBindings.Add("SelectedValue", bs, "GiaoVienID");

            cboLop.DataBindings.Clear();
            cboLop.DataBindings.Add("SelectedValue", bs, "LopID");

            cboMonHoc.DataBindings.Clear();
            cboMonHoc.DataBindings.Add("SelectedValue", bs, "MonHocID");

            cboHocKy.DataBindings.Clear();
            cboHocKy.DataBindings.Add("SelectedValue", bs, "HocKyID");

            // Load lớp cho bộ lọc
            var listLopLoc = context.Lop.Select(l => new { l.LopID, l.TenLop }).ToList();
            listLopLoc.Insert(0, new { LopID = 0, TenLop = "-- Tất cả các lớp --" });

            cboLocLopPhanCong.DataSource = listLopLoc;
            cboLocLopPhanCong.DisplayMember = "TenLop";
            cboLocLopPhanCong.ValueMember = "LopID";

            // ===== DataGridView =====
            dataGridView.DataSource = bs;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                xuLyThem = false;
                BatTatChucNang(true);

                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["PCGDID"].Value);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null) return;

            if (MessageBox.Show("Xóa phân công này?",
                "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string pass = Microsoft.VisualBasic.Interaction.InputBox(
                    "Nhập mật khẩu admin:", "Xác thực", "");

                if (pass != "admin123")
                {
                    MessageBox.Show("Sai mật khẩu!");
                    return;
                }

                int id = Convert.ToInt32(dataGridView.CurrentRow.Cells["PCGDID"].Value);

                var pc = context.PhanCongGiangDay.Find(id);
                if (pc != null)
                {
                    context.PhanCongGiangDay.Remove(pc);
                    context.SaveChanges();
                }

                frmPhanCongGiangDay_Load(sender, e);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            int gvID = (int)cboGiaoVien.SelectedValue;
            int lopID = (int)cboLop.SelectedValue;
            int monID = (int)cboMonHoc.SelectedValue;
            int hkID = (int)cboHocKy.SelectedValue;

            // Kiểm tra trùng: Một lớp, một môn, một học kỳ chỉ có 1 giáo viên dạy
            bool check = context.PhanCongGiangDay.Any(x => x.LopID == lopID && x.MonHocID == monID && x.HocKyID == hkID);

            if (check)
            {
                MessageBox.Show("Môn học này ở lớp này đã được phân công rồi!");
                return;
            }

            PhanCongGiangDay pc = new PhanCongGiangDay
            {
                GiaoVienID = gvID,
                LopID = lopID,
                MonHocID = monID,
                HocKyID = hkID
            };

            context.PhanCongGiangDay.Add(pc);
            context.SaveChanges();

            MessageBox.Show("Phân công thành công!");


            frmPhanCongGiangDay_Load(sender, e);
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmPhanCongGiangDay_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cboLocLopPhanCong_SelectedIndexChanged(object sender, EventArgs e)
        {
           
            if (cboLocLopPhanCong.SelectedValue == null || !(cboLocLopPhanCong.SelectedValue is int))
                return;

            int lopId = (int)cboLocLopPhanCong.SelectedValue;

            // Bắt đầu truy vấn
            var query = context.PhanCongGiangDay.AsQueryable();

            // Nếu chọn một lớp cụ thể thì lọc theo LopID
            if (lopId > 0)
            {
                query = query.Where(x => x.LopID == lopId);
            }

            // Đổ ra Grid (Nhớ dùng đúng các tên TenGV, TenLop... như bạn đã làm)
            var result = query.Select(pc => new
            {
                pc.PCGDID,
                TenGV = pc.GiaoVien.HoTen,
                TenLop = pc.Lop.TenLop,
                TenMon = pc.MonHoc.TenMon,
                TenHocKy = pc.HocKy.TenHocKy
            }).ToList();

            dataGridView.DataSource = result;
        }
    }
    
}
