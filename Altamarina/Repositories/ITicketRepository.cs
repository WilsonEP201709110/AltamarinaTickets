using Altamarina.Models.DTOs.Comentario;
using Altamarina.Models.DTOs.Tickets;

namespace Altamarina.Repositories
{
    public interface ITicketRepository
    {
        Task<TicketResponse> CreateAsync(CreateTicketRequest request);

        Task<IEnumerable<TicketResponse>> GetAllAsync(string? estado = null,string? aplicacion = null,int? prioridad = null,int page = 1,int pageSize = 10);

        Task<TicketResponse?> GetByIdAsync(int id);
        Task<TicketResponse?> UpdateAsync(int id, UpdateTicketRequest request);

        Task<bool> ChangeStatusAsync(int id, ChangeTicketStatusRequest request);
        Task<bool> DeleteAsync(int id);

        Task AddCommentAsync(int ticketId, CreateComentarioRequest request);
    }
}
