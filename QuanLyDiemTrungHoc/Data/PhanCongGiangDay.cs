using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTrungHoc.Data
{
    public class PhanCongGiangDay
    {
        public int PCGDID { get; set; }

        public int GiaoVienID { get; set; }
        public int LopID { get; set; }
        public int MonHocID { get; set; }
        public int HocKyID { get; set; }

        public virtual GiaoVien GiaoVien { get; set; }
        public virtual Lop Lop { get; set; }
        public virtual MonHoc MonHoc { get; set; }
        public virtual HocKy HocKy { get; set; }
    }
}
