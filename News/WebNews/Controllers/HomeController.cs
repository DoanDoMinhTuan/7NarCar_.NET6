using Microsoft.AspNetCore.Mvc;
using WebNews.Models;

namespace WebNews.Controllers
{
    public class HomeController : Controller
    {
        private readonly Database_QuanLyLuanVanContext _context;

        public HomeController(Database_QuanLyLuanVanContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
