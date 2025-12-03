using DXBlazorServer.Models;

namespace DXBlazorServer.Data
{
    public interface IIngresoRepository
    {
        Task<IEnumerable<Ingreso>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Ingreso?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<int> CreateAsync(Ingreso ingreso, CancellationToken cancellationToken = default);
        Task UpdateAsync(Ingreso ingreso, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<IEnumerable<Ingreso>> FindByUserIdAsync( int userId);
        Task<IEnumerable<Ingreso>> FindByCategoriaIdAsync( int ingresoId, CancellationToken cancellationToken = default);
        Task<decimal> GetCantidadIngresoAsync(int ingresoId, CancellationToken cancellationToken = default);
    }
}
