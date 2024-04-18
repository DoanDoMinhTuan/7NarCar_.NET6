using System;
using System.Collections.Generic;

namespace WebNews.Models
{
    public partial class DeTai
    {
        public DeTai()
        {
            BaoCaoTuans = new HashSet<BaoCaoTuan>();
            BaoVeLuanVans = new HashSet<BaoVeLuanVan>();
            Nhoms = new HashSet<Nhom>();
        }

        public string MaDeTai { get; set; } = null!;
        public string TenDeTai { get; set; } = null!;
        public string? MoTa { get; set; }
        public string? YeuCau { get; set; }
        public bool? TrangThai { get; set; }
        public int? MaHuongDan { get; set; }

        public virtual HuongDan? MaHuongDanNavigation { get; set; }
        public virtual ICollection<BaoCaoTuan> BaoCaoTuans { get; set; }
        public virtual ICollection<BaoVeLuanVan> BaoVeLuanVans { get; set; }
        public virtual ICollection<Nhom> Nhoms { get; set; }
    }
}
