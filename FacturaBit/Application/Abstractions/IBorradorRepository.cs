using FacturaBit.Domain.Entities;

namespace FacturaBit.Application.Abstractions;

public interface IBorradorRepository
{
    Task<RedComercial?> ObtenerRedComercialAsync(string redComercialGuid, CancellationToken cancellationToken);
    Task AgregarAsync(Borrador borrador, CancellationToken cancellationToken);
}
