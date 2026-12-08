// Models/RolIzin.cs
namespace DefneHali.Web.Models
{
    public class RolIzin
    {
        public int Id { get; set; }
        public string RolId { get; set; }      // AspNetRoles.Id
        public int IzinId { get; set; }

        public virtual Izin Izin { get; set; }
    }
}