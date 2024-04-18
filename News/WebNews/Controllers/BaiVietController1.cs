using Microsoft.AspNetCore.Mvc;
using WebNews.Models;

namespace WebNews.Controllers
{
    public class BaiVietController1 : Controller
    {
        private readonly Data_TinTuc_MobifoneContext _context;

        public BaiVietController1(Data_TinTuc_MobifoneContext context)
        {
            _context = context;
        }

        // Xem danh sách bài viết mới
        public IActionResult BaiVietMoi()
        {
            return View();
        }
    }
}
