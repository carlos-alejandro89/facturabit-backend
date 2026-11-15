using FacturaBit.Application.Abstractions;
using FacturaBit.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FacturaBit.Infrastructure.Persistence.Repositories;

public sealed class SatCatalogosRepository(AppDBContext dbContext) : ISatCatalogosRepository
{
    public async Task<IReadOnlyCollection<SatUnidadesMedida>> ObtenerUnidadesMedidaAsync(CancellationToken ct) =>
        await dbContext.Set<SatUnidadesMedida>().AsNoTracking().Where(x => x.IsActive).OrderBy(x => x.Clave).ToArrayAsync(ct);
    public async Task<IReadOnlyCollection<SatUsosCFDI>> ObtenerUsosCfdiAsync(CancellationToken ct) =>
        await dbContext.Set<SatUsosCFDI>().AsNoTracking().Where(x => x.IsActive).OrderBy(x => x.Clave).ToArrayAsync(ct);
    public async Task<IReadOnlyCollection<SatFormaPago>> ObtenerFormasPagoAsync(CancellationToken ct) =>
        await dbContext.Set<SatFormaPago>().AsNoTracking().Where(x => x.IsActive).OrderBy(x => x.Clave).ToArrayAsync(ct);
    public async Task<IReadOnlyCollection<SatMetodoPago>> ObtenerMetodosPagoAsync(CancellationToken ct) =>
        await dbContext.Set<SatMetodoPago>().AsNoTracking().Where(x => x.IsActive).OrderBy(x => x.Clave).ToArrayAsync(ct);
}
