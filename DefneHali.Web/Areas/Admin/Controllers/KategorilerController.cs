using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using DefneHali.Web.Infrastructure;
using DefneHali.Web.Models;

namespace DefneHali.Web.Areas.Admin.Controllers
{
    [PermissionAuthorize(Yetkiler.IcerikView)]
    public class KategorilerController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index()
        {
            return View(db.Kategoriler.OrderBy(k => k.Sira).ToList());
        }

        [PermissionAuthorize(Yetkiler.IcerikEdit)]
        public ActionResult Ekle() => View();

        [HttpPost, PermissionAuthorize(Yetkiler.IcerikEdit)]
        [ValidateAntiForgeryToken]
        public ActionResult Ekle(Kategori model)
        {
            if (ModelState.IsValid)
            {
                db.Kategoriler.Add(model);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [PermissionAuthorize(Yetkiler.IcerikEdit)]
        public ActionResult Duzenle(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var kategori = db.Kategoriler.Find(id);
            if (kategori == null) return HttpNotFound();
            return View(kategori);
        }

        [HttpPost, PermissionAuthorize(Yetkiler.IcerikEdit)]
        [ValidateAntiForgeryToken]
        public ActionResult Duzenle(Kategori model)
        {
            if (ModelState.IsValid)
            {
                db.Entry(model).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [HttpPost, PermissionAuthorize(Yetkiler.IcerikEdit)]
        [ValidateAntiForgeryToken]
        public ActionResult Sil(int id)
        {
            var kategori = db.Kategoriler.Find(id);
            if (kategori != null)
            {
                db.Kategoriler.Remove(kategori);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}