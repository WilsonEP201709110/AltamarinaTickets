namespace Altamarina.Models.DTOs.Tickets
{
    public class TicketResponse
    {
        public int Id { get; set; }

        public string Titulo { get; set; }

        public string? Descripcion { get; set; }

        public string Tipo { get; set; }

        public string Aplicacion { get; set; }

        public int Prioridad { get; set; }

        public string Estado { get; set; }

        public DateTime CreadoEn { get; set; }
    }
}
