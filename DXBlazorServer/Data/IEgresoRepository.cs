using DXBlazorServer.Models;

namespace DXBlazorServer.Data
{
    public interface IEgresoRepository
    {
        Task<IEnumerable<Egreso>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Egreso?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<int> CreateAsync(Egreso egreso, CancellationToken cancellationToken = default);
        Task UpdateAsync(Egreso egreso, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<IEnumerable<Egreso>> FindByUserIdAsync(int userId);
        Task<IEnumerable<Egreso>> FindByCategoriaIdAsync(int egresoId, CancellationToken cancellationToken = default);
        Task<decimal> GetCantidadEgresoAsync(int egresoId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Egreso>> GetEgresosByMonthAsync(int month, int userId, CancellationToken cancellationToken = default);
    }
}
