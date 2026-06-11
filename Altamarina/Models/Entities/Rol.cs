namespace Altamarina.Models.Entities
{
    public class Rols
    {
        public int Id { get; set; }

        public string Rol { get; set; } = null;

        public ICollection<Usuario> Users { get; set; } = [];
    }
}
