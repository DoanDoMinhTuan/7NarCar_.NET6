using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebTinTuc.Models;

namespace WebTinTuc.Areas.Admin.Controllers
{
    public class HomeController : Controller
    {
        MobifoneContext db = new MobifoneContext();

        // GET: Admin/Home
        public ActionResult Index()
        {

            ViewBag.BaiVietMoi = db.BaiViets.Where(n => n.TrangThai == 0).ToList().OrderByDescending(n => n.MaBaiViet).Take(10);
            ViewBag.BaiVietLuotXem = db.BaiViets.Where(n => n.TrangThai == 0).ToList().OrderByDescending(n => n.LuotXem).Take(10);
            ViewBag.BaiVietLuotThich = db.BaiViets.Where(n => n.TrangThai == 0).ToList().OrderByDescending(n => n.LuotThich).Take(10);
            ViewBag.BaiVietBinhLuan = db.BaiViets.Where(n => n.TrangThai == 0).ToList().OrderByDescending(n => n.BinhLuan).Take(10);
            return View();
        }
    }
}