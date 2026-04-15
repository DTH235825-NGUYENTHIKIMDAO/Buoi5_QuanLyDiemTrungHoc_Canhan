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

        public GiaoVien GiaoVien { get; set; }
        public Lop Lop { get; set; }
        public MonHoc MonHoc { get; set; }
        public HocKy HocKy { get; set; }
    }
}
