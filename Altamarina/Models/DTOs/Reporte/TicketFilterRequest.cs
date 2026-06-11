namespace Altamarina.Models.DTOs.Reporte
{
    public class TicketFilterRequest
    {
        public string? Estado { get; set; }

        public string? Aplicacion { get; set; }

        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}
