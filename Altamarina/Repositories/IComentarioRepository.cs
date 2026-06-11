using Altamarina.Models.DTOs.Comentario;

namespace Altamarina.Repositories
{
    public interface IComentarioRepository
    {
        Task AddCommentAsync(int ticketId, CreateComentarioRequest request);
        Task<IEnumerable<ComentarioResponse>> GetByTicketIdAsync(int ticketId);
    }
}
