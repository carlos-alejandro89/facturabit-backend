using FacturaBit.Application.DTOs;

namespace FacturaBit.Application.Abstractions;

public interface IBorradorService
{
    Task<BorradorDto> GuardarAsync(string redComercialGuid, GuardarBorradorDto request, CancellationToken cancellationToken);
}
