using FacturaBit.Domain.Entities;

namespace FacturaBit.Application.Abstractions;

public interface IReceptorRepository
{
    Task<IReadOnlyCollection<Receptor>> BuscarAsync(string redComercialGuid, string? busqueda, CancellationToken cancellationToken);
    Task<RedComercial?> ObtenerRedComercialAsync(string guid, CancellationToken cancellationToken);
    Task<SatRegimenFiscal?> ObtenerRegimenFiscalAsync(int id, CancellationToken cancellationToken);
    Task<bool> ExisteRfcAsync(int redComercialId, string rfc, CancellationToken cancellationToken);
    Task AgregarAsync(Receptor receptor, CancellationToken cancellationToken);
}
