using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using DefneHali.Web.Infrastructure;
using DefneHali.Web.Models;

namespace DefneHali.Web.Areas.Admin.Controllers
{
    [PermissionAuthorize(Yetkiler.DashboardView)]
    public class DashboardController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index()
        {
            ViewBag.TeklifSayisi = db.Teklifler.Count();
            ViewBag.MesajSayisi = db.IletisimMesajlari.Count(m => !m.Okundu);
            ViewBag.LogSayisi = db.LogKayitlari.Count();
            ViewBag.KullaniciSayisi = db.Users.Count();
            ViewBag.UrunSayisi = db.Urunler.Count();

            ViewBag.SonTeklifler = db.Teklifler
                .OrderByDescending(t => t.OlusturmaTarihi)
                .Take(5).ToList();

            ViewBag.SonMesajlar = db.IletisimMesajlari
                .OrderByDescending(m => m.OlusturmaTarihi)
                .Take(5).ToList();

            return View();
        }
    }
}