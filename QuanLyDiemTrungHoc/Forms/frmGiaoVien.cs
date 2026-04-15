using Microsoft.EntityFrameworkCore;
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
using static Azure.Core.HttpHeader;

namespace QuanLyDiemTrungHoc.Forms
{
    public partial class frmGiaoVien : Form
    {
        QLDTHDbContext context = new QLDTHDbContext();
        bool xuLyThem = false;
        int id;


        public frmGiaoVien()
        {
            InitializeComponent();
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
        private void BatTatChucNang(bool value)
        {
            btnLuu.Enabled = value;
            btnHuyBo.Enabled = value;

            txtHoTen.Enabled = value;
            txtSDT.Enabled = value;
            txtEmail.Enabled = value;
            cboMonHoc.Enabled = value;

            btnThem.Enabled = !value;
            btnSua.Enabled = !value;
            btnXoa.Enabled = !value;
        }

        private void frmGiaoVien_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            dataGridView.AutoGenerateColumns = false;

            // Load môn học (combo)
            cboMonHoc.DataSource = context.MonHoc.ToList();
            cboMonHoc.DisplayMember = "TenMon";
            cboMonHoc.ValueMember = "MonHocID";

            // Load giáo viên
            var list = context.GiaoVien
                .Include(gv => gv.MonChuyenMon)
                .Select(gv => new
                {
                    gv.GiaoVienID,
                    gv.HoTen,
                    gv.SDT,
                    gv.Email,
                    gv.MonChuyenMonID,
                    TenMon = gv.MonChuyenMon.TenMon
                })
                .ToList();

            BindingSource bs = new BindingSource();
            bs.DataSource = list;

            // Binding textbox
            txtHoTen.DataBindings.Clear();
            txtHoTen.DataBindings.Add("Text", bs, "HoTen");

            txtSDT.DataBindings.Clear();
            txtSDT.DataBindings.Add("Text", bs, "SDT");

            txtEmail.DataBindings.Clear();
            txtEmail.DataBindings.Add("Text", bs, "Email");

            // DataGridView
            cboMonHoc.DataBindings.Clear();
            cboMonHoc.DataBindings.Add("SelectedValue", bs, "MonChuyenMonID");
            dataGridView.DataSource = bs;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            txtHoTen.Clear();
            txtSDT.Clear();
            txtEmail.Clear();
            cboMonHoc.SelectedIndex = 0;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                xuLyThem = false;
                BatTatChucNang(true);

                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["GiaoVienID"].Value);
            }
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

                {
                    int id = Convert.ToInt32(dataGridView.CurrentRow.Cells["GiaoVienID"].Value);

                    var gv = context.GiaoVien.Find(id);
                    if (gv != null)
                    {
                        context.GiaoVien.Remove(gv);
                        context.SaveChanges();
                    }

                    frmGiaoVien_Load(sender, e);
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text) ||
        string.IsNullOrWhiteSpace(txtSDT.Text) ||
        string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Không được để trống!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSDT.Text))
            {
                MessageBox.Show("Số điện thoại không được để trống!");
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(txtSDT.Text, @"^0\d{9}$"))
            {
                MessageBox.Show("Số điện thoại phải có đúng 10 số và bắt đầu bằng 0!");
                return;
            }
            if (xuLyThem)
            {
                GiaoVien gv = new GiaoVien();
                gv.HoTen = txtHoTen.Text;
                gv.SDT = txtSDT.Text;
                gv.Email = txtEmail.Text;
                gv.MonChuyenMonID = (int)cboMonHoc.SelectedValue;

                context.GiaoVien.Add(gv);
            }
            else
            {
                GiaoVien gv = context.GiaoVien.Find(id);
                if (gv != null)
                {
                    gv.HoTen = txtHoTen.Text;
                    gv.SDT = txtSDT.Text;
                    gv.Email = txtEmail.Text;
                    gv.MonChuyenMonID = (int)cboMonHoc.SelectedValue;

                    context.GiaoVien.Update(gv);
                }
            }

            context.SaveChanges();
            frmGiaoVien_Load(sender, e);
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmGiaoVien_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
                        this.Close();
        }
    }
}
