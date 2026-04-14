using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTrungHoc.Data
{
    public class NamHoc
    {
        public int NamHocID { get; set; }
        public string TenNamHoc { get; set; }
        public string TrangThai { get; set; }

        public virtual ICollection<HocKy> HocKys { get; set; } = new List<HocKy>();
        public virtual ICollection<Lop> Lops { get; set; } = new List<Lop>();
    }
}
