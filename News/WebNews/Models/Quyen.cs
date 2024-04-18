using System;
using System.Collections.Generic;

namespace WebNews.Models
{
    public partial class Quyen
    {
        public Quyen()
        {
            CanBos = new HashSet<CanBo>();
        }

        public string MaQuyen { get; set; } = null!;
        public string TenQuyen { get; set; } = null!;

        public virtual ICollection<CanBo> CanBos { get; set; }
    }
}
