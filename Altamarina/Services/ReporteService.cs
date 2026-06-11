using Altamarina.Data;
using Altamarina.Models.DTOs.Reporte;
using Altamarina.Models.DTOs.Tickets;
using Altamarina.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Altamarina.Services
{
    public class ReporteService : IReporteRepository
    {
        private readonly AltDbContext _context;

        public ReporteService(AltDbContext context) => _context = context;

        public async Task<IEnumerable<MttrResponse>> GetMttrAsync()
        {
            var tickets = await _context.Tickets.Where(t => t.Estado == "resuelto" || t.Estado == "cerrado").ToListAsync();

            var result = tickets.GroupBy(t => t.Aplicacion)
                .Select(g =>
                {
                    var promedioHoras = g
                        .Average(t => (t.ActualizadoEn - t.CreadoEn).TotalHours);

                    return new MttrResponse
                    {
                        Aplicacion = g.Key,
                        MttrHoras = Math.Round(promedioHoras, 2)
                    };
                });

            return result;
        }

        public async Task<IEnumerable<TopAplicacionResponse>> GetTopApplicationsAsync()
        {
            DateTime fechaLimite = DateTime.Now.AddDays(-30);

            var tickets = await _context.Tickets.Where(t => t.CreadoEn >= fechaLimite).ToListAsync();

            List<TopAplicacionResponse> resultado = new List<TopAplicacionResponse>();

            var grupos = tickets.GroupBy(t => t.Aplicacion);

            foreach (var grupo in grupos)
            {
                TopAplicacionResponse item = new TopAplicacionResponse();

                item.Aplicacion = grupo.Key;
                item.TotalIncidentes = grupo.Count();

                resultado.Add(item);
            }

            resultado = resultado.OrderByDescending(x => x.TotalIncidentes).Take(3).ToList();

            return resultado;
        }

        public async Task<DashboardResponse> GetDashboardAsync()
        {
            var tickets = await _context.Tickets.ToListAsync();

            DashboardResponse dashboard = new DashboardResponse();

            dashboard.TotalTickets = tickets.Count;

            dashboard.Abiertos = tickets.Count(t => t.Estado == "abierto");
            dashboard.EnProgreso = tickets.Count(t => t.Estado == "en_progreso");
            dashboard.Resueltos = tickets.Count(t => t.Estado == "resuelto");
            dashboard.Cerrados = tickets.Count(t => t.Estado == "cerrado");


     
            return dashboard;
        }
    }
}
