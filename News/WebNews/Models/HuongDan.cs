using System;
using System.Collections.Generic;

namespace WebNews.Models
{
    public partial class HuongDan
    {
        public HuongDan()
        {
            DeTais = new HashSet<DeTai>();
        }

        public int MaHuongDan { get; set; }
        public DateTime? NamHuongDan { get; set; }
        public bool? TrangThai { get; set; }
        public string? MaCb { get; set; }

        public virtual CanBo? MaCbNavigation { get; set; }
        public virtual ICollection<DeTai> DeTais { get; set; }
    }
}
