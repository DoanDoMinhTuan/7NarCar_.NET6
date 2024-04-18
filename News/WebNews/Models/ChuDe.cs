using System;
using System.Collections.Generic;

namespace WebNews.Models
{
    public partial class ChuDe
    {
        public ChuDe()
        {
            BaiViets = new HashSet<BaiViet>();
        }

        public int MaChuDe { get; set; }
        public string TenChuDe { get; set; } = null!;
        public int? SoBaiViet { get; set; }
        public int? LuotXem { get; set; }
        public int? MaDanhMuc { get; set; }
        public bool? HienThi { get; set; }

        public virtual DanhMuc? MaDanhMucNavigation { get; set; }
        public virtual ICollection<BaiViet> BaiViets { get; set; }
    }
}
