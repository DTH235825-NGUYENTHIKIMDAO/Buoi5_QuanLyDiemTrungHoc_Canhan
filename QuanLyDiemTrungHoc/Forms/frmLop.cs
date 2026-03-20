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
    public partial class frmLop : Form
    {
        QLDTHDbContext context = new QLDTHDbContext(); // Ngữ cảnh CSDL
        bool xuLyThem = false; // Kiểm tra nhấn Thêm hay Sửa
        int id; // Lưu ID lớp khi Sửa hoặc Xóa
        public frmLop()
        {
            InitializeComponent();
        }

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtTenLop.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }
        private void frmLop_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            List<Lop> lops = context.Lop.ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = lops;

            txtTenLop.DataBindings.Clear();
            txtTenLop.DataBindings.Add("Text", bindingSource, "TenLop", false, DataSourceUpdateMode.Never);

            dataGridView.DataSource = bindingSource;

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtTenLop.Clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                xuLyThem = false;
                BatTatChucNang(true);
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenLop.Text))
            {
                MessageBox.Show("Vui lòng nhập tên lớp?", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (xuLyThem)
            {
                Lop lop = new Lop();
                lop.TenLop = txtTenLop.Text;
                context.Lop.Add(lop);
            }
            else
            {
                Lop lop = context.Lop.Find(id);
                if (lop != null)
                {
                    lop.TenLop = txtTenLop.Text;
                    context.Lop.Update(lop);
                }
            }

            context.SaveChanges();
            frmLop_Load(sender, e);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null &&
            MessageBox.Show("Xác nhận xóa lớp?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
                Lop lop = context.Lop.Find(id);
                if (lop != null)
                {
                    // Có thể kiểm tra học sinh trong lớp trước khi xóa
                    bool coHocSinh = context.HocSinh.Any(hs => hs.LopID == id);
                    if (coHocSinh)
                    {
                        MessageBox.Show("Không thể xóa lớp đang có học sinh!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    context.Lop.Remove(lop);
                    context.SaveChanges();
                    frmLop_Load(sender, e);
                }
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmLop_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit(); 
        }
    }
}
