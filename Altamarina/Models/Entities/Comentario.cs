namespace Altamarina.Models.Entities
{
    public class Comentario
    {
        public int Id { get; set; }

        public int TicketId { get; set; }

        public int CreadoPor { get; set; }

        public string ComentarioTexto { get; set; }

        public DateTime CreadoEn { get; set; }

        public Ticket Ticket { get; set; } = null!;

        public Usuario Usuario { get; set; } = null!;
    }
}
