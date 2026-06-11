using System.Data;

namespace Altamarina.Models.Entities
{
    public class Usuario
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public int RolId { get; set; }

        public bool Activo { get; set; }

        public DateTime CreadoEn { get; set; }

        public Rols Role { get; set; } = null!;
    }
}
