using System.ComponentModel.DataAnnotations;

namespace Altamarina.Models.DTOs.Tickets
{
    public class UpdateTicketRequest
    {
        [Required]
        [MaxLength(100)]
        public string Titulo { get; set; }

        public string? Descripcion { get; set; }
        [Required]
        public string Aplicacion { get; set; }

        [Range(1, 5)]
        public int Prioridad { get; set; }

        public int? AsignadoA { get; set; }
    }
}
