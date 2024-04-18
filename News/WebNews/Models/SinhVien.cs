using System;
using System.Collections.Generic;

namespace WebNews.Models
{
    public partial class SinhVien
    {
        public SinhVien()
        {
            Nhoms = new HashSet<Nhom>();
        }

        public string MaSv { get; set; } = null!;
        public DateTime NamLamKhoaLuan { get; set; }
        public string Ho { get; set; } = null!;
        public string Ten { get; set; } = null!;
        public DateTime NgaySinh { get; set; }
        public bool GioiTinh { get; set; }
        public string Email { get; set; } = null!;
        public string MatKhau { get; set; } = null!;
        public string Sdt { get; set; } = null!;
        public double? DiemLuanVan { get; set; }
        public string? MaLop { get; set; }
        public bool? TrangThai { get; set; }

        public virtual Lop? MaLopNavigation { get; set; }
        public virtual ICollection<Nhom> Nhoms { get; set; }
    }
}
