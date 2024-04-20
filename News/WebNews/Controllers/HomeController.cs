using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebNews.Models;

namespace WebNews.Controllers
{
    public class HomeController : Controller
    {
        private readonly Data_TinTuc_MobifoneContext _context;

        public HomeController(Data_TinTuc_MobifoneContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Hiển thị danh sách bài viết
            var listBaiViet = _context.BaiViets.Include(tk => tk.NguoiDung).Include(bv => bv.ChuDe).Where(n => n.TrangThai == 1).Take(6).ToList();
            return View(listBaiViet);
        }


        public ActionResult Menu()
        {
            var listDanhMuc = _context.DanhMucs.ToList();
            return PartialView(listDanhMuc);
        }
    }
}
