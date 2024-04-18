using System;
using System.Collections.Generic;

namespace WebNews.Models
{
    public partial class ThamGium
    {
        public int MaThamGia { get; set; }
        public string? MaCb { get; set; }
        public string? MaHoiDong { get; set; }
        public bool? TruongHoiDong { get; set; }
        public bool? TrangThai { get; set; }

        public virtual CanBo? MaCbNavigation { get; set; }
        public virtual HoiDong? MaHoiDongNavigation { get; set; }
    }
}
