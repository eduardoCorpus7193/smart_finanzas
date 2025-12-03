using DXBlazorServer.Models;

namespace DXBlazorServer.Data
{
    public interface ICatIngresoRepository
    {
        Task<IEnumerable<catIngreso>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<catIngreso?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    }
}
