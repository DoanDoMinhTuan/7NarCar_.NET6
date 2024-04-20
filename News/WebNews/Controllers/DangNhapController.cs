using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebNews.Models;
namespace WebNews.Controllers
{
    public class DangNhapController : Controller
    {
        private readonly SignInManager<IdentityUser> _signInManager;

        public DangNhapController(SignInManager<IdentityUser> signInManager)
        {
            _signInManager = signInManager;
        }

        [HttpGet]
        public ActionResult DangNhap()
        {
            return View();
        }


        [HttpPost]
        public async Task<ActionResult> DangNhap(NguoiDung model)
        {
            var result = await _signInManager.PasswordSignInAsync(model.TaiKhoan, model.MatKhau, false, lockoutOnFailure: false);

            // Lưu thông tin đăng nhập vào session
            HttpContext.Session.SetString("TaiKhoan", model.TaiKhoan);




            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Home");
            }

                return View();

          
        }
    }
}
