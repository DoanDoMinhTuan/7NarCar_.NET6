using Microsoft.AspNetCore.Mvc;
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
            //var listBaiViet = _context.Ba
            return View();
        }
    }
}
