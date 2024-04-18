using Microsoft.AspNetCore.Mvc;

namespace WebNews.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }


    }
}
