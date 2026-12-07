
using DulceTren.Domain.Entities;

namespace DulceTren.Application.Interfaces;

public interface IClienteRepository
{
    Task<IReadOnlyList<Cliente>> ObtenerTodosAsync(
        CancellationToken cancellationToken = default);

    Task<Cliente?> ObtenerPorIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task AgregarAsync(
        Cliente cliente,
        CancellationToken cancellationToken = default);

    Task ActualizarAsync(
        Cliente cliente,
        CancellationToken cancellationToken = default);
}
