using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using DefneHali.Web.Infrastructure;
using DefneHali.Web.Models;

namespace DefneHali.Web.Areas.Admin.Controllers
{
    [PermissionAuthorize(Yetkiler.IcerikView)]
    public class ReferanslarController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index()
        {
            return View(db.Referanslar.OrderBy(r => r.Sira).ToList());
        }

        [PermissionAuthorize(Yetkiler.IcerikEdit)]
        public ActionResult Ekle() => View();

        [HttpPost, PermissionAuthorize(Yetkiler.IcerikEdit)]
        [ValidateAntiForgeryToken]
        public ActionResult Ekle(Referans model, HttpPostedFileBase resim)
        {
            if (ModelState.IsValid)
            {
                if (resim != null && resim.ContentLength > 0)
                {
                    var klasor = Server.MapPath("~/Uploads/Referanslar");
                    if (!Directory.Exists(klasor)) Directory.CreateDirectory(klasor);
                    var dosyaAdi = System.Guid.NewGuid() + Path.GetExtension(resim.FileName);
                    resim.SaveAs(Path.Combine(klasor, dosyaAdi));
                    model.ResimUrl = "/Uploads/Referanslar/" + dosyaAdi;
                }
                db.Referanslar.Add(model);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [PermissionAuthorize(Yetkiler.IcerikEdit)]
        public ActionResult Duzenle(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var r = db.Referanslar.Find(id);
            if (r == null) return HttpNotFound();
            return View(r);
        }

        [HttpPost, PermissionAuthorize(Yetkiler.IcerikEdit)]
        [ValidateAntiForgeryToken]
        public ActionResult Duzenle(Referans model, HttpPostedFileBase resim)
        {
            if (ModelState.IsValid)
            {
                if (resim != null && resim.ContentLength > 0)
                {
                    var klasor = Server.MapPath("~/Uploads/Referanslar");
                    if (!Directory.Exists(klasor)) Directory.CreateDirectory(klasor);
                    var dosyaAdi = System.Guid.NewGuid() + Path.GetExtension(resim.FileName);
                    resim.SaveAs(Path.Combine(klasor, dosyaAdi));
                    model.ResimUrl = "/Uploads/Referanslar/" + dosyaAdi;
                }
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
            var r = db.Referanslar.Find(id);
            if (r != null) { db.Referanslar.Remove(r); db.SaveChanges(); }
            return RedirectToAction("Index");
        }
    }
}