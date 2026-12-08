using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using DefneHali.Web.Infrastructure;
using DefneHali.Web.Models;

namespace DefneHali.Web.Areas.Admin.Controllers
{
    [PermissionAuthorize(Yetkiler.TeklifView)]
    public class TekliflerController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index()
        {
            return View(db.Teklifler.OrderByDescending(t => t.OlusturmaTarihi).ToList());
        }

        public ActionResult Detay(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var teklif = db.Teklifler.Find(id);
            if (teklif == null) return HttpNotFound();
            return View(teklif);
        }

        [HttpPost, PermissionAuthorize(Yetkiler.TeklifEdit)]
        [ValidateAntiForgeryToken]
        public ActionResult DurumGuncelle(int id, string durum)
        {
            var teklif = db.Teklifler.Find(id);
            if (teklif != null)
            {
                teklif.Durum = durum;
                teklif.IslemTarihi = DateTime.Now;
                teklif.IsleyenKullaniciId = db.Users
                    .FirstOrDefault(u => u.UserName == User.Identity.Name)?.Id;
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [HttpPost, PermissionAuthorize(Yetkiler.TeklifDelete)]
        [ValidateAntiForgeryToken]
        public ActionResult Sil(int id)
        {
            var teklif = db.Teklifler.Find(id);
            if (teklif != null) { db.Teklifler.Remove(teklif); db.SaveChanges(); }
            return RedirectToAction("Index");
        }
    }
}