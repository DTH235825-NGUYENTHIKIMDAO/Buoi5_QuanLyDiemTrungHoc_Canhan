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

namespace QuanLyDiemTrungHoc.Forms
{
    public partial class frmHocSinh : Form
    {
        QLDTHDbContext context = new QLDTHDbContext();
        bool xuLyThem = false;
        int id;

        public frmHocSinh()
        {
            InitializeComponent();
        }

        private void BatTatChucNang(bool giaTri)
        {
            // bật/tắt nút Lưu - Hủy
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;

            // bật/tắt ô nhập
            txtHoTen.Enabled = giaTri;
            dtpNgaySinh.Enabled = giaTri;
            txtDiaChi.Enabled = giaTri;
            txtTrangThaiHoc.Enabled = giaTri;
            cboLop.Enabled = giaTri;
            radNam.Enabled = giaTri;
            radNu.Enabled = giaTri;

            // bật/tắt nút chức năng
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }
        private void frmHocSinh_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            dataGridView.AutoGenerateColumns = false;

            // Load lớp
            cboLop.DataSource = context.Lop.ToList();
            cboLop.DisplayMember = "TenLop";
            cboLop.ValueMember = "LopID";

            // Load học sinh
            var list = context.HocSinh
                .Select(hs => new
                {
                    hs.HocSinhID,
                    hs.HoTen,
                    hs.NgaySinh,
                    hs.GioiTinh,
                    hs.DiaChi,
                    hs.TrangThaiHoc,
                    hs.LopID,
                    TenLop = hs.Lop.TenLop
                }).ToList();

            BindingSource bs = new BindingSource();
            bs.DataSource = list;

            // Binding
            txtHoTen.DataBindings.Clear();
            txtHoTen.DataBindings.Add("Text", bs, "HoTen");

            dtpNgaySinh.DataBindings.Clear();
            dtpNgaySinh.DataBindings.Add("Value", bs, "NgaySinh");

            txtDiaChi.DataBindings.Clear();
            txtDiaChi.DataBindings.Add("Text", bs, "DiaChi");

            txtTrangThaiHoc.DataBindings.Clear();
            txtTrangThaiHoc.DataBindings.Add("Text", bs, "TrangThaiHoc");


            dataGridView.DataSource = bs;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            txtHoTen.Clear();
            txtDiaChi.Clear();
            txtTrangThaiHoc.Clear();

            dtpNgaySinh.Value = DateTime.Today;
            cboLop.SelectedIndex = 0;

            radNam.Checked = true;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                xuLyThem = false;
                BatTatChucNang(true);

                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["HocSinhID"].Value);
            }

        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text) ||
                string.IsNullOrWhiteSpace(txtDiaChi.Text) ||
                string.IsNullOrWhiteSpace(txtTrangThaiHoc.Text))
            {
                MessageBox.Show("Không được để trống!");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Nhập tên học sinh!");
                return;
            }

            if (dtpNgaySinh.Value.Year < 2006 || dtpNgaySinh.Value.Year > 2010)
            {
                MessageBox.Show("Năm sinh phải từ 2006 đến 2010!");
                return;
            }

            string gioiTinh = radNam.Checked ? "Nam" : "Nữ";
            bool tonTai = context.HocSinh
            .Any(x => x.HoTen == txtHoTen.Text && x.NgaySinh == dtpNgaySinh.Value);

            if (xuLyThem && tonTai)
            {
                MessageBox.Show("Học sinh đã tồn tại!");
                return;
            }
            if (xuLyThem)
            {
                HocSinh hs = new HocSinh();
                hs.HoTen = txtHoTen.Text;
                hs.NgaySinh = dtpNgaySinh.Value;
                hs.GioiTinh = gioiTinh;
                hs.DiaChi = txtDiaChi.Text;
                hs.TrangThaiHoc = txtTrangThaiHoc.Text;
                hs.LopID = (int)cboLop.SelectedValue;

                context.HocSinh.Add(hs);
            }
            else
            {
                HocSinh hs = context.HocSinh.Find(id);
                if (hs != null)
                {
                    hs.HoTen = txtHoTen.Text;
                    hs.NgaySinh = dtpNgaySinh.Value;
                    hs.GioiTinh = gioiTinh;
                    hs.DiaChi = txtDiaChi.Text;
                    hs.TrangThaiHoc = txtTrangThaiHoc.Text;
                    hs.LopID = (int)cboLop.SelectedValue;

                    context.HocSinh.Update(hs);
                }
            }


            context.SaveChanges();
            frmHocSinh_Load(sender, e); // reload lại
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null) return;

            string ten = dataGridView.CurrentRow.Cells["HoTen"].Value.ToString();

            // Bước 1: hỏi
            if (MessageBox.Show("Bạn có chắc muốn xóa học sinh " + ten + "?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Bước 2: nhập mật khẩu
                string pass = Microsoft.VisualBasic.Interaction.InputBox(
                    "Nhập mật khẩu admin để xóa:", "Xác thực", "");

                if (pass != "admin123")
                {
                    MessageBox.Show("Sai mật khẩu!");
                    return;
                }

                // Xóa thật
                int id = Convert.ToInt32(dataGridView.CurrentRow.Cells["HocSinhID"].Value);

                HocSinh hs = context.HocSinh.Find(id);
                if (hs != null)
                {
                    context.HocSinh.Remove(hs);
                    context.SaveChanges();
                }

                frmHocSinh_Load(sender, e);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmHocSinh_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
