using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace QuanLyDiemTrungHoc.Data
{
    public class QLDTHDbContext : DbContext
    {
        public DbSet<Lop> Lop { get; set; }
        public DbSet<HocSinh> HocSinh { get; set; }
        public DbSet<MonHoc> MonHoc { get; set; }
        public DbSet<HocKy> HocKy { get; set; }
        public DbSet<Diem> Diem { get; set; }

        public DbSet<Khoi> Khoi { get; set; }
        public DbSet<NamHoc> NamHoc { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                ConfigurationManager.ConnectionStrings["QLDTHConnection"].ConnectionString
            );
        }
    }
}
