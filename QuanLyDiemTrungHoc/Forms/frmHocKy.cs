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
    public partial class frmHocKy : Form
    {
        QLDTHDbContext context = new QLDTHDbContext();
        bool xuLyThem = false;
        int id;

        public frmHocKy()
        {
            InitializeComponent();
        }

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtTenHocKy.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        private void frmHocKy_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            List<HocKy> hocKys = context.HocKy.ToList();
            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = hocKys;
            txtTenHocKy.DataBindings.Clear();
            txtTenHocKy.DataBindings.Add("Text", bindingSource, "TenHocKy", false, DataSourceUpdateMode.Never);

            dataGridView.DataSource = bindingSource;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtTenHocKy.Clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenHocKy.Text))
                MessageBox.Show("Vui lòng nhập tên học kỳ?", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                if (xuLyThem)
                {
                    HocKy hk = new HocKy();
                    hk.TenHocKy = txtTenHocKy.Text;
                    context.HocKy.Add(hk);

                    context.SaveChanges();
                }
                else
                {
                    HocKy hk = context.HocKy.Find(id);
                    if (hk != null)
                    {
                        hk.TenHocKy = txtTenHocKy.Text;
                        context.HocKy.Update(hk);

                        context.SaveChanges();
                    }
                }

                frmHocKy_Load(sender, e);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xác nhận xóa học kỳ?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
                HocKy hk = context.HocKy.Find(id);
                if (hk != null)
                {
                    // Kiểm tra xem có điểm nào thuộc học kỳ này không
                    bool coDiem = context.Diem.Any(d => d.HocKyID == id);
                    if (coDiem)
                    {
                        MessageBox.Show("Không thể xóa học kỳ đã có điểm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    context.HocKy.Remove(hk);
                    context.SaveChanges();
                }

                frmHocKy_Load(sender, e);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmHocKy_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
