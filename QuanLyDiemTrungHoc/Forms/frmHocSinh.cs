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
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;

            txtTenHocSinh.Enabled = giaTri;
            dtpNgaySinh.Enabled = giaTri;
            cboLop.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }
        private void frmHocSinh_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            // Load lớp vào ComboBox
            cboLop.DataSource = context.Lop.ToList();
            cboLop.DisplayMember = "TenLop";
            cboLop.ValueMember = "ID";

            // Load học sinh
            var hs = context.HocSinh
                            .Select(p => new
                            {
                                p.ID,
                                p.TenHocSinh,
                                p.NgaySinh,
                                TenLop = p.Lop.TenLop
                            })
                            .ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = hs;

            txtTenHocSinh.DataBindings.Clear();
            txtTenHocSinh.DataBindings.Add("Text", bindingSource, "TenHocSinh", false, DataSourceUpdateMode.Never);

            dtpNgaySinh.DataBindings.Clear();
            dtpNgaySinh.DataBindings.Add("Value", bindingSource, "NgaySinh", false, DataSourceUpdateMode.Never);

            dataGridView.DataSource = bindingSource;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            txtTenHocSinh.Clear();
            dtpNgaySinh.Value = DateTime.Today;
            cboLop.SelectedIndex = 0;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);

            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());

        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenHocSinh.Text))
            {
                MessageBox.Show("Vui lòng nhập tên học sinh!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (xuLyThem)
                {
                    HocSinh hs = new HocSinh();
                    hs.TenHocSinh = txtTenHocSinh.Text;
                    hs.NgaySinh = dtpNgaySinh.Value;
                    hs.LopID = Convert.ToInt32(cboLop.SelectedValue);

                    context.HocSinh.Add(hs);
                    context.SaveChanges();
                }
                else
                {
                    HocSinh hs = context.HocSinh.Find(id);
                    if (hs != null)
                    {
                        hs.TenHocSinh = txtTenHocSinh.Text;
                        hs.NgaySinh = dtpNgaySinh.Value;
                        hs.LopID = Convert.ToInt32(cboLop.SelectedValue);

                        context.HocSinh.Update(hs);
                        context.SaveChanges();
                    }
                }

                frmHocSinh_Load(sender, e);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xác nhận xóa học sinh " + txtTenHocSinh.Text + "?",
       "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());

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
    }
}
