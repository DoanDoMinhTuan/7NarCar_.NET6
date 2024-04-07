using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebTinTuc.Models;

namespace WebTinTuc.Areas.Admin.Controllers
{
    public class ChuDeController : Controller
    {
        MobifoneContext db = new MobifoneContext();

        // GET: Admin/ChuDe
        public ActionResult Index()
        {
            return View();
        }

        // Bài viết mới theo chủ đề
        public ActionResult BaiVietMoiTheoChuDe(int iMaChuDe)
        {
            ViewBag.BaiViet = db.BaiViets.Where(n => n.MaChuDe == iMaChuDe & n.TrangThai == 0).ToList().OrderByDescending(n => n.NgayDang);
            var chuDe = db.ChuDes.SingleOrDefault(n => n.MaChuDe == iMaChuDe);
            // Cộng lượt xem khi xem chi tiết
            chuDe.LuotXem++;
            db.SaveChanges();
            return View(chuDe);
        }
    }
}