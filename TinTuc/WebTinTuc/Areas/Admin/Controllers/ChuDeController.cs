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
    }
}