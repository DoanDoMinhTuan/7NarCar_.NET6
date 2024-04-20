using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using WebNews.Models;

namespace WebNews.Controllers
{
    public class HomeController : Controller
    {
        private readonly Data_NewsContext _context;

        public HomeController(Data_NewsContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            List<DanhMuc> danhMuc = _context.DanhMucs.Include(n => n.ChuDes).Where(n => n.HienThi == true).OrderBy(n => n.ThuTuHienThi).ToList();
            ViewBag.DanhMuc = danhMuc;

            // Hiển thị danh sách bài viết
            var listBaiViet = _context.BaiViets.Include(tk => tk.NguoiDung).Include(bv => bv.ChuDe).Where(n => n.TrangThai == 0).Take(6).ToList();
            return View(listBaiViet);
        }

        public ActionResult Menu()
        {
            var listDanhMuc = _context.DanhMucs.ToList();
            return PartialView(listDanhMuc);
        }
    }
}
