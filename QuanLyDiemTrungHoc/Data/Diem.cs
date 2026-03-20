using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTrungHoc.Data
{
    public class Diem
    {
        public int ID { get; set; }

        public int HocSinhID { get; set; }
        public int MonHocID { get; set; }
        public int HocKyID { get; set; }

        public double DiemMieng { get; set; }
        public double Diem15p { get; set; }
        public double Diem1Tiet { get; set; }
        public double DiemThi { get; set; }

        public virtual HocSinh HocSinh { get; set; }
        public virtual MonHoc MonHoc { get; set; }
        public virtual HocKy HocKy { get; set; }
    }
}
