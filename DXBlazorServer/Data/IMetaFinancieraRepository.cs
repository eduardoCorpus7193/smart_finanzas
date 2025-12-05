using DXBlazorServer.Models;

namespace DXBlazorServer.Data
{
    public interface IMetaFinancieraRepository
    {
        Task<IEnumerable<MetaFinanciera>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<MetaFinanciera?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<int> CreateAsync(MetaFinanciera metaFinanciera, CancellationToken cancellationToken = default);
        Task UpdateAsync(MetaFinanciera metaFinanciera, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<IEnumerable<MetaFinanciera>> FindByUserIdAsync( int userId);
        Task UpdateSaldoMetaAsync(int id, decimal saldoAct);
    }
}
