using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DXBlazorServer.Models;

namespace DXBlazorServer.Data
{
    public interface IUsuarioRepository
    {
        Task<int> CreateAsync(Usuario usuario, CancellationToken cancellationToken = default);
        Task<IEnumerable<Usuario>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Usuario?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<Usuario?> GetByNombreAsync(string nombre, CancellationToken cancellationToken = default);
        Task UpdateAsync(Usuario usuario, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<decimal> GetSaldoAsync(int usuarioId, CancellationToken cancellationToken = default);
        Task SetSaldoAsync(int usuarioId, decimal nuevoSaldo, CancellationToken cancellationToken = default);
        Task TransaccionEnAhorroAsync(int usuarioId, decimal monto, CancellationToken cancellationToken = default);
        Task PasswordUpdateAsync(int usuario, string contrasena, CancellationToken cancellationToken = default);
        Task<Usuario> Login(string correo, string contrasena);
        Task<Usuario> Registro(Usuario usuario);
    }
}
