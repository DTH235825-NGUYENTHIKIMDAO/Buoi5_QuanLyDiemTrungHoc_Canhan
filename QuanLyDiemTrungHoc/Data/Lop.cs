using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTrungHoc.Data
{
    public class Lop
    {
        public int ID { get; set; }
        public string TenLop { get; set; }

        // --- Khối ---
        public int KhoiID { get; set; }
        
        public virtual Khoi Khoi { get; set; }

        
        // --- Năm học ---
        public int NamHocID { get; set; }
       
        public virtual NamHoc NamHoc { get; set; }


        public virtual ObservableCollectionListSource<HocSinh> HocSinh { get; } = new();
    }
}
