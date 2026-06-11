using Altamarina.Data;
using Altamarina.Models.DTOs.Tickets;
using Altamarina.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace AtamarinaTest
{
    public class TicketServiceTests
    {
        [Fact]
        public async Task CreateAsync_CrearTicket()
        {
            var context = GetDbContext();
            var logger = NullLogger<TicketService>.Instance;
            var service = new TicketService(context, logger);

            var request = new CreateTicketRequest
            {
                Titulo = "Test Ticket",
                Tipo = "incidente",
                Aplicacion = "API",
                Prioridad = 1,
                CreadoPor = 2
            };

            var result = await service.CreateAsync(request);

            Assert.NotNull(result);
            Assert.Equal("Test Ticket", result.Titulo);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnNull()
        {
            var context = GetDbContext();
            var logger = NullLogger<TicketService>.Instance;
            var service = new TicketService(context, logger);

            var result = await service.GetByIdAsync(100);

            Assert.Null(result);
        }

        private AltDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AltDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new AltDbContext(options);
        }
    }
}
