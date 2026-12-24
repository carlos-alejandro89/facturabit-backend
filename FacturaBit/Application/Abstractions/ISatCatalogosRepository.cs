using FacturaBit.Domain.Entities;
using FacturaBit.Application.DTOs;

namespace FacturaBit.Application.Abstractions;

public interface ISatCatalogosRepository
{
    Task<IReadOnlyCollection<SatUnidadesMedida>> ObtenerUnidadesMedidaAsync(CancellationToken cancellationToken);
    Task<IReadOnlyCollection<SatUsosCFDI>> ObtenerUsosCfdiAsync(CancellationToken cancellationToken);
    Task<IReadOnlyCollection<SatFormaPago>> ObtenerFormasPagoAsync(CancellationToken cancellationToken);
    Task<IReadOnlyCollection<SatMetodoPago>> ObtenerMetodosPagoAsync(CancellationToken cancellationToken);
    Task<CfdiCatalogDescriptionsDto> ObtenerDescripcionesCfdiAsync(
        string regimenEmisor,
        string regimenReceptor,
        string usoCfdi,
        string formaPago,
        string metodoPago,
        CancellationToken cancellationToken);
}
