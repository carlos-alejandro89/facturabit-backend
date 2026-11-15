using System.Text.Json;
using FacturaBit.Application.Abstractions;
using FacturaBit.Application.DTOs;
using FacturaBit.Application.Exceptions;
using FacturaBit.Domain.Entities;

namespace FacturaBit.Application.Features;

public sealed class BorradorService : IBorradorService
{
    private readonly IBorradorRepository _repository;
    public BorradorService(IBorradorRepository repository) => _repository = repository;

    public async Task<BorradorDto> GuardarAsync(string redComercialGuid, GuardarBorradorDto request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.EmisorGuid)) throw new ArgumentException("El emisor es obligatorio.");
        if (request.Contenido.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null) throw new ArgumentException("El contenido del borrador es obligatorio.");

        RedComercial red = await _repository.ObtenerRedComercialAsync(redComercialGuid, cancellationToken)
            ?? throw new EntidadNoEncontradaException("No se encontró la organización de la sesión.");
        DateTime now = DateTime.UtcNow;
        Borrador entity = new()
        {
            RedComercialId = red.Id,
            EmisorGuid = request.EmisorGuid.Trim(),
            ReceptorNombre = request.ReceptorNombre.Trim(),
            ReceptorRfc = request.ReceptorRfc.Trim().ToUpperInvariant(),
            Contenido = JsonDocument.Parse(request.Contenido.GetRawText()),
            Guid = System.Guid.NewGuid().ToString(),
            CreatedAt = now,
            UpdatedAt = now
        };
        await _repository.AgregarAsync(entity, cancellationToken);
        return new BorradorDto { Guid = entity.Guid, EmisorGuid = entity.EmisorGuid, ReceptorNombre = entity.ReceptorNombre, ReceptorRfc = entity.ReceptorRfc, CreatedAt = entity.CreatedAt };
    }
}
