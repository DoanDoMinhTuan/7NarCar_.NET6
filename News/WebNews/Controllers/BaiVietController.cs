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
            List<BaiViet> baiViet = _context.BaiViets.Include(n=>n.ChuDe).Include(n=>n.NguoiDung).ToList();
            return View(baiViet);
        }
    }
}
