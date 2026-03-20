using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.VisualBasic.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTrungHoc.Data
{
   public class HocSinh
    {
        public int ID { get; set; }
        public string TenHocSinh { get; set; }
        public DateTime NgaySinh { get; set; }

        public int LopID { get; set; }

        public virtual Lop Lop { get; set; }
        public virtual ObservableCollectionListSource<Diem> Diem { get; } = new();
    }
}
