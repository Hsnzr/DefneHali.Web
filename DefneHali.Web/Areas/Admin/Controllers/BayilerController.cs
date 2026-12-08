using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using DefneHali.Web.Infrastructure;
using DefneHali.Web.Models;

namespace DefneHali.Web.Areas.Admin.Controllers
{
    [PermissionAuthorize(Yetkiler.IcerikView)]
    public class BayilerController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index() =>
            View(db.Bayiler.OrderBy(b => b.Ad).ToList());

        [PermissionAuthorize(Yetkiler.IcerikEdit)]
        public ActionResult Ekle() => View();

        [HttpPost, PermissionAuthorize(Yetkiler.IcerikEdit)]
        [ValidateAntiForgeryToken]
        public ActionResult Ekle(Bayi model)
        {
            if (ModelState.IsValid)
            {
                db.Bayiler.Add(model);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [PermissionAuthorize(Yetkiler.IcerikEdit)]
        public ActionResult Duzenle(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var b = db.Bayiler.Find(id);
            if (b == null) return HttpNotFound();
            return View(b);
        }

        [HttpPost, PermissionAuthorize(Yetkiler.IcerikEdit)]
        [ValidateAntiForgeryToken]
        public ActionResult Duzenle(Bayi model)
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
            var b = db.Bayiler.Find(id);
            if (b != null) { db.Bayiler.Remove(b); db.SaveChanges(); }
            return RedirectToAction("Index");
        }
    }
}