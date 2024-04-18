using System;
using System.Collections.Generic;

namespace WebNews.Models
{
    public partial class LoaiPhong
    {
        public LoaiPhong()
        {
            Phongs = new HashSet<Phong>();
        }

        public string MaLoaiPhong { get; set; } = null!;
        public string TenLoaiPhong { get; set; } = null!;

        public virtual ICollection<Phong> Phongs { get; set; }
    }
}
