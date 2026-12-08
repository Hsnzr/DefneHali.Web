using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using DefneHali.Web.Infrastructure;
using DefneHali.Web.Models;

namespace DefneHali.Web.Areas.Admin.Controllers
{
    [PermissionAuthorize(Yetkiler.MesajView)]
    public class MesajlarController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index()
        {
            return View(db.IletisimMesajlari.OrderByDescending(m => m.OlusturmaTarihi).ToList());
        }

        public ActionResult Detay(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var mesaj = db.IletisimMesajlari.Find(id);
            if (mesaj == null) return HttpNotFound();
            mesaj.Okundu = true;
            db.SaveChanges();
            return View(mesaj);
        }

        [HttpPost, PermissionAuthorize(Yetkiler.MesajDelete)]
        [ValidateAntiForgeryToken]
        public ActionResult Sil(int id)
        {
            var mesaj = db.IletisimMesajlari.Find(id);
            if (mesaj != null) { db.IletisimMesajlari.Remove(mesaj); db.SaveChanges(); }
            return RedirectToAction("Index");
        }
    }
}