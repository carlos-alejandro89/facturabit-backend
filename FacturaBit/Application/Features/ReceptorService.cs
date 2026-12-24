using FacturaBit.Application.Abstractions;
using FacturaBit.Application.DTOs;
using FacturaBit.Application.Exceptions;
using FacturaBit.Domain.Entities;

namespace FacturaBit.Application.Features;

public sealed class ReceptorService(IReceptorRepository repository) : IReceptorService
{
    public async Task<IReadOnlyCollection<ReceptorDto>> BuscarAsync(string redComercialGuid, string? busqueda, CancellationToken cancellationToken) =>
        (await repository.BuscarAsync(redComercialGuid, busqueda, cancellationToken)).Select(Mapear).ToArray();

    public async Task<ReceptorDto> CrearAsync(string redComercialGuid, CrearReceptorDto request, CancellationToken cancellationToken)
    {
        RedComercial red = await repository.ObtenerRedComercialAsync(redComercialGuid, cancellationToken)
            ?? throw new EntidadNoEncontradaException("La organización asociada a la sesión no existe.");
        SatRegimenFiscal regimen = await repository.ObtenerRegimenFiscalAsync(request.SatRegimenFiscalId, cancellationToken)
            ?? throw new EntidadNoEncontradaException("El régimen fiscal seleccionado no existe.");
        string rfc = request.Rfc.Trim().ToUpperInvariant();
        if (await repository.ExisteRfcAsync(red.Id, rfc, cancellationToken))
            throw new ConflictoException("Ya existe un cliente con el RFC proporcionado en esta organización.");
        DateTime now = DateTime.UtcNow;
        Receptor receptor = new()
        {
            RedComercialId = red.Id, SatRegimenFiscalId = regimen.Id,
            RazonSocial = request.RazonSocial.Trim().ToUpperInvariant(), Rfc = rfc,
            CodigoPostal = request.CodigoPostal.Trim(),
            CorreoElectronico = string.IsNullOrWhiteSpace(request.CorreoElectronico) ? null : request.CorreoElectronico.Trim().ToLowerInvariant(),
            Guid = Guid.NewGuid().ToString(), CreatedAt = now, UpdatedAt = now,
            RedComercial = red, SatRegimenFiscal = regimen
        };
        await repository.AgregarAsync(receptor, cancellationToken);
        return Mapear(receptor);
    }

    private static ReceptorDto Mapear(Receptor item) => new()
    {
        Guid = item.Guid, RazonSocial = item.RazonSocial, Rfc = item.Rfc,
        CodigoPostal = item.CodigoPostal, CorreoElectronico = item.CorreoElectronico,
        SatRegimenFiscalId = item.SatRegimenFiscalId,
        SatRegimenFiscalClave = item.SatRegimenFiscal.CveRegimen,
        SatRegimenFiscalNombre = item.SatRegimenFiscal.RegimenFiscal
    };
}
