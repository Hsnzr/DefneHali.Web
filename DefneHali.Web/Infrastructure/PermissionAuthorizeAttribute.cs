using System.Linq;
using System.Web;
using System.Web.Mvc;
using DefneHali.Web.Models;

namespace DefneHali.Web.Infrastructure
{
    public class PermissionAuthorizeAttribute : AuthorizeAttribute
    {
        private readonly string _izinKodu;

        public PermissionAuthorizeAttribute(string izinKodu)
        {
            _izinKodu = izinKodu;
        }

        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            if (!httpContext.User.Identity.IsAuthenticated) return false;

            var db = new ApplicationDbContext();
            var user = db.Users.FirstOrDefault(u => u.UserName == httpContext.User.Identity.Name);
            if (user == null || !user.Aktif) return false;

            var rolIdleri = user.Roles.Select(r => r.RoleId).ToList();

            var superAdminRol = db.Roles.FirstOrDefault(r => r.Name == "SuperAdmin");
            if (superAdminRol != null && rolIdleri.Contains(superAdminRol.Id)) return true;

            return db.RolIzinleri
                .Where(ri => rolIdleri.Contains(ri.RolId))
                .Join(db.Izinler, ri => ri.IzinId, i => i.Id, (ri, i) => i.Kod)
                .Any(kod => kod == _izinKodu);
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            filterContext.Result = new RedirectResult("~/Account/Login?returnUrl=" +
                filterContext.HttpContext.Request.RawUrl);
        }
    }
}