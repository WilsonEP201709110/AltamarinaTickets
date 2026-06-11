using Altamarina.Repositories;
using Altamarina.Services;
using Microsoft.AspNetCore.Mvc;

namespace Altamarina.Controllers
{
    [ApiController]
    [Route("api/tickets/{id}/comments")]
    public class ComentariosController : ControllerBase
    {
        private readonly IComentarioRepository _service;

        public ComentariosController(IComentarioRepository service) => _service = service;
        

        [HttpGet]
        public async Task<IActionResult> GetByTicketId(int id)
        {
            var result = await _service.GetByTicketIdAsync(id);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddComment(int id, [FromBody] Altamarina.Models.DTOs.Comentario.CreateComentarioRequest request)
        {
            await _service.AddCommentAsync(id, request);
            return Ok();
        }

    }
}
