using lab_03_mdi_NguyenChiCong.Models;
using System;
using System.ComponentModel.DataAnnotations;

namespace QuanLiSinhVien
{
    public class SinhVien
    {
        [Key]
        public string MaSV { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; } = "Nam";
        public string khoa { get; set; } = string.Empty;
        public double? DiemTB { get; set; }

        public string DiemTBHienThi => DiemTB.HasValue ? DiemTB.Value.ToString("0.##") : "Chưa có";
        public int KhoaId { get; set; }
        public Khoa? Tenkhoa { get; set; }
    }
}