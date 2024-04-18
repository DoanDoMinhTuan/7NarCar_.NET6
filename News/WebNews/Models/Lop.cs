using System;
using System.Collections.Generic;

namespace WebNews.Models
{
    public partial class Lop
    {
        public Lop()
        {
            SinhViens = new HashSet<SinhVien>();
        }

        public string MaLop { get; set; } = null!;
        public string TenLop { get; set; } = null!;
        public DateTime NienKhoa { get; set; }
        public string? MaNganh { get; set; }

        public virtual Nganh? MaNganhNavigation { get; set; }
        public virtual ICollection<SinhVien> SinhViens { get; set; }
    }
}
