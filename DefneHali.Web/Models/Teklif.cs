using System;
using System.ComponentModel.DataAnnotations;

namespace DefneHali.Web.Models
{
    public class Teklif
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string AdSoyad { get; set; }

        [Required, StringLength(20)]
        public string Telefon { get; set; }

        [StringLength(100)]
        public string Email { get; set; }

        [StringLength(2000)]
        public string Mesaj { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public string Durum { get; set; } = "Bekliyor";

        public string IsleyenKullaniciId { get; set; }

        public DateTime? IslemTarihi { get; set; }
    }
}