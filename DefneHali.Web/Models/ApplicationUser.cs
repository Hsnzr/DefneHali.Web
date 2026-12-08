using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.ComponentModel.DataAnnotations;

namespace DefneHali.Web.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required, StringLength(100)]
        public string AdSoyad { get; set; }

        public bool Aktif { get; set; } = true;

        public DateTime KayitTarihi { get; set; } = DateTime.Now;

        public DateTime? SonGirisTarihi { get; set; }
    }
}