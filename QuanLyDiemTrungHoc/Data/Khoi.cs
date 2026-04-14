using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTrungHoc.Data
{
    public class Khoi
    {
        public int KhoiID { get; set; }
        public string TenKhoi { get; set; }
        public int GiaTri { get; set; }

        public virtual ICollection<Lop> Lops { get; set; } = new List<Lop>();
    }
}
