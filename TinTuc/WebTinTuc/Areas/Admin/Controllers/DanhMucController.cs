using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebTinTuc.Models;

namespace WebTinTuc.Areas.Admin.Controllers
{
    public class DanhMucController : Controller
    {
        MobifoneContext db = new MobifoneContext();

        // GET: Admin/DanhMuc
        public ActionResult Index()
        {
            return View();
        }


        // Chủ đề theo danh mục
        public ActionResult DanhMucChuDe_Par()
        {
            var danhMuc = db.DanhMucs.Where(n=>n.HienThi == true).ToList();
            return PartialView(danhMuc);
        }
    }
}