using System;
using System.Collections.Generic;

namespace WebNews.Models
{
    public partial class DanhMuc
    {
        public DanhMuc()
        {
            ChuDes = new HashSet<ChuDe>();
        }

        public int MaDanhMuc { get; set; }
        public string TenDanhMuc { get; set; } = null!;
        public int? SoChuDe { get; set; }
        public bool? HienThi { get; set; }

        public virtual ICollection<ChuDe> ChuDes { get; set; }
    }
}
