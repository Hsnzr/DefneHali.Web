// Models/Urun.cs
using System;
using System.Collections.Generic;

public class Urun
{
    public int Id { get; set; }
    public int KategoriId { get; set; }
    public string Ad { get; set; }              // "Alara Yün Halı"
    public string Slug { get; set; }
    public string KisaAciklama { get; set; }
    public string UzunAciklama { get; set; }
    public string Olculer { get; set; }         // "160x230 • 200x290 • Özel Ölçü"
    public string Malzeme { get; set; }         // "%100 Doğal Yün & Pamuk Taban"
    public string HavYuksekligi { get; set; }   // "11 mm"
    public string IlmekSikligi { get; set; }    // "480.000 nokta/m²"
    public string KullanimAlani { get; set; }   // "Salon, Oturma Odası, Villa"
    public string Bakim { get; set; }
    public decimal? Fiyat { get; set; }
    public bool OndeCikan { get; set; } = false;
    public bool Aktif { get; set; } = true;
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    public virtual Kategori Kategori { get; set; }
    public virtual ICollection<UrunResim> Resimler { get; set; }
}