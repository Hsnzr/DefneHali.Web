using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using DefneHali.Web.Infrastructure;
using DefneHali.Web.Models;

namespace DefneHali.Web.Areas.Admin.Controllers
{
    [PermissionAuthorize(Yetkiler.AyarView)]
    public class AyarlarController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index()
        {
            var ayar = db.SiteSettings.FirstOrDefault();
            if (ayar == null)
            {
                ayar = new SiteSetting
                {
                    SiteBasligi = "Defne Halı",
                    MetaAciklama = "Antalya merkezli Defne Halı; konut, otel ve ofis projeleri için modern, klasik ve özel ölçü halı çözümleri sunar.",
                    Telefon = "+90 (242) 324 18 90",
                    WhatsApp = "+90 532 418 90 24",
                    Email = "info@defnehali.com.tr",
                    Adres = "Aspendos Bulvarı No: 142, Muratpaşa, Antalya",
                    CalismaSaatleri = "Pzt–Cmt 09:00–19:00"
                };
                db.SiteSettings.Add(ayar);
                db.SaveChanges();
            }
            return View(ayar);
        }

        [HttpPost, PermissionAuthorize(Yetkiler.AyarEdit)]
        [ValidateAntiForgeryToken]
        public ActionResult Index(SiteSetting model)
        {
            if (ModelState.IsValid)
            {
                var ayar = db.SiteSettings.FirstOrDefault();
                if (ayar != null)
                {
                    ayar.SiteBasligi = model.SiteBasligi;
                    ayar.SiteAciklamasi = model.SiteAciklamasi;
                    ayar.MetaAciklama = model.MetaAciklama;
                    ayar.MetaAnahtarKelimeler = model.MetaAnahtarKelimeler;
                    ayar.GoogleAnalyticsId = model.GoogleAnalyticsId;
                    ayar.LogoUrl = model.LogoUrl;
                    ayar.FaviconUrl = model.FaviconUrl;
                    ayar.Telefon = model.Telefon;
                    ayar.WhatsApp = model.WhatsApp;
                    ayar.Email = model.Email;
                    ayar.Adres = model.Adres;
                    ayar.CalismaSaatleri = model.CalismaSaatleri;
                    ayar.Facebook = model.Facebook;
                    ayar.Instagram = model.Instagram;
                    ayar.Twitter = model.Twitter;
                    ayar.YouTube = model.YouTube;
                    ayar.LinkedIn = model.LinkedIn;
                    ayar.SmtpHost = model.SmtpHost;
                    ayar.SmtpPort = model.SmtpPort;
                    ayar.SmtpKullanici = model.SmtpKullanici;
                    ayar.SmtpSifre = model.SmtpSifre;
                    ayar.SmtpSsl = model.SmtpSsl;
                    ayar.GonderenEmail = model.GonderenEmail;
                    ayar.BildirimEmail = model.BildirimEmail;
                    db.SaveChanges();
                    ViewBag.Basari = "Ayarlar kaydedildi.";
                }
            }
            return View(model);
        }
    }
}