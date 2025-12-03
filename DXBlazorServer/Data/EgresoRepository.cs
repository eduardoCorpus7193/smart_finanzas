using Dapper;
using DXBlazorServer.Models;
using System.Data;
using System.Reflection.Metadata.Ecma335;

namespace DXBlazorServer.Data
{
    public class EgresoRepository : IEgresoRepository
    {
        private readonly IDbConnection _dbConnection;
        public EgresoRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }
        public async Task<IEnumerable<Egreso>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var sql = "SELECT * FROM Egresos";
            var egresos = await _dbConnection.QueryAsync<Egreso>(new CommandDefinition(sql, cancellationToken: cancellationToken));
            return egresos;
        }
        public async Task<Egreso> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var sql = "SELECT * FROM Egresos WHERE Id = @Id";
            var Egreso = await _dbConnection.QuerySingleOrDefaultAsync<Egreso>(new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
            return Egreso;
        }
        public async Task<int> CreateAsync(Egreso egreso, CancellationToken cancellationToken = default)
        {
            var sql = "INSERT INTO Egresos (CantidadEgreso, Fecha, IdCategoria, IdUsuario) " +
                "VALUES (@CantidadEgreso, @Fecha, @IdCategoria, @IdUsuario) " +
                "SELECT CAST(SCOPE_IDENTITY() as int)";
            var id = await _dbConnection.QuerySingleAsync<int>(new CommandDefinition(sql, egreso, cancellationToken: cancellationToken));
            return id;
        }
        public async Task UpdateAsync(Egreso egreso, CancellationToken cancellationToken = default)
        {
            var sql = "UPDATE Egresos SET " +
                "CantidadEgreso = @CantidadEgreso, " +
                "Fecha = @Fecha, " +
                "IdCategoria = @IdCategoria, " +
                "IdUsuario = @IdUsuario, " +
                "WHERE Id = @Id";
            await _dbConnection.ExecuteAsync(new CommandDefinition(sql, egreso, cancellationToken : cancellationToken));
        }
        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var sql = "DELETE FROM Egresos WHERE Id = @Id";
            await _dbConnection.ExecuteAsync(new CommandDefinition(sql, new { Id = id }, cancellationToken : cancellationToken));        
        }
        public async Task<IEnumerable<Egreso>> FindByUserIdAsync(int userId)
        {
            var sql = "SELECT * FROM Egresos WHERE IdUsuario = @UserId";
            var egresos = await _dbConnection.QueryAsync<Egreso>(new CommandDefinition(sql, new { UserId = userId }));
            return egresos;
        }
        public async Task<IEnumerable<Egreso>> FindByCategoriaIdAsync(int egresoId, CancellationToken cancellationToken = default)
        {
            var sql = "SELECT * FROM Egresos WHERE IdCategoria = @UserId";
            var egresos = await _dbConnection.QueryAsync<Egreso>(new CommandDefinition(sql, cancellationToken: cancellationToken));
            return egresos;
        }
        public async Task<decimal> GetCantidadEgresoAsync(int egresoId, CancellationToken cancellationToken = default)
        {
            var sql = "SELECT CantidadEgreso FROM Egresos WHERE Id = @Id";
            var cantidadEgreso = await _dbConnection.QuerySingleOrDefaultAsync<decimal?>(sql, new { Id = egresoId });
            return cantidadEgreso ?? 0m;
        }
        public async Task<IEnumerable<Egreso>> GetEgresosByMonthAsync(int month, int userId, CancellationToken cancellationToken = default)
        {
            var sql = "SELECT* FROM Ingresos WHERE MONTH(Fecha) = @Month AND IdUsuario = @UserId";
            var monthlyEgresos = await _dbConnection.QueryAsync<Egreso>(new CommandDefinition(sql, new { Month = month, UserId = userId }));
            return monthlyEgresos;
        }
    }
}
