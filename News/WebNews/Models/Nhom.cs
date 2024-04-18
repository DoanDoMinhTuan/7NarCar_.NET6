using System;
using System.Collections.Generic;

namespace WebNews.Models
{
    public partial class Nhom
    {
        public Nhom()
        {
            NhomBaoCaoTuans = new HashSet<NhomBaoCaoTuan>();
        }

        public string MaNhom { get; set; } = null!;
        public string? MaDeTai { get; set; }
        public string? MaSv { get; set; }
        public DateTime? NamLamKhoaLuan { get; set; }
        public string? TenNhom { get; set; }
        public DateTime? NgayTao { get; set; }

        public virtual DeTai? MaDeTaiNavigation { get; set; }
        public virtual SinhVien? SinhVien { get; set; }
        public virtual ICollection<NhomBaoCaoTuan> NhomBaoCaoTuans { get; set; }
    }
}
