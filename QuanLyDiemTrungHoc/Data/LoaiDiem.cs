using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTrungHoc.Data
{
  public class LoaiDiem
    {
        public int LoaiDiemID { get; set; }

        public string TenLoaiDiem { get; set; }

        public int HeSo { get; set; }

        // navigation (1 loại điểm có nhiều điểm)
        public virtual ObservableCollectionListSource<Diem> Diem { get; } = new();
    }
}
