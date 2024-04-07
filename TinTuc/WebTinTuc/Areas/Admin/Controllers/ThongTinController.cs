using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebTinTuc.Areas.Admin.Controllers
{
    public class ThongTinController : Controller
    {
        // GET: Admin/ThongTin
        public ActionResult GioiThieu()
        {
            return View();
        }

        public ActionResult LienHe()
        {
            return View();
        }
    }
}