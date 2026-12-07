using DulceTren.Application.Interfaces;
using DulceTren.Domain.Entities;
using DulceTren.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DulceTren.Infrastructure.Data.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly IDbContextFactory<DulceTrenDbContext> _contextFactory;

    public ClienteRepository(
        IDbContextFactory<DulceTrenDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<IReadOnlyList<Cliente>> ObtenerTodosAsync(
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.Clientes
            .AsNoTracking()
            .OrderBy(c => c.Nombre)
            .ToListAsync(cancellationToken);
    }

    public async Task<Cliente?> ObtenerPorIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.Clientes
            .AsNoTracking()
            .FirstOrDefaultAsync(
                c => c.Id == id,
                cancellationToken);
    }

    public async Task AgregarAsync(
        Cliente cliente,
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        await context.Clientes.AddAsync(cliente, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task ActualizarAsync(
        Cliente cliente,
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        context.Clientes.Update(cliente);
        await context.SaveChangesAsync(cancellationToken);
    }
}