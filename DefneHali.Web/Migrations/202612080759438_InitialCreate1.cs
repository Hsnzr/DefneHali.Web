namespace DefneHali.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate1 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Bayis",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ad = c.String(),
                        Sehir = c.String(),
                        Adres = c.String(),
                        Telefon = c.String(),
                        Email = c.String(),
                        Enlem = c.Double(),
                        Boylam = c.Double(),
                        Aktif = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.EmailLogs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Alici = c.String(),
                        Konu = c.String(),
                        Govde = c.String(),
                        Basarili = c.Boolean(nullable: false),
                        Hata = c.String(),
                        Tarih = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Kategoris",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ad = c.String(),
                        Slug = c.String(),
                        Sira = c.Int(nullable: false),
                        Aktif = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Uruns",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        KategoriId = c.Int(nullable: false),
                        Ad = c.String(),
                        Slug = c.String(),
                        KisaAciklama = c.String(),
                        UzunAciklama = c.String(),
                        Olculer = c.String(),
                        Malzeme = c.String(),
                        HavYuksekligi = c.String(),
                        IlmekSikligi = c.String(),
                        KullanimAlani = c.String(),
                        Bakim = c.String(),
                        Fiyat = c.Decimal(precision: 18, scale: 2),
                        OndeCikan = c.Boolean(nullable: false),
                        Aktif = c.Boolean(nullable: false),
                        OlusturmaTarihi = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Kategoris", t => t.KategoriId)
                .Index(t => t.KategoriId);
            
            CreateTable(
                "dbo.UrunResims",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UrunId = c.Int(nullable: false),
                        ResimUrl = c.String(),
                        Alt = c.String(),
                        Sira = c.Int(nullable: false),
                        AnaResim = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Uruns", t => t.UrunId, cascadeDelete: true)
                .Index(t => t.UrunId);
            
            CreateTable(
                "dbo.KurumsalReferans",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        KurumAdi = c.String(),
                        AltBaslik = c.String(),
                        Ikon = c.String(),
                        Sira = c.Int(nullable: false),
                        Aktif = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.MusteriYorumus",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Yorum = c.String(),
                        AdSoyad = c.String(),
                        Unvan = c.String(),
                        Sira = c.Int(nullable: false),
                        Aktif = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Referans",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Baslik = c.String(),
                        Tur = c.String(),
                        Meta = c.String(),
                        Aciklama = c.String(),
                        ResimUrl = c.String(),
                        Sira = c.Int(nullable: false),
                        Aktif = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.SayfaIceriks",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SayfaKodu = c.String(),
                        Baslik = c.String(),
                        Icerik = c.String(),
                        ResimUrl = c.String(),
                        Aktif = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Sliders",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Baslik = c.String(),
                        AltBaslik = c.String(),
                        ResimUrl = c.String(),
                        ButonYazi = c.String(),
                        ButonLink = c.String(),
                        Sira = c.Int(nullable: false),
                        Aktif = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            AlterColumn("dbo.AspNetUsers", "AdSoyad", c => c.String(nullable: false, maxLength: 100));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.UrunResims", "UrunId", "dbo.Uruns");
            DropForeignKey("dbo.Uruns", "KategoriId", "dbo.Kategoris");
            DropIndex("dbo.UrunResims", new[] { "UrunId" });
            DropIndex("dbo.Uruns", new[] { "KategoriId" });
            AlterColumn("dbo.AspNetUsers", "AdSoyad", c => c.String());
            DropTable("dbo.Sliders");
            DropTable("dbo.SayfaIceriks");
            DropTable("dbo.Referans");
            DropTable("dbo.MusteriYorumus");
            DropTable("dbo.KurumsalReferans");
            DropTable("dbo.UrunResims");
            DropTable("dbo.Uruns");
            DropTable("dbo.Kategoris");
            DropTable("dbo.EmailLogs");
            DropTable("dbo.Bayis");
        }
    }
}
