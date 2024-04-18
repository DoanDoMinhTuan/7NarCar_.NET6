using System;
using System.Collections.Generic;

namespace WebNews.Models
{
    public partial class BaoVeLuanVan
    {
        public string MaBvlv { get; set; } = null!;
        public string? MaDeTai { get; set; }
        public string? MaPhong { get; set; }
        public string? MaHoiDong { get; set; }
        public double? DiemKhoaHoc { get; set; }
        public double? DiemNoiDung { get; set; }
        public double? DiemBoCuc { get; set; }
        public double? DiemHinhThucTrinhBay { get; set; }
        public double? DiemCachHanhVan { get; set; }
        public double? DiemChinhTa { get; set; }
        public double? DiemBaoCao { get; set; }
        public double? DiemTraLoiHoiDong { get; set; }
        public double? TongDiem { get; set; }
        public bool? TrangThai { get; set; }
        public string? NoiDungDanhGia { get; set; }
        public string? MaCb { get; set; }

        public virtual CanBo? MaCbNavigation { get; set; }
        public virtual DeTai? MaDeTaiNavigation { get; set; }
        public virtual HoiDong? MaHoiDongNavigation { get; set; }
        public virtual Phong? MaPhongNavigation { get; set; }
    }
}
