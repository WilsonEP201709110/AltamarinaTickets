using Altamarina.Data;
using Altamarina.Models.DTOs.Comentario;
using Altamarina.Models.DTOs.Tickets;
using Altamarina.Models.Entities;
using Altamarina.Repositories;
using Microsoft.EntityFrameworkCore;


namespace Altamarina.Services
{
    public class TicketService : ITicketRepository
    {

        private readonly AltDbContext _context;
        private readonly ILogger<TicketService> _logger;

        public TicketService(AltDbContext context, ILogger<TicketService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<TicketResponse> CreateAsync(CreateTicketRequest request)
        {

            _logger.LogInformation(
                "Creando ticket. Titulo: {Titulo}, Aplicacion: {Aplicacion}, Usuario: {CreadoPor}",
                request.Titulo,
                request.Aplicacion,
                request.CreadoPor);
            var ticket = new Ticket
            {
                Titulo = request.Titulo,
                Descripcion = request.Descripcion,
                Tipo = request.Tipo,
                Aplicacion = request.Aplicacion,
                Prioridad = request.Prioridad,
                CreadoPor = request.CreadoPor,
                Estado = "abierto",
                CreadoEn = DateTime.Now,
                ActualizadoEn = DateTime.Now
            };

            _context.Tickets.Add(ticket);

            await _context.SaveChangesAsync();

            return new TicketResponse
            {
                Id = ticket.Id,
                Titulo = ticket.Titulo,
                Descripcion = ticket.Descripcion,
                Tipo = ticket.Tipo,
                Aplicacion = ticket.Aplicacion,
                Prioridad = ticket.Prioridad,
                Estado = ticket.Estado,
                CreadoEn = ticket.CreadoEn
            };
        }

        public async Task<IEnumerable<TicketResponse>> GetAllAsync(string? estado = null,string? aplicacion = null,int? prioridad = null,int page = 1,int pageSize = 10)
        {
            var query = _context.Tickets.AsQueryable();

            if (!string.IsNullOrEmpty(estado))
                query = query.Where(x => x.Estado == estado);

            if (!string.IsNullOrEmpty(aplicacion))
                query = query.Where(x => x.Aplicacion == aplicacion);

            if (prioridad.HasValue)
                query = query.Where(x => x.Prioridad == prioridad);

            var tickets = await query.Skip((page - 1) * pageSize) .Take(pageSize).ToListAsync();

            var response = new List<TicketResponse>();

            foreach (var ticket in tickets)
            {
                response.Add(new TicketResponse
                {
                    Id = ticket.Id,
                    Titulo = ticket.Titulo,
                    Descripcion = ticket.Descripcion,
                    Tipo = ticket.Tipo,
                    Aplicacion = ticket.Aplicacion,
                    Prioridad = ticket.Prioridad,
                    Estado = ticket.Estado,
                    CreadoEn = ticket.CreadoEn
                });
            }

            return response;
        }

        public async Task<TicketResponse?> GetByIdAsync(int id)
        {
            _logger.LogInformation("Buscando ticket con Id {Id}", id);
            _logger.LogWarning("Ticket no encontrado con Id {Id}", id);

            var ticket = await _context.Tickets.FindAsync(id);

            if (ticket == null)
                return null;

            return new TicketResponse
            {
                Id = ticket.Id,
                Titulo = ticket.Titulo,
                Descripcion = ticket.Descripcion,
                Tipo = ticket.Tipo,
                Aplicacion = ticket.Aplicacion,
                Prioridad = ticket.Prioridad,
                Estado = ticket.Estado,
                CreadoEn = ticket.CreadoEn
            };
        }

        public async Task<TicketResponse?> UpdateAsync(int id,UpdateTicketRequest request)
        {
            _logger.LogInformation("Actualizando ticket Id {Id}", id);

            var ticket = await _context.Tickets.FindAsync(id);

            if (ticket == null)
                throw new InvalidOperationException("TICKET_NOT_FOUND");

            ticket.Titulo = request.Titulo;
            ticket.Descripcion = request.Descripcion;
            ticket.Aplicacion = request.Aplicacion;
            ticket.Prioridad = request.Prioridad;
            ticket.AsignadoA = request.AsignadoA;
            ticket.ActualizadoEn = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return await GetByIdAsync(id);
        }

        public async Task<bool> ChangeStatusAsync(int id, ChangeTicketStatusRequest request)
        {
            var ticket = await _context.Tickets.FindAsync(id);

            if (ticket == null)
                throw new InvalidOperationException("TICKET_NOT_FOUND");

            if (request.Estado == "cerrado" &&
                ticket.Estado != "resuelto")
            {
                throw new InvalidOperationException(
                    "Los tickets se pueden cerrrar solo cuando estan resueltos");
            }

            ticket.Estado = request.Estado;
            ticket.ActualizadoEn = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }

        public async  Task<bool> DeleteAsync(int id)
        {
            _logger.LogWarning("Intentando eliminar ticket Id {Id}", id);
            var ticket = await _context.Tickets.FindAsync(id);

            if (ticket == null)
            {
                _logger.LogWarning("Ticket no encontrado para eliminar Id {Id}", id);
                return false;
            }

            _context.Tickets.Remove(ticket);

            await _context.SaveChangesAsync();

            _logger.LogInformation("Ticket eliminado correctamente Id {Id}", id);

            return true;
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
    }
}
