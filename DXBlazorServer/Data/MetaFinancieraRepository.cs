using Dapper;
using DXBlazorServer.Models;
using System.Data;
using System.Threading;

namespace DXBlazorServer.Data
{
    public class MetaFinancieraRepository : IMetaFinancieraRepository
    {
        private readonly IDbConnection _dbConnection;
        public MetaFinancieraRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }
        public async Task<IEnumerable<MetaFinanciera>> GetAllAsync(CancellationToken cancelationToken = default)
        {
            var sql = "SELECT * FROM MetasFinancieras";
            var ingresos = await _dbConnection.QueryAsync<MetaFinanciera>(new CommandDefinition(sql, cancellationToken: cancelationToken));
            return ingresos;
        }
        public async Task<MetaFinanciera?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var sql = "SELECT * FROM MetasFinancieras WHERE Id = @Id";
            var MetaFinanciera = await _dbConnection.QuerySingleOrDefaultAsync<MetaFinanciera>(new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
            return MetaFinanciera;
        }
        public async Task<int> CreateAsync(MetaFinanciera metaFinanciera, CancellationToken cancellationToken = default)
        {
            var sql = "INSERT INTO MetasFinancieras (Descripcion, CantidadObjetivo, CantidadActual, FechaEstimada, IdUsuario) " +
                "VALUES (@Descripcion, @CantidadObjetivo, @CantidadActual, @FechaEstimada, @IdUsuario); " +
                "SELECT CAST(SCOPE_IDENTITY() as int)";
            var id = await _dbConnection.QuerySingleAsync<int>(new CommandDefinition(sql, metaFinanciera, cancellationToken: cancellationToken));
            return id;
        }
        public async Task UpdateAsync(MetaFinanciera metaFinanciera, CancellationToken cancellationToken = default)
        {
            var sql = "UPDATE MetasFinancieras SET " +
                "Descripcion = @Descripcion, " +
                "CantidadObjetivo = @CantidadObjetivo, " +
                "CantidadActual = @CantidadActual, " +
                "FechaEstimada = @FechaEstimada, " +
                "IdUsuario = @IdUsuario " +
                "WHERE Id = @Id";
            await _dbConnection.ExecuteAsync(new CommandDefinition(sql, metaFinanciera, cancellationToken: cancellationToken));
        }
        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var sql = "DELETE FROM MetasFinancieras WHERE Id = @Id";
            await _dbConnection.ExecuteAsync(new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
        }
        public async Task<IEnumerable<MetaFinanciera>> FindByUserIdAsync(int userId)
        {
            var sql = "SELECT * FROM MetasFinancieras WHERE IdUsuario = @UserId";
            var ingresos = await _dbConnection.QueryAsync<MetaFinanciera>(new CommandDefinition(sql, new { UserId = userId }));
            return ingresos;
        }

        public async Task UpdateSaldoMetaAsync(int id, decimal saldoAct)
        {
            var sql = " UPDATE MEtasFinancieras SET " +
                "CantidadActual = @SaldoAct " +
                "WHERE Id = @Id";
            await _dbConnection.ExecuteAsync(new CommandDefinition(sql, new { Id = id, SaldoAct = saldoAct }));
        }
    }
}
