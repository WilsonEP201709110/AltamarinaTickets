using Altamarina.Data;
using Altamarina.Models.DTOs.Comentario;
using Altamarina.Models.Entities;
using Altamarina.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Altamarina.Services
{
    public class ComentarioService : IComentarioRepository
    {
        private readonly AltDbContext _context;

        public ComentarioService(AltDbContext context)
        {
            _context = context;
        }

        public async Task AddCommentAsync(int ticketId, CreateComentarioRequest request)
        {
            var comentario = new Comentario
            {
                TicketId = ticketId,
                CreadoPor = request.CreadoPor,
                ComentarioTexto = request.Comentario,
                CreadoEn = DateTime.UtcNow
            };

            _context.Comentarios.Add(comentario);

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<ComentarioResponse>> GetByTicketIdAsync(int ticketId)
        {
            var comentarios = await _context.Comentarios.Where(x => x.TicketId == ticketId).ToListAsync();

            return comentarios.Select(x => new ComentarioResponse
            {
                Id = x.Id,
                TicketId = x.TicketId,
                CreadoPor = x.CreadoPor,
                Comentario = x.ComentarioTexto,
                CreadoEn = x.CreadoEn
            });
        }
    }
}
