using FacturaBit.Application.Abstractions;
using FacturaBit.Application.DTOs;

namespace FacturaBit.Application.Features;

public sealed class SatCatalogosService(ISatCatalogosRepository repository) : ISatCatalogosService
{
    public async Task<IReadOnlyCollection<SatCatalogoDto>> ObtenerUnidadesMedidaAsync(CancellationToken ct) =>
        (await repository.ObtenerUnidadesMedidaAsync(ct)).Select(x => Map(x.Id, x.Guid, x.Clave, x.NombreUnidad)).ToArray();
    public async Task<IReadOnlyCollection<SatCatalogoDto>> ObtenerUsosCfdiAsync(CancellationToken ct) =>
        (await repository.ObtenerUsosCfdiAsync(ct)).Select(x => Map(x.Id, x.Guid, x.Clave, x.Descripcion)).ToArray();
    public async Task<IReadOnlyCollection<SatCatalogoDto>> ObtenerFormasPagoAsync(CancellationToken ct) =>
        (await repository.ObtenerFormasPagoAsync(ct)).Select(x => Map(x.Id, x.Guid, x.Clave, x.Descripcion)).ToArray();
    public async Task<IReadOnlyCollection<SatCatalogoDto>> ObtenerMetodosPagoAsync(CancellationToken ct) =>
        (await repository.ObtenerMetodosPagoAsync(ct)).Select(x => Map(x.Id, x.Guid, x.Clave, x.Descripcion)).ToArray();

    private static SatCatalogoDto Map(int id, string guid, string clave, string descripcion) =>
        new() { Id = id, Guid = guid, Clave = clave, Descripcion = descripcion };
}
