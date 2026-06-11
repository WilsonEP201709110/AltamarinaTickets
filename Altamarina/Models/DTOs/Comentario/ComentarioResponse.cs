namespace Altamarina.Models.DTOs.Comentario
{
    public class ComentarioResponse
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public int CreadoPor { get; set; }
        public string Comentario { get; set; }
        public DateTime CreadoEn { get; set; }
    }
}
