using DXBlazorServer.Models;
using System.ComponentModel.DataAnnotations;

namespace DXBlazorServer.Data
{
    public interface IPagosRecurrentesRepository
    {
        Task<IEnumerable<PagoRecurrente>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<PagoRecurrente?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<int> CreateAsync(PagoRecurrente pagoRecurrente, CancellationToken cancellationToken = default);
        Task UpdateAsync(PagoRecurrente pagoRecurrente);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<IEnumerable<PagoRecurrente>> FindByUserIdAsync(int userId, CancellationToken cancellationToken = default);
        Task<int> ContarPagosRecurrentesAsync(int userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<PagoRecurrente>> GetPagosByUserIdAsync(int userId, CancellationToken cancellationToken= default);
    }
}
