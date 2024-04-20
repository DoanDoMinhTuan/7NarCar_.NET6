using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebNews.Models;

namespace WebNews.Controllers
{
    public class DanhMucController : Controller
    {
        private readonly Data_TinTuc_MobifoneContext _context;

        public DanhMucController(Data_TinTuc_MobifoneContext context)
        {
            _context = context;
        }


        public IActionResult DanhMuc_Par()
        {
            List<DanhMuc> danhMuc = _context.DanhMucs.Include(n=>n.ChuDes).ToList();
            return View(danhMuc);
        }
    }
}
