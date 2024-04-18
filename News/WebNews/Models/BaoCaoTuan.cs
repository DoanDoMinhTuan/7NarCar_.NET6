using System;
using System.Collections.Generic;

namespace WebNews.Models
{
    public partial class BaoCaoTuan
    {
        public BaoCaoTuan()
        {
            NhomBaoCaoTuans = new HashSet<NhomBaoCaoTuan>();
        }

        public string MaBct { get; set; } = null!;
        public string TenBct { get; set; } = null!;
        public string? MoTa { get; set; }
        public DateTime? NgayBaoCao { get; set; }
        public string? MaCb { get; set; }
        public string? MaDeTai { get; set; }

        public virtual CanBo? MaCbNavigation { get; set; }
        public virtual DeTai? MaDeTaiNavigation { get; set; }
        public virtual ICollection<NhomBaoCaoTuan> NhomBaoCaoTuans { get; set; }
    }
}
