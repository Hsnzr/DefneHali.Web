using System;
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
    public class UrunlerController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index()
        {
            return View(db.Urunler.Include(u => u.Kategori)
                .OrderByDescending(u => u.OlusturmaTarihi).ToList());
        }

        [PermissionAuthorize(Yetkiler.IcerikEdit)]
        public ActionResult Ekle()
        {
            ViewBag.KategoriId = new SelectList(db.Kategoriler.Where(k => k.Aktif), "Id", "Ad");
            return View();
        }

        [HttpPost, PermissionAuthorize(Yetkiler.IcerikEdit)]
        [ValidateAntiForgeryToken]
        public ActionResult Ekle(Urun model, HttpPostedFileBase anaResim)
        {
            if (ModelState.IsValid)
            {
                model.OlusturmaTarihi = DateTime.Now;
                db.Urunler.Add(model);
                db.SaveChanges();

                if (anaResim != null && anaResim.ContentLength > 0)
                {
                    var klasor = Server.MapPath("~/Uploads/Urunler");
                    if (!Directory.Exists(klasor)) Directory.CreateDirectory(klasor);
                    var dosyaAdi = Guid.NewGuid() + Path.GetExtension(anaResim.FileName);
                    anaResim.SaveAs(Path.Combine(klasor, dosyaAdi));
                    db.UrunResimleri.Add(new UrunResim
                    {
                        UrunId = model.Id,
                        ResimUrl = "/Uploads/Urunler/" + dosyaAdi,
                        Alt = model.Ad,
                        AnaResim = true,
                        Sira = 0
                    });
                    db.SaveChanges();
                }
                return RedirectToAction("Index");
            }
            ViewBag.KategoriId = new SelectList(db.Kategoriler.Where(k => k.Aktif), "Id", "Ad", model.KategoriId);
            return View(model);
        }

        [PermissionAuthorize(Yetkiler.IcerikEdit)]
        public ActionResult Duzenle(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var urun = db.Urunler.Find(id);
            if (urun == null) return HttpNotFound();
            ViewBag.KategoriId = new SelectList(db.Kategoriler, "Id", "Ad", urun.KategoriId);
            ViewBag.Resimler = db.UrunResimleri.Where(r => r.UrunId == id).ToList();
            return View(urun);
        }

        [HttpPost, PermissionAuthorize(Yetkiler.IcerikEdit)]
        [ValidateAntiForgeryToken]
        public ActionResult Duzenle(Urun model)
        {
            if (ModelState.IsValid)
            {
                db.Entry(model).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.KategoriId = new SelectList(db.Kategoriler, "Id", "Ad", model.KategoriId);
            return View(model);
        }

        [HttpPost, PermissionAuthorize(Yetkiler.IcerikEdit)]
        [ValidateAntiForgeryToken]
        public ActionResult ResimEkle(int urunId, HttpPostedFileBase resim)
        {
            if (resim != null && resim.ContentLength > 0)
            {
                var klasor = Server.MapPath("~/Uploads/Urunler");
                if (!Directory.Exists(klasor)) Directory.CreateDirectory(klasor);
                var dosyaAdi = Guid.NewGuid() + Path.GetExtension(resim.FileName);
                resim.SaveAs(Path.Combine(klasor, dosyaAdi));
                db.UrunResimleri.Add(new UrunResim
                {
                    UrunId = urunId,
                    ResimUrl = "/Uploads/Urunler/" + dosyaAdi,
                    Sira = db.UrunResimleri.Count(r => r.UrunId == urunId)
                });
                db.SaveChanges();
            }
            return RedirectToAction("Duzenle", new { id = urunId });
        }

        [HttpPost, PermissionAuthorize(Yetkiler.IcerikEdit)]
        [ValidateAntiForgeryToken]
        public ActionResult ResimSil(int id, int urunId)
        {
            var resim = db.UrunResimleri.Find(id);
            if (resim != null) { db.UrunResimleri.Remove(resim); db.SaveChanges(); }
            return RedirectToAction("Duzenle", new { id = urunId });
        }

        [HttpPost, PermissionAuthorize(Yetkiler.IcerikEdit)]
        [ValidateAntiForgeryToken]
        public ActionResult Sil(int id)
        {
            var urun = db.Urunler.Find(id);
            if (urun != null) { db.Urunler.Remove(urun); db.SaveChanges(); }
            return RedirectToAction("Index");
        }
    }
}