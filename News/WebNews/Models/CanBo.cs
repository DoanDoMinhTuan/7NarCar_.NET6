using System;
using System.Collections.Generic;

namespace WebNews.Models
{
    public partial class CanBo
    {
        public CanBo()
        {
            BaoCaoTuans = new HashSet<BaoCaoTuan>();
            BaoVeLuanVans = new HashSet<BaoVeLuanVan>();
            HuongDans = new HashSet<HuongDan>();
            ThamGia = new HashSet<ThamGium>();
        }

        public string MaCb { get; set; } = null!;
        public string HoCb { get; set; } = null!;
        public string TenCb { get; set; } = null!;
        public DateTime NgaySinh { get; set; }
        public bool GioiTinh { get; set; }
        public string Email { get; set; } = null!;
        public string PassWords { get; set; } = null!;
        public string? Sdt { get; set; }
        public string? MaNganh { get; set; }
        public string? MaQuyen { get; set; }

        public virtual Nganh? MaNganhNavigation { get; set; }
        public virtual Quyen? MaQuyenNavigation { get; set; }
        public virtual ICollection<BaoCaoTuan> BaoCaoTuans { get; set; }
        public virtual ICollection<BaoVeLuanVan> BaoVeLuanVans { get; set; }
        public virtual ICollection<HuongDan> HuongDans { get; set; }
        public virtual ICollection<ThamGium> ThamGia { get; set; }
    }
}
