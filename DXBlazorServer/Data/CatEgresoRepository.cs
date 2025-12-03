using Dapper;
using DXBlazorServer.Models;
using System.Data;

namespace DXBlazorServer.Data
{
    public class CatEgresoRepository : ICatEgresoRepository
    {
        private readonly IDbConnection _dbConnection;
        public CatEgresoRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }
        public async Task<IEnumerable<catEgreso>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var sql = "SELECT * FROM catEgresos";
            var p = await _dbConnection.QueryAsync<catEgreso>(new CommandDefinition(sql, cancellationToken: cancellationToken));
            return p;
        }
        public async Task<catEgreso?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var sql = "SELECT * FROM catEgresos WHERE Id = @Id";
            var p = await _dbConnection.QuerySingleOrDefaultAsync<catEgreso>(new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
            return p;
        }
    }
}
