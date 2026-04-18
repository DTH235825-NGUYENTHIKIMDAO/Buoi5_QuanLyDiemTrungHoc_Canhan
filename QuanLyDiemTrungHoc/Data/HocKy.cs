using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTrungHoc.Data
{
    public class HocKy
    {
        public int HocKyID { get; set; }
        public string TenHocKy { get; set; }

        public int NamHocID { get; set; }

        public NamHoc NamHoc { get; set; }

        public virtual ObservableCollectionListSource<Diem> Diem { get; } = new();
    }
}
