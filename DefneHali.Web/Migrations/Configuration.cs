namespace DefneHali.Web.Migrations
{
    using DefneHali.Web.Models;
    using Microsoft.AspNet.Identity;
    using Microsoft.AspNet.Identity.EntityFramework;
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<DefneHali.Web.Models.ApplicationDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }
        protected override void Seed(DefneHali.Web.Models.ApplicationDbContext context)
        {
            // 1) Ýzinleri ekle
            foreach (var (kod, ad, grup) in DefneHali.Web.Models.Yetkiler.Tumu)
            {
                if (!context.Izinler.Any(i => i.Kod == kod))
                {
                    context.Izinler.Add(new DefneHali.Web.Models.Izin { Kod = kod, Ad = ad, Grup = grup });
                }
            }
            context.SaveChanges();

            // 2) Rolleri oluþtur
            var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(context));
            var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(context));

            if (!roleManager.RoleExists("SuperAdmin")) roleManager.Create(new IdentityRole("SuperAdmin"));
            if (!roleManager.RoleExists("Admin")) roleManager.Create(new IdentityRole("Admin"));
            if (!roleManager.RoleExists("Editor")) roleManager.Create(new IdentityRole("Editor"));

            // 3) SuperAdmin'e tüm izinleri ver
            var superAdminRole = roleManager.FindByName("SuperAdmin");
            foreach (var izin in context.Izinler.ToList())
            {
                if (!context.RolIzinleri.Any(r => r.RolId == superAdminRole.Id && r.IzinId == izin.Id))
                {
                    context.RolIzinleri.Add(new DefneHali.Web.Models.RolIzin { RolId = superAdminRole.Id, IzinId = izin.Id });
                }
            }

            // Admin'e tüm izinler (SuperAdmin ile ayný baþlangýç)
            var adminRole = roleManager.FindByName("Admin");
            foreach (var izin in context.Izinler.ToList())
            {
                if (!context.RolIzinleri.Any(r => r.RolId == adminRole.Id && r.IzinId == izin.Id))
                {
                    context.RolIzinleri.Add(new DefneHali.Web.Models.RolIzin { RolId = adminRole.Id, IzinId = izin.Id });
                }
            }

            // Editor'e sadece içerik + teklif + mesaj görüntüleme
            var editorRole = roleManager.FindByName("Editor");
            var editorIzinKodlari = new[] {
        DefneHali.Web.Models.Yetkiler.DashboardView,
        DefneHali.Web.Models.Yetkiler.IcerikView,
        DefneHali.Web.Models.Yetkiler.IcerikEdit,
        DefneHali.Web.Models.Yetkiler.TeklifView,
        DefneHali.Web.Models.Yetkiler.MesajView,
    };
            foreach (var kod in editorIzinKodlari)
            {
                var izin = context.Izinler.FirstOrDefault(i => i.Kod == kod);
                if (izin != null && !context.RolIzinleri.Any(r => r.RolId == editorRole.Id && r.IzinId == izin.Id))
                {
                    context.RolIzinleri.Add(new DefneHali.Web.Models.RolIzin { RolId = editorRole.Id, IzinId = izin.Id });
                }
            }
            context.SaveChanges();

            // 4) SuperAdmin kullanýcýsý
            var adminEmail = "admin@defnehali.com.tr";
            var adminUser = userManager.FindByEmail(adminEmail);
            if (adminUser == null)
            {
                var user = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    AdSoyad = "Sistem Yöneticisi",
                    Aktif = true
                };
                var result = userManager.Create(user, "GucluSifre123!");
                if (result.Succeeded)
                    userManager.AddToRole(user.Id, "SuperAdmin");
            }
        }

        //protected override void Seed(DefneHali.Web.Models.ApplicationDbContext context)
        //{
        //    //  This method will be called after migrating to the latest version.

        //    //  You can use the DbSet<T>.AddOrUpdate() helper extension method 
        //    //  to avoid creating duplicate seed data. E.g.
        //    //
        //    //    context.People.AddOrUpdate(
        //    //      p => p.FullName,
        //    //      new Person { FullName = "Andrew Peters" },
        //    //      new Person { FullName = "Brice Lambson" },
        //    //      new Person { FullName = "Rowan Miller" }
        //    //    );
        //    //
        //}
    }
}
