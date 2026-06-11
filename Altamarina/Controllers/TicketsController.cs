using Altamarina.Models.DTOs.Comentario;
using Altamarina.Models.DTOs.Tickets;
using Altamarina.Repositories;
using Altamarina.Services;
using Microsoft.AspNetCore.Mvc;

namespace Altamarina.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
        private readonly ITicketRepository _ticketService;

        public TicketsController(ITicketRepository ticketService)
        {
            _ticketService = ticketService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? estado,[FromQuery] string? aplicacion,[FromQuery] int? prioridad,[FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var tickets = await _ticketService.GetAllAsync(estado, aplicacion, prioridad, page, pageSize);

            return Ok(tickets);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var ticket = await _ticketService.GetByIdAsync(id);

            if (ticket == null)
                return NotFound();

            return Ok(ticket);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateTicketRequest request)
        {
            var ticket = await _ticketService.CreateAsync(request);

            return CreatedAtAction(nameof(GetById),new { id = ticket.Id }, ticket);
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> ChangeStatus(int id,ChangeTicketStatusRequest request)
        {
            var result = await _ticketService.ChangeStatusAsync(id, request);

            if (!result)
                return NotFound();

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _ticketService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id,UpdateTicketRequest request)
        {
            var ticket = await _ticketService.UpdateAsync(id, request);

            if (ticket == null)
                return NotFound();

            return Ok(ticket);
        }
    }
}
