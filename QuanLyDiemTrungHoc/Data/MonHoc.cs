using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTrungHoc.Data
{
    public class MonHoc
    {
        public int MonHocID { get; set; }
        public string TenMon { get; set; }

        public virtual ObservableCollectionListSource<Diem> Diem { get; } = new();
        public virtual ICollection<GiaoVien> GiaoViens { get; set; }
    }
}
