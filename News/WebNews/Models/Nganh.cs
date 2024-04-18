using System;
using System.Collections.Generic;

namespace WebNews.Models
{
    public partial class Nganh
    {
        public Nganh()
        {
            CanBos = new HashSet<CanBo>();
            Lops = new HashSet<Lop>();
        }

        public string MaNganh { get; set; } = null!;
        public string TenNganh { get; set; } = null!;
        public string MaKhoa { get; set; } = null!;

        public virtual Khoa MaKhoaNavigation { get; set; } = null!;
        public virtual ICollection<CanBo> CanBos { get; set; }
        public virtual ICollection<Lop> Lops { get; set; }
    }
}
