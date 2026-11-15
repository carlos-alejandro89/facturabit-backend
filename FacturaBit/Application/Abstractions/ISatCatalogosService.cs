using FacturaBit.Application.DTOs;

namespace FacturaBit.Application.Abstractions;

public interface ISatCatalogosService
{
    Task<IReadOnlyCollection<SatCatalogoDto>> ObtenerUnidadesMedidaAsync(CancellationToken cancellationToken);
    Task<IReadOnlyCollection<SatCatalogoDto>> ObtenerUsosCfdiAsync(CancellationToken cancellationToken);
    Task<IReadOnlyCollection<SatCatalogoDto>> ObtenerFormasPagoAsync(CancellationToken cancellationToken);
    Task<IReadOnlyCollection<SatCatalogoDto>> ObtenerMetodosPagoAsync(CancellationToken cancellationToken);
}
