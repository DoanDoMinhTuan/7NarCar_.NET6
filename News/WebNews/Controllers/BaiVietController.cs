using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebNews.Models;

namespace WebNews.Controllers
{
    public class BaiVietController : Controller
    {
        private readonly Data_NewsContext _context;

        public BaiVietController(Data_NewsContext context)
        {
            _context = context;
        }

        public ActionResult DanhSachBaiViet()
        {
            List<BaiViet> baiViet = _context.BaiViets.Include(n => n.ChuDe).Include(n => n.NguoiDung).ToList();
            return View(baiViet);
        }

        // Xem danh sách bài viết theo chủ đề
        public async Task<ActionResult> BaiVietChuDe(int iMaChuDe)
        {
            try
            {
                var chuDe = await _context.ChuDes.FirstOrDefaultAsync(n => n.MaChuDe == iMaChuDe);
                if (chuDe != null)
                {
                    var baiViet = await _context.BaiViets
                                        .Include(n => n.NguoiDung)
                                        .Include(n => n.ChuDe)
                                        .Where(n => n.MaChuDe == iMaChuDe && n.TrangThai == 0)
                                        .OrderByDescending(n => n.MaBaiViet)
                                        .ToListAsync();

                    chuDe.LuotXem++;
                    _context.SaveChanges();

                    ViewBag.ChuDe = chuDe.TenChuDe;

                    return View(baiViet);
                }
                else
                {
                    return NotFound(); // return 404
                }
            }
            catch
            {
                // Rollback
                _context.Database.RollbackTransaction();
                // Return erro 500
                return StatusCode(500, "Đã xảy ra lỗi. vui lòng thử lại");
            }
        }


        // Xem chi tiết bài viết
        public async Task<ActionResult> XemChiTietBaiViet(int iMaBaiViet)
        {
            try
            {
                var baiViet = await _context.BaiViets
                                    .Include(n => n.NguoiDung)
                                    .Include(n => n.ChuDe)
                                    .FirstOrDefaultAsync(n => n.MaBaiViet == iMaBaiViet && n.TrangThai == 0);

                if (baiViet != null)
                {
                    baiViet.LuotXem++;
                    _context.SaveChanges();

                    // Lấy bài viết liền kề trước
                    ViewBag.baiVietTruoc = await _context.BaiViets
                                            .Where(n => n.MaBaiViet < iMaBaiViet && n.MaChuDe == baiViet.MaChuDe && n.TrangThai == 0)
                                            .OrderByDescending(n => n.MaBaiViet)
                                            .FirstOrDefaultAsync();

                    // Lấy bài viết liền kề sau
                    ViewBag.baiVietSau = await _context.BaiViets
                                            .Where(n => n.MaBaiViet > iMaBaiViet && n.MaChuDe == baiViet.MaChuDe && n.TrangThai == 0)
                                            .OrderBy(n => n.MaBaiViet)
                                            .FirstOrDefaultAsync();

                    // Hiển thị bình luận
                    ViewBag.BinhLuan = await _context.BinhLuans
                                            .Include(n=>n.NguoiDung)
                                            .Where(n => n.MaBaiViet == iMaBaiViet)
                                            .OrderBy(n => n.MaBinhLuan)
                                            .ToListAsync();

                    // hiển thị danh sách người like
                    ViewBag.Like = await _context.LuotThiches
                                          .Include(n => n.NguoiDung)
                                         .Where(n => n.MaBaiViet == iMaBaiViet)
                                         .OrderByDescending(n => n.NgayThich)
                                         .ToListAsync();

                    return View(baiViet);
                }
                else
                {
                    // return 404
                    return NotFound();
                }
            }
            catch
            {
                // Rollback
                _context.Database.RollbackTransaction();
                // Return erro 500
                return StatusCode(500, "Đã xảy ra lỗi. vui lòng thử lại");
            }
        }


        // Thêm mới bình luận bài viết
        //public async Task<ActionResult> ThemBinhLuan(int iMaBaiViet)
        //{
        //    try
        //    {
        //        var chuDe = await _context.ChuDes.FirstOrDefaultAsync(n => n.MaChuDe == iMaChuDe);
        //        if (chuDe != null)
        //        {
        //            var baiViet = await _context.BaiViets
        //                                .Include(n => n.NguoiDung)
        //                                .Include(n => n.ChuDe)
        //                                .Where(n => n.MaChuDe == iMaChuDe && n.TrangThai == 0)
        //                                .OrderByDescending(n => n.MaBaiViet)
        //                                .ToListAsync();

        //            chuDe.LuotXem++;
        //            _context.SaveChanges();

        //            ViewBag.ChuDe = chuDe.TenChuDe;

        //            return View(baiViet);
        //        }
        //        else
        //        {
        //            return NotFound(); // return 404
        //        }
        //    }
        //    catch
        //    {
        //        // Rollback
        //        _context.Database.RollbackTransaction();
        //        // Return erro 500
        //        return StatusCode(500, "Đã xảy ra lỗi. vui lòng thử lại");
        //    }
        //}
    }
}
