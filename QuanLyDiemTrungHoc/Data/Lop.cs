using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTrungHoc.Data
{
    public class Lop
    {
        public int ID { get; set; }
        public string TenLop { get; set; }

        public virtual ObservableCollectionListSource<HocSinh> HocSinh { get; } = new();
    }
}
