using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebTinTuc.Models;

namespace WebTinTuc.Areas.Admin.Controllers
{
    public class BaiVietController : Controller
    {
        MobifoneContext db = new MobifoneContext();

        public ActionResult BaivietMoi()
        {
            ViewBag.BaiVietMoi = db.BaiViets.Where(n => n.TrangThai == 0).ToList().OrderByDescending(n => n.MaBaiViet);
            return View();
        }

        // Xem chi tiết bài viết
        public ActionResult XemChiTietBaiViet(int iMaBaiviet)
        {
            var baiViet = db.BaiViets.SingleOrDefault(n => n.MaBaiViet == iMaBaiviet);
            baiViet.LuotXem += 1;
            db.SaveChanges();
            // Hiển thị bình luận
            ViewBag.BinhLuan = db.BinhLuans.Where(n => n.MaBaiViet == iMaBaiviet).OrderBy(n => n.MaBinhLuan).ToList();
            // hiển thị danh sách người like
            ViewBag.Like = db.LuotThiches.Where(n => n.MaBaiViet == iMaBaiviet).ToList();
            // Hiển thị danh sách bài viết liên quan
            ViewBag.BaiVietLienQuan = db.BaiViets.Where(n => n.TrangThai == 0).ToList();

            return View(baiViet);
        }
    }
}