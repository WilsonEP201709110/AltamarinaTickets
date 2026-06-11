namespace Altamarina.Models.Entities
{
    public class Ticket
    {
        public int Id { get; set; }

        public string Titulo { get; set; }

        public string? Descripcion { get; set; }

        public string Tipo { get; set; }

        public string Aplicacion { get; set; }

        public int Prioridad { get; set; }

        public string Estado { get; set; }

        public DateTime CreadoEn { get; set; }

        public DateTime ActualizadoEn { get; set; }

        public int CreadoPor { get; set; }

        public int? AsignadoA { get; set; }

        public Usuario UsuarioCreador { get; set; } = null!;

        public Usuario? UsuarioAsignado { get; set; }

        public ICollection<Comentario> Comentarios { get; set; } = [];
    }
}
