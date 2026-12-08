using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using DefneHali.Web.Infrastructure;
using DefneHali.Web.Models;

namespace DefneHali.Web.Areas.Admin.Controllers
{
    [PermissionAuthorize(Yetkiler.KullaniciView)]
    public class KullanicilarController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        private UserManager<ApplicationUser> UserManager =>
            new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(db));

        public ActionResult Index()
        {
            var userManager = UserManager;
            var kullanicilar = userManager.Users.ToList();
            ViewBag.Roller = db.Roles.ToList();
            return View(kullanicilar);
        }

        [PermissionAuthorize(Yetkiler.KullaniciCreate)]
        public ActionResult Ekle()
        {
            ViewBag.Roller = db.Roles.ToList();
            return View();
        }

        [HttpPost, PermissionAuthorize(Yetkiler.KullaniciCreate)]
        [ValidateAntiForgeryToken]
        public ActionResult Ekle(string adSoyad, string email, string sifre, string rol)
        {
            if (!string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(sifre))
            {
                var userManager = UserManager;
                var user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    AdSoyad = adSoyad,
                    Aktif = true
                };
                var result = userManager.Create(user, sifre);
                if (result.Succeeded && !string.IsNullOrEmpty(rol))
                    userManager.AddToRole(user.Id, rol);
            }
            return RedirectToAction("Index");
        }

        [PermissionAuthorize(Yetkiler.KullaniciEdit)]
        public ActionResult Duzenle(string id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var user = db.Users.Find(id);
            if (user == null) return HttpNotFound();
            ViewBag.Roller = db.Roles.ToList();
            ViewBag.KullaniciRolleri = UserManager.GetRoles(id);
            return View(user);
        }

        [HttpPost, PermissionAuthorize(Yetkiler.KullaniciEdit)]
        [ValidateAntiForgeryToken]
        public ActionResult Duzenle(string id, string adSoyad, bool aktif, string rol)
        {
            var user = db.Users.Find(id);
            if (user != null)
            {
                user.AdSoyad = adSoyad;
                user.Aktif = aktif;
                db.SaveChanges();

                var userManager = UserManager;
                foreach (var r in userManager.GetRoles(id).ToList())
                    userManager.RemoveFromRole(id, r);
                if (!string.IsNullOrEmpty(rol))
                    userManager.AddToRole(id, rol);
            }
            return RedirectToAction("Index");
        }

        [HttpPost, PermissionAuthorize(Yetkiler.KullaniciDelete)]
        [ValidateAntiForgeryToken]
        public ActionResult Sil(string id)
        {
            var user = db.Users.Find(id);
            if (user != null && user.UserName != User.Identity.Name)
            {
                db.Users.Remove(user);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}