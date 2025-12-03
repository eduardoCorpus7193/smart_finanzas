using DXBlazorServer.Models;

namespace DXBlazorServer.Data
{
    public interface ICatEgresoRepository
    {
        Task<IEnumerable<catEgreso>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<catEgreso?> GetByIdAsync(int id , CancellationToken cancellationToken = default);
    }
}
