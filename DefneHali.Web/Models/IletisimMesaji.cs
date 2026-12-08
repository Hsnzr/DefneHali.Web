// Models/IletisimMesaji.cs
using System;
using System.ComponentModel.DataAnnotations;

namespace DefneHali.Web.Models
{
    public class IletisimMesaji
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string AdSoyad { get; set; }

        [Required, StringLength(100)]
        public string Email { get; set; }

        [StringLength(20)]
        public string Telefon { get; set; }

        [Required, StringLength(2000)]
        public string Mesaj { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public bool Okundu { get; set; } = false;
    }
}