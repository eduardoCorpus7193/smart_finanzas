using Dapper;
using DXBlazorServer.Models;
using System.Data;

namespace DXBlazorServer.Data
{
    public class CatIngresoRepository : ICatIngresoRepository
    {
        private readonly IDbConnection _dbConnection;
        public CatIngresoRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }
        public async Task<IEnumerable<catIngreso>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var sql = "SELECT * FROM catIngresos";
            var p = await _dbConnection.QueryAsync<catIngreso>(new CommandDefinition(sql, cancellationToken: cancellationToken));
            return p;
        }
        public async Task<catIngreso?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var sql = "SELECT * FROM catIngresos WHERE Id = @Id";
            var p = await _dbConnection.QuerySingleOrDefaultAsync<catIngreso>(new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
            return p;
        }
    }
}
