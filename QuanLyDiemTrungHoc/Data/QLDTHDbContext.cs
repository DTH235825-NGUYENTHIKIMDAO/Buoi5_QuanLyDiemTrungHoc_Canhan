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

        public DbSet<GiaoVien> GiaoVien { get; set; }

        public DbSet<LoaiDiem> LoaiDiem { get; set; }

        public DbSet<PhanCongGiangDay> PhanCongGiangDay { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Diem>()
                .HasOne(d => d.HocSinh)
                .WithMany()
                .HasForeignKey(d => d.HocSinhID)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Diem>()
                .HasOne(d => d.MonHoc)
                .WithMany()
                .HasForeignKey(d => d.MonHocID)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Diem>()
                .HasOne(d => d.HocKy)
                .WithMany()
                .HasForeignKey(d => d.HocKyID)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<PhanCongGiangDay>()
               .HasKey(x => x.PCGDID);
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                ConfigurationManager.ConnectionStrings["QLDTHConnection"].ConnectionString
            );
        }
    }
}
