// Models/Izin.cs
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DefneHali.Web.Models
{
    public class Izin
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Kod { get; set; }        // "Teklif.View"

        [Required, StringLength(200)]
        public string Ad { get; set; }         // "Teklifleri Görüntüle"

        [StringLength(100)]
        public string Grup { get; set; }       // "Teklifler", "Kullanıcılar"

        public virtual ICollection<RolIzin> RolIzinleri { get; set; }
    }
}