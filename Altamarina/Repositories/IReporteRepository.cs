using Altamarina.Models.DTOs.Reporte;
using Altamarina.Models.DTOs.Tickets;

namespace Altamarina.Repositories
{
    public interface IReporteRepository
    {
        Task<IEnumerable<MttrResponse>> GetMttrAsync();
        Task<IEnumerable<TopAplicacionResponse>> GetTopApplicationsAsync();
        Task<DashboardResponse> GetDashboardAsync();
    }
}
