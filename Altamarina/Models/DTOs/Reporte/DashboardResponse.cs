namespace Altamarina.Models.DTOs.Reporte
{
    public class DashboardResponse
    {
        public int TotalTickets { get; set; }
        public int Abiertos { get; set; }
        public int EnProgreso { get; set; }
        public int Resueltos { get; set; }
        public int Cerrados { get; set; }
    }
}
