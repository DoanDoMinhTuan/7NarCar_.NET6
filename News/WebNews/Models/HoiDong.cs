using System;
using System.Collections.Generic;

namespace WebNews.Models
{
    public partial class HoiDong
    {
        public HoiDong()
        {
            BaoVeLuanVans = new HashSet<BaoVeLuanVan>();
            ThamGia = new HashSet<ThamGium>();
        }

        public string MaHoiDong { get; set; } = null!;
        public string TenHoiDong { get; set; } = null!;
        public DateTime NgayBaoVeLuanVan { get; set; }

        public virtual ICollection<BaoVeLuanVan> BaoVeLuanVans { get; set; }
        public virtual ICollection<ThamGium> ThamGia { get; set; }
    }
}
