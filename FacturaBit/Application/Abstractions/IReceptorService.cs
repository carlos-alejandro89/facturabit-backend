using FacturaBit.Application.DTOs;

namespace FacturaBit.Application.Abstractions;

public interface IReceptorService
{
    Task<IReadOnlyCollection<ReceptorDto>> BuscarAsync(string redComercialGuid, string? busqueda, CancellationToken cancellationToken);
    Task<ReceptorDto> CrearAsync(string redComercialGuid, CrearReceptorDto request, CancellationToken cancellationToken);
}
