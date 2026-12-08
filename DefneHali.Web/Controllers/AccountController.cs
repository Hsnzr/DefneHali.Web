using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using DefneHali.Web.Models;

namespace DefneHali.Web.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private ApplicationSignInManager _signInManager;
        private ApplicationUserManager _userManager;

        public AccountController() { }

        public AccountController(ApplicationUserManager userManager, ApplicationSignInManager signInManager)
        {
            UserManager = userManager;
            SignInManager = signInManager;
        }

        public ApplicationSignInManager SignInManager
        {
            get { return _signInManager ?? HttpContext.GetOwinContext().Get<ApplicationSignInManager>(); }
            private set { _signInManager = value; }
        }

        public ApplicationUserManager UserManager
        {
            get { return _userManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>(); }
            private set { _userManager = value; }
        }

        // ============ LOGIN / LOGOUT ============

        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginViewModel model, string returnUrl)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await SignInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, shouldLockout: false);
            switch (result)
            {
                case SignInStatus.Success:
                    return RedirectToLocal(returnUrl);
                case SignInStatus.LockedOut:
                    ModelState.AddModelError("", "Hesabınız geçici olarak kilitlendi. Lütfen daha sonra tekrar deneyin.");
                    return View(model);
                case SignInStatus.Failure:
                default:
                    ModelState.AddModelError("", "E-posta veya şifre hatalı.");
                    return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            HttpContext.GetOwinContext().Authentication.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
            return RedirectToAction("Login", "Account", new { area = "" });
        }

        // ============ PROFİL ============

        public ActionResult Profil()
        {
            var user = UserManager.FindByName(User.Identity.Name);
            if (user == null) return HttpNotFound();
            return View(user);
        }

        // ============ ŞİFRE DEĞİŞTİR ============

        public ActionResult SifreDegistir()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SifreDegistir(SifreDegistirViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await UserManager.ChangePasswordAsync(User.Identity.GetUserId(), model.MevcutSifre, model.YeniSifre);
            if (result.Succeeded)
            {
                TempData["Basari"] = "Şifreniz başarıyla güncellendi.";
                return RedirectToAction("Profil");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error);
            return View(model);
        }

        // ============ HESAP AYARLARI ============

        public ActionResult HesapAyarlari()
        {
            var user = UserManager.FindByName(User.Identity.Name);
            if (user == null) return HttpNotFound();
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult HesapAyarlari(string adSoyad, string email)
        {
            var user = UserManager.FindByName(User.Identity.Name);
            if (user == null) return HttpNotFound();

            user.AdSoyad = adSoyad;

            if (!string.IsNullOrWhiteSpace(email) && email != user.Email)
            {
                user.Email = email;
                user.UserName = email;
            }

            var updateResult = UserManager.Update(user);
            if (updateResult.Succeeded)
            {
                TempData["Basari"] = "Hesap bilgileriniz güncellendi.";
                return RedirectToAction("Profil");
            }

            foreach (var error in updateResult.Errors)
                ModelState.AddModelError("", error);
            return View(user);
        }

        // ============ YARDIMCI ============

        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
        }
    }
}