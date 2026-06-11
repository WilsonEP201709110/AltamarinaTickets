using System.ComponentModel.DataAnnotations;

namespace Altamarina.Models.DTOs.Tickets
{
    public class ChangeTicketStatusRequest
    {
        [Required]
        public string Estado { get; set; }
    }
}
