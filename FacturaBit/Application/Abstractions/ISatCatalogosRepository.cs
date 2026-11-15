using FacturaBit.Domain.Entities;

namespace FacturaBit.Application.Abstractions;

public interface ISatCatalogosRepository
{
    Task<IReadOnlyCollection<SatUnidadesMedida>> ObtenerUnidadesMedidaAsync(CancellationToken cancellationToken);
    Task<IReadOnlyCollection<SatUsosCFDI>> ObtenerUsosCfdiAsync(CancellationToken cancellationToken);
    Task<IReadOnlyCollection<SatFormaPago>> ObtenerFormasPagoAsync(CancellationToken cancellationToken);
    Task<IReadOnlyCollection<SatMetodoPago>> ObtenerMetodosPagoAsync(CancellationToken cancellationToken);
}
