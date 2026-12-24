using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using QuanLiSinhVien;

namespace lab_03_mdi_NguyenChiCong.Models
{
   
    public class QLSVDbContext : DbContext
    {
        public DbSet<SinhVien> SinhVien { get; set; } = null!;
        public DbSet<Khoa> Khoa { get; set; } = null!;
        public object SinhViens { get; private set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {//(localdb)\MSSQLLocalDB
            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=QLSV_Lab03;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
