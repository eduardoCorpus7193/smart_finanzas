using Dapper;
using DXBlazorServer.Models;
using System.Data;
using System.Threading;

namespace DXBlazorServer.Data
{
    public class IngresoRepository : IIngresoRepository
    {
        private readonly IDbConnection _dbConnection;
        public IngresoRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }
        public async Task<IEnumerable<Ingreso>> GetAllAsync(CancellationToken cancelationToken = default)
        {
            var sql = "SELECT * FROM Ingresos";
            var ingresos = await _dbConnection.QueryAsync<Ingreso>(new CommandDefinition(sql, cancellationToken: cancelationToken));
            return ingresos;
        }
        public async Task<Ingreso?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var sql = "SELECT * FROM Ingresos WHERE Id = @Id";
            var Ingreso = await _dbConnection.QuerySingleOrDefaultAsync<Ingreso>(new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
            return Ingreso;
        }
        public async Task<int> CreateAsync(Ingreso ingreso, CancellationToken cancellationToken = default)
        {
            var sql = "INSERT INTO Ingresos (CantidadIngreso, Fecha, IdCategoria, IdUsuario) " +
                "VALUES (@CantidadIngreso, @Fecha, @IdCategoria, @IdUsuario); " +
                "SELECT CAST(SCOPE_IDENTITY() as int)";
            var id = await _dbConnection.QuerySingleAsync<int>(new CommandDefinition(sql, ingreso, cancellationToken: cancellationToken));
            return id;
        }
        public async Task UpdateAsync(Ingreso ingreso, CancellationToken cancellationToken = default)
        {
            var sql = "UPDATE Ingresos SET " +
                "CantidadIngreso = @CantidadIngreso, " +
                "Fecha = @Fecha, " +
                "IdCategoria = @IdCategoria, " +
                "IdUsuario = @IdUsuario " +
                "WHERE Id = @Id";
            await _dbConnection.ExecuteAsync(new CommandDefinition(sql, ingreso, cancellationToken: cancellationToken));
        }
        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var sql = "DELETE FROM Ingresos WHERE Id = @Id";
            await _dbConnection.ExecuteAsync(new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
        }
        public async Task<IEnumerable<Ingreso>> FindByUserIdAsync(int userId)
        {
            var sql = "SELECT * FROM Ingresos WHERE IdUsuario = @UserId";
            var ingresos = await _dbConnection.QueryAsync<Ingreso>(new CommandDefinition(sql, new { UserId = userId }));
            return ingresos;
        }
        public async Task<IEnumerable<Ingreso>> FindByCategoriaIdAsync(int ingresoId, CancellationToken cancelationToken = default)
        {
            var sql = "SELECT * FROM Ingresos WHERE IdCategoria = @UserId";
            var ingresos = await _dbConnection.QueryAsync<Ingreso>(new CommandDefinition(sql, cancellationToken: cancelationToken));
            return ingresos;
        }
        public async Task<decimal> GetCantidadIngresoAsync(int ingresoId, CancellationToken cancellationToken = default)
        {
            var sql = "SELECT CantidadIngreso FROM Ingresos WHERE Id = @Id";
            var cantidadIngreso = await _dbConnection.QuerySingleOrDefaultAsync<decimal?>(new CommandDefinition(sql, new { Id = ingresoId }, cancellationToken: cancellationToken));
            return cantidadIngreso ?? 0m;
        }

    }
}
