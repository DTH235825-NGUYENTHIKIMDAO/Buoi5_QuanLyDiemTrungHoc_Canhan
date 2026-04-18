using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTrungHoc
{
   public static class UserSession
    {
       // Lưu tên người dùng
       public static string Username = "";

       // Lưu quyền: 1 là Admin, 2 là Giáo viên...
       public static int QuyenID = 1;
    }
}
