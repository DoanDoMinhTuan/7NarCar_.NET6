using System;
using System.Collections.Generic;

namespace WebNews.Models
{
    public partial class Phong
    {
        public Phong()
        {
            BaoVeLuanVans = new HashSet<BaoVeLuanVan>();
        }

        public string MaPhong { get; set; } = null!;
        public string TenPhong { get; set; } = null!;
        public int? SoGhe { get; set; }
        public bool? TrangThai { get; set; }
        public string? MaLoaiPhong { get; set; }

        public virtual LoaiPhong? MaLoaiPhongNavigation { get; set; }
        public virtual ICollection<BaoVeLuanVan> BaoVeLuanVans { get; set; }
    }
}
