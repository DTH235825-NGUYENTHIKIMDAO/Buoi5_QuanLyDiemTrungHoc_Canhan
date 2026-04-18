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
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void OpenChildForm(Form childForm)
        {
            // Nếu đã có form con đang mở thì đóng nó đi
            if (pnlContent.Controls.Count > 0)
            {
                pnlContent.Controls[0].Dispose();
            }

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(childForm);
            pnlContent.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }
        // --- SỰ KIỆN LOAD FORM CHÍNH ---
        private void frmMain_Load(object sender, EventArgs e)
        {
            // 1. Chạy đồng hồ
            timer1.Start();

            // 2. Phân quyền (Giả sử bạn dùng class UserSession để lưu thông tin sau đăng nhập)
            // Nếu chưa làm đăng nhập, bạn có thể gán cứng để test
            lblNguoiDung.Text = "Người dùng: " + (UserSession.Username ?? "admin");
            lblNamHoc.Text = "Năm học: 2025-2026";

            int quyen = UserSession.QuyenID; // 1: Admin, 2: GV, 3: HS
            PhanQuyen(quyen);
        }

        private void PhanQuyen(int quyenID)
        {
            if (quyenID == 1) // Admin
            {
                lblQuyen.Text = "Vai trò: Quản trị viên";
                // Admin thấy hết, không cần ẩn gì
            }
            else if (quyenID == 2) // Giáo viên
            {
                lblQuyen.Text = "Vai trò: Giáo viên";
                mnuQuanLy.Visible = false; // Ẩn menu quản lý hệ thống
            }
            else // Học sinh
            {
                lblQuyen.Text = "Vai trò: Học sinh";
                mnuQuanLy.Visible = false;
                mnuNghiepVu.Visible = false; // Hoặc chỉ hiện menu xem điểm
            }
        }


        private void timer1_Tick(object sender, EventArgs e)
        {
            lblThoiGian.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void mnuHocSinh_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmHocSinh()); // Nhớ tạo form frmHocSinh nhé
        }

        private void mnuGiaoVien_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmGiaoVien());
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            this.Close(); // Đóng form chính, quay lại form đăng nhập   
        }

        private void mnuLop_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmLop());
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn thoát hệ thống?", "Xác nhận",
                                            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
