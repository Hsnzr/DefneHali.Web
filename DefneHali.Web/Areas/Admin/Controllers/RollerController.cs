using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Microsoft.AspNet.Identity.EntityFramework;
using DefneHali.Web.Infrastructure;
using DefneHali.Web.Models;

namespace DefneHali.Web.Areas.Admin.Controllers
{
    [PermissionAuthorize(Yetkiler.RolView)]
    public class RollerController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index()
        {
            return View(db.Roles.ToList());
        }

        [PermissionAuthorize(Yetkiler.RolCreate)]
        public ActionResult Ekle() => View();

        [HttpPost, PermissionAuthorize(Yetkiler.RolCreate)]
        [ValidateAntiForgeryToken]
        public ActionResult Ekle(string rolAdi)
        {
            if (!string.IsNullOrWhiteSpace(rolAdi) && !db.Roles.Any(r => r.Name == rolAdi))
            {
                db.Roles.Add(new IdentityRole { Name = rolAdi });
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [PermissionAuthorize(Yetkiler.RolEdit)]
        public ActionResult Izinler(string id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var rol = db.Roles.Find(id);
            if (rol == null) return HttpNotFound();

            var tumIzinler = db.Izinler.OrderBy(i => i.Grup).ThenBy(i => i.Ad).ToList();
            ViewBag.RolAdi = rol.Name;
            ViewBag.RolId = rol.Id;
            ViewBag.SeciliIzinler = db.RolIzinleri
                .Where(r => r.RolId == id).Select(r => r.IzinId).ToList();
            return View(tumIzinler);
        }

        [HttpPost, PermissionAuthorize(Yetkiler.RolEdit)]
        [ValidateAntiForgeryToken]
        public ActionResult Izinler(string id, int[] izinIds)
        {
            var mevcut = db.RolIzinleri.Where(r => r.RolId == id).ToList();
            db.RolIzinleri.RemoveRange(mevcut);
            db.SaveChanges();

            if (izinIds != null)
            {
                foreach (var izinId in izinIds)
                    db.RolIzinleri.Add(new RolIzin { RolId = id, IzinId = izinId });
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [HttpPost, PermissionAuthorize(Yetkiler.RolDelete)]
        [ValidateAntiForgeryToken]
        public ActionResult Sil(string id)
        {
            var rol = db.Roles.Find(id);
            if (rol != null && rol.Name != "SuperAdmin")
            {
                db.Roles.Remove(rol);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}