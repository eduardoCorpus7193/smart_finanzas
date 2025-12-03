using Dapper;
using DevExpress.XtraRichEdit;
using DXBlazorServer.Models;
using System.Data;
using System.Threading;

namespace DXBlazorServer.Data
{
    public class UsuarioRepository : IUsuarioRepository
    {

        private readonly IDbConnection _dbConnection;
        public UsuarioRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }
        public async Task<int> CreateAsync(Usuario usuario, CancellationToken cancellationToken = default)
        {
            var sql = "INSERT INTO Usuarios (Correo, Contrasena, Nombre, Saldo, SaldoAhorro, Edad, Administrador) " +
                "VALUES (@Correo, @Contrasena, @Nombre, @Saldo, @SaldoAhorro, @Edad, 0); " +
                "SELECT CAST(SCOPE_IDENTITY() as int)";
            var id = await _dbConnection.QuerySingleAsync<int>(new CommandDefinition(sql, usuario, cancellationToken: cancellationToken));
            return id;
        }
        public async Task<IEnumerable<Usuario>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var sql = "SELECT * FROM Usuarios";
            var usuarios = await _dbConnection.QueryAsync<Usuario>(new CommandDefinition(sql, cancellationToken: cancellationToken));
            return usuarios;
        }
        public async Task<Usuario?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var sql = "SELECT * FROM Usuarios WHERE Id = @Id";
            var Usuario = await _dbConnection.QuerySingleOrDefaultAsync<Usuario>(new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
            return Usuario;
        }
        public async Task<Usuario?> GetByNombreAsync(string nombre, CancellationToken cancellationToken = default)
        {
            var sql = "SELECT * FROM Usuarios WHERE Nombre = @nombre";
            var Usuario = await _dbConnection.QuerySingleOrDefaultAsync<Usuario>(new CommandDefinition(sql, new { Nombre = nombre }, cancellationToken: cancellationToken));
            return Usuario;
        }
        public async Task UpdateAsync(Usuario usuario, CancellationToken cancellationToken = default)
        {
            var sql = "UPDATE Usuarios SET " +
                "Correo = @Correo, " +
                "Contrasena = @Contrasena, " +
                "Nombre = @Nombre, " +
                "Saldo = @Saldo, " +
                "SaldoAhorro = @SaldoAhorro, " +
                "Edad = @Edad " +
                "Administrador = 0" +
                "WHERE Id = @Id";
            await _dbConnection.ExecuteAsync(sql, usuario);
        }
        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var sql = "DELETE FROM Usuarios WHERE Id = @Id";
            await _dbConnection.ExecuteAsync(sql, new { Id = id });
        }
        public async Task<decimal> GetSaldoAsync(int id, CancellationToken cancellationToken = default)
        {
            var sql = "SELECT Saldo FROM Usuarios WHERE Id = @Id";
            var saldo = await _dbConnection.QuerySingleOrDefaultAsync<decimal?>(sql, new { Id = id });
            return saldo ?? 0m;
        }
        public async Task SetSaldoAsync(int id, decimal nuevoSaldo, CancellationToken cancellationToken = default)
        {
            var sql = "UPDATE Usuarios SET Saldo = @Saldo WHERE Id = @Id";
            await _dbConnection.ExecuteAsync(sql, new { Saldo = nuevoSaldo, Id = id });
        }
        public async Task TransaccionEnAhorroAsync(int id, decimal monto, CancellationToken cancellationToken = default)
        {
            var sql = "UPDATE Usuarios SET Saldo = Saldo - @Monto WHERE Id = @Id;";
            await _dbConnection.ExecuteAsync(sql, new { Id = id,  Monto = monto });
            sql = "UPDATE Usuarios SET SaldoAhorro = SaldoAhorro + @Monto WHERE Id = @Id;";
            await _dbConnection.ExecuteAsync(sql, new { Id = id, Monto = monto });
        }
        public async Task PasswordUpdateAsync(int id, string contrasena, CancellationToken cancellationToken = default)
        {
            var sql = "UPDATE Usuarios SET Contrasena = @Contrasena WHERE Id = @Id";
            await _dbConnection.ExecuteAsync(sql, new { Id = id, Contrasena = contrasena, CancellationToken = cancellationToken });
        }
        public async Task<Usuario> Login(string correo, string contrasena)
        {
            var sql = "SELECT * FROM Usuarios WHERE Correo = @Correo AND Contrasena = @contrasena;";
            var Usuario = await _dbConnection.QuerySingleOrDefaultAsync<Usuario>(new CommandDefinition(sql, new { Correo = correo, Contrasena = contrasena }));
            return Usuario;
        }
        public async Task<Usuario> Registro(Usuario usuario)
        {
            var sql = "INSERT INTO Usuarios (Correo, Contrasena, Nombre, Saldo, SaldoAhorro, Edad, Administrador) " +
                "VALUES (@Correo, @Contrasena, @Nombre, @Saldo, @SaldoAhorro, @Edad, 0); " +
                "SELECT CAST(SCOPE_IDENTITY() as int)";
            var Usuario = await _dbConnection.QuerySingleOrDefaultAsync<Usuario>(new CommandDefinition(sql, usuario));
            return Usuario;
        }
    }
}
