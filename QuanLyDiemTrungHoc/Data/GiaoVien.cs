using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTrungHoc.Data
{
   public class GiaoVien
    {
        public int GiaoVienID { get; set; }
        public string HoTen { get; set; }
        public string SDT { get; set; }
        public string Email { get; set; }

        public int MonChuyenMonID { get; set; }

        // Chỉ giữ lại 1 cái và đặt tên cho rõ ràng
        [ForeignKey("MonChuyenMonID")]
        public virtual MonHoc MonChuyenMon { get; set; }
    }
}
