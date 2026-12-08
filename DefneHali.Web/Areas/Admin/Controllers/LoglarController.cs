using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using DefneHali.Web.Infrastructure;
using DefneHali.Web.Models;

namespace DefneHali.Web.Areas.Admin.Controllers
{
    [PermissionAuthorize(Yetkiler.LogView)]
    public class LoglarController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index()
        {
            return View(db.LogKayitlari.OrderByDescending(l => l.Tarih).Take(500).ToList());
        }
    }
}