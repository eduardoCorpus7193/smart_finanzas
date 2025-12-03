using Dapper;
using DXBlazorServer.Models;
using Microsoft.Identity.Client;
using System.Data;

namespace DXBlazorServer.Data
{
    public class PagosRecurrentesRepository : IPagosRecurrentesRepository
    {
        private readonly IDbConnection _dbConnection;
        public PagosRecurrentesRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }
        public async Task<IEnumerable<PagoRecurrente>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var sql = "SELECT * FROM PagosRecurrentes";
            var pagosRecurrentes = await _dbConnection.QueryAsync<PagoRecurrente>(new CommandDefinition(sql, cancellationToken: cancellationToken));
            return pagosRecurrentes;
        }
        public async Task<PagoRecurrente> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var sql = "SELECT * FROM PagosRecurrentes WHERE ID = @Id";
            var pagoRecurrente = await _dbConnection.QuerySingleOrDefaultAsync<PagoRecurrente>(new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
            return pagoRecurrente;
        }
        public async Task<int> CreateAsync(PagoRecurrente pagoRecurrente, CancellationToken cancellationToken = default)
        {
            var sql = "INSERT INTO PagosRecurrentes (Descripcion, CantidadAPAgar, Fecha, IdUsuario, SiguientePago, MesPagado) " +
                "VALUES (@Descripcion, @CantidadAPagar, @Fecha, @IdUsuario, @SiguientePago, @MesPagado) " +
                "SELECT CAST(SCOPE_IDENTITY() as int)";
            var id = await _dbConnection.QuerySingleAsync<int>(new CommandDefinition(sql, pagoRecurrente, cancellationToken: cancellationToken));
            return id;
        }
        public async Task UpdateAsync(PagoRecurrente pagoRecurrente)
        {
            var sql = "UPDATE PagosRecurrentes SET " +
                "Descripcion = @Descripcion, " +
                "CantidadAPagar = @CantidadAPagar, " +
                "Fecha = @Fecha, " +
                "IdUsuario = @IdUsuario, " +
                "SiguientePago = @SiguientePago, " +
                "MesPagado = @MesPagado " +
                "WHERE Id = @Id";
            await _dbConnection.ExecuteAsync(sql, pagoRecurrente);
        }
        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var sql = "DELETE FROM PagosRecurrentes WHERE Id = @Id";
            await _dbConnection.ExecuteAsync(new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
        }
        public async Task<IEnumerable<PagoRecurrente>> FindByUserIdAsync(int userId, CancellationToken cancellationToken = default)
        {
            var sql = "SELECT * FROM PagosRecurrentes WHERE UserId = @UserID";
            var pagosRecurrentes = await _dbConnection.QueryAsync<PagoRecurrente>(new CommandDefinition(sql, new { UserId = userId }));
            return pagosRecurrentes;
        }

        public async Task<int> ContarPagosRecurrentesAsync(int userId, CancellationToken cancellationToken = default)
        {
            var sql = "SELECT COUNT(*) FROM PagosRecurrentes WHERE IdUsuario = @UserId";
            int num =  await _dbConnection.ExecuteScalarAsync<int>(new CommandDefinition(sql, new { UserId  = userId }));
            return num;
        }
        public async Task<IEnumerable<PagoRecurrente>> GetPagosByUserIdAsync(int userId, CancellationToken cancellationToken = default)
        {
            var sql = "SELECT * FROM PagosRecurrentes WHERE IdUsuario = @UserId";
            var pagosRecurrentes = await _dbConnection.QueryAsync<PagoRecurrente>(new CommandDefinition(sql, new { Userid = userId }));
            return pagosRecurrentes;
        }
    }
}
