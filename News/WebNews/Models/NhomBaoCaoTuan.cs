using System;
using System.Collections.Generic;

namespace WebNews.Models
{
    public partial class NhomBaoCaoTuan
    {
        public string MaNBct { get; set; } = null!;
        public string? MaNhom { get; set; }
        public string? MaBct { get; set; }
        public string NoiDungHoanThanh { get; set; } = null!;
        public string? NoiDungCanLam { get; set; }
        public double? DiemSo { get; set; }
        public DateTime? NgayBaoCao { get; set; }

        public virtual BaoCaoTuan? MaBctNavigation { get; set; }
        public virtual Nhom? MaNhomNavigation { get; set; }
    }
}
