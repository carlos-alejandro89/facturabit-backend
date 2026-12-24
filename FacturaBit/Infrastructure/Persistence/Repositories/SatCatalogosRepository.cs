using FacturaBit.Application.Abstractions;
using FacturaBit.Application.DTOs;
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

    public async Task<CfdiCatalogDescriptionsDto> ObtenerDescripcionesCfdiAsync(
        string regimenEmisor,
        string regimenReceptor,
        string usoCfdi,
        string formaPago,
        string metodoPago,
        CancellationToken cancellationToken)
    {
        string[] regimenes = [regimenEmisor, regimenReceptor];
        Dictionary<string, string> descripcionesRegimen = await dbContext.Set<SatRegimenFiscal>()
            .AsNoTracking()
            .Where(item => regimenes.Contains(item.CveRegimen))
            .ToDictionaryAsync(item => item.CveRegimen, item => item.RegimenFiscal, cancellationToken);

        string? descripcionUso = await dbContext.Set<SatUsosCFDI>().AsNoTracking()
            .Where(item => item.Clave == usoCfdi)
            .Select(item => item.Descripcion)
            .FirstOrDefaultAsync(cancellationToken);
        string? descripcionForma = await dbContext.Set<SatFormaPago>().AsNoTracking()
            .Where(item => item.Clave == formaPago)
            .Select(item => item.Descripcion)
            .FirstOrDefaultAsync(cancellationToken);
        string? descripcionMetodo = await dbContext.Set<SatMetodoPago>().AsNoTracking()
            .Where(item => item.Clave == metodoPago)
            .Select(item => item.Descripcion)
            .FirstOrDefaultAsync(cancellationToken);

        return new CfdiCatalogDescriptionsDto
        {
            RegimenEmisor = descripcionesRegimen.GetValueOrDefault(regimenEmisor),
            RegimenReceptor = descripcionesRegimen.GetValueOrDefault(regimenReceptor),
            UsoCfdi = descripcionUso,
            FormaPago = descripcionForma,
            MetodoPago = descripcionMetodo
        };
    }
}
