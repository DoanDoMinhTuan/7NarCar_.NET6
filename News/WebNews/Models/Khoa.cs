using System;
using System.Collections.Generic;

namespace WebNews.Models
{
    public partial class Khoa
    {
        public Khoa()
        {
            Nganhs = new HashSet<Nganh>();
        }

        public string MaKhoa { get; set; } = null!;
        public string TenKhoa { get; set; } = null!;

        public virtual ICollection<Nganh> Nganhs { get; set; }
    }
}
