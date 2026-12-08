namespace DefneHali.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.IletisimMesajis",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AdSoyad = c.String(nullable: false, maxLength: 100),
                        Email = c.String(nullable: false, maxLength: 100),
                        Telefon = c.String(maxLength: 20),
                        Mesaj = c.String(nullable: false, maxLength: 2000),
                        OlusturmaTarihi = c.DateTime(nullable: false),
                        Okundu = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Izins",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Kod = c.String(nullable: false, maxLength: 100),
                        Ad = c.String(nullable: false, maxLength: 200),
                        Grup = c.String(maxLength: 100),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.RolIzins",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RolId = c.String(),
                        IzinId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Izins", t => t.IzinId, cascadeDelete: true)
                .Index(t => t.IzinId);
            
            CreateTable(
                "dbo.LogKaydis",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Seviye = c.String(),
                        Mesaj = c.String(),
                        Detay = c.String(),
                        Kullanici = c.String(),
                        Tarih = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.AspNetRoles",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Name = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "RoleNameIndex");
            
            CreateTable(
                "dbo.AspNetUserRoles",
                c => new
                    {
                        UserId = c.String(nullable: false, maxLength: 128),
                        RoleId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.UserId, t.RoleId })
                .ForeignKey("dbo.AspNetRoles", t => t.RoleId, cascadeDelete: true)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId)
                .Index(t => t.RoleId);
            
            CreateTable(
                "dbo.SiteSettings",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SiteBasligi = c.String(maxLength: 200),
                        SiteAciklamasi = c.String(maxLength: 500),
                        MetaAciklama = c.String(maxLength: 500),
                        MetaAnahtarKelimeler = c.String(maxLength: 500),
                        GoogleAnalyticsId = c.String(maxLength: 50),
                        LogoUrl = c.String(maxLength: 500),
                        FaviconUrl = c.String(maxLength: 500),
                        Telefon = c.String(maxLength: 50),
                        WhatsApp = c.String(maxLength: 50),
                        Email = c.String(maxLength: 200),
                        Adres = c.String(maxLength: 500),
                        CalismaSaatleri = c.String(maxLength: 200),
                        Facebook = c.String(maxLength: 300),
                        Instagram = c.String(maxLength: 300),
                        Twitter = c.String(maxLength: 300),
                        YouTube = c.String(maxLength: 300),
                        LinkedIn = c.String(maxLength: 300),
                        SmtpHost = c.String(maxLength: 200),
                        SmtpPort = c.Int(),
                        SmtpKullanici = c.String(maxLength: 200),
                        SmtpSifre = c.String(maxLength: 200),
                        SmtpSsl = c.Boolean(nullable: false),
                        GonderenEmail = c.String(maxLength: 200),
                        BildirimEmail = c.String(maxLength: 200),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Teklifs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AdSoyad = c.String(nullable: false, maxLength: 100),
                        Telefon = c.String(nullable: false, maxLength: 20),
                        Email = c.String(maxLength: 100),
                        Mesaj = c.String(maxLength: 2000),
                        OlusturmaTarihi = c.DateTime(nullable: false),
                        Durum = c.String(),
                        IsleyenKullaniciId = c.String(),
                        IslemTarihi = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.AspNetUsers",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        AdSoyad = c.String(),
                        Aktif = c.Boolean(nullable: false),
                        KayitTarihi = c.DateTime(nullable: false),
                        SonGirisTarihi = c.DateTime(),
                        Email = c.String(maxLength: 256),
                        EmailConfirmed = c.Boolean(nullable: false),
                        PasswordHash = c.String(),
                        SecurityStamp = c.String(),
                        PhoneNumber = c.String(),
                        PhoneNumberConfirmed = c.Boolean(nullable: false),
                        TwoFactorEnabled = c.Boolean(nullable: false),
                        LockoutEndDateUtc = c.DateTime(),
                        LockoutEnabled = c.Boolean(nullable: false),
                        AccessFailedCount = c.Int(nullable: false),
                        UserName = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.UserName, unique: true, name: "UserNameIndex");
            
            CreateTable(
                "dbo.AspNetUserClaims",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(nullable: false, maxLength: 128),
                        ClaimType = c.String(),
                        ClaimValue = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.AspNetUserLogins",
                c => new
                    {
                        LoginProvider = c.String(nullable: false, maxLength: 128),
                        ProviderKey = c.String(nullable: false, maxLength: 128),
                        UserId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.LoginProvider, t.ProviderKey, t.UserId })
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AspNetUserRoles", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserLogins", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserClaims", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserRoles", "RoleId", "dbo.AspNetRoles");
            DropForeignKey("dbo.RolIzins", "IzinId", "dbo.Izins");
            DropIndex("dbo.AspNetUserLogins", new[] { "UserId" });
            DropIndex("dbo.AspNetUserClaims", new[] { "UserId" });
            DropIndex("dbo.AspNetUsers", "UserNameIndex");
            DropIndex("dbo.AspNetUserRoles", new[] { "RoleId" });
            DropIndex("dbo.AspNetUserRoles", new[] { "UserId" });
            DropIndex("dbo.AspNetRoles", "RoleNameIndex");
            DropIndex("dbo.RolIzins", new[] { "IzinId" });
            DropTable("dbo.AspNetUserLogins");
            DropTable("dbo.AspNetUserClaims");
            DropTable("dbo.AspNetUsers");
            DropTable("dbo.Teklifs");
            DropTable("dbo.SiteSettings");
            DropTable("dbo.AspNetUserRoles");
            DropTable("dbo.AspNetRoles");
            DropTable("dbo.LogKaydis");
            DropTable("dbo.RolIzins");
            DropTable("dbo.Izins");
            DropTable("dbo.IletisimMesajis");
        }
    }
}
