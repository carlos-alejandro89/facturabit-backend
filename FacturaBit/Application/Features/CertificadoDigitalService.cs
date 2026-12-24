using FacturaBit.Application.Abstractions;
using FacturaBit.Application.DTOs;
using FacturaBit.Domain.Entities;

namespace FacturaBit.Application.Features;

public sealed class CertificadoDigitalService : ICertificadoDigitalService
{
    private readonly ICertificadoSelloDigitalRepository _repository;
    private readonly ICertificateStorage _storage;

    public CertificadoDigitalService(
        ICertificadoSelloDigitalRepository repository,
        ICertificateStorage storage)
    {
        _repository = repository;
        _storage = storage;
    }

    public async Task<IReadOnlyCollection<CertificadoDigitalDto>?> ObtenerPorEmisorAsync(
        string rfc,
        string redComercialGuid,
        CancellationToken cancellationToken)
    {
        IReadOnlyCollection<CertificadoSelloDigital>? certificados =
            await _repository.ObtenerPorRfcYRedComercialAsync(rfc, redComercialGuid, cancellationToken);
        if (certificados is null) return null;

        DateTime now = DateTime.UtcNow;
        return certificados.Select(certificado =>
        {
            bool vigente = certificado.ValidoDesde <= now && certificado.ValidoHasta >= now;
            string estado = vigente
                ? "Vigente"
                : certificado.ValidoDesde > now ? "Próximo" : "Vencido";

            return new CertificadoDigitalDto
            {
                Id = certificado.Id,
                ArchivoCer = certificado.ArchivoCer,
                ArchivoKey = certificado.ArchivoKey,
                ValidoDesde = certificado.ValidoDesde,
                ValidoHasta = certificado.ValidoHasta,
                TamanoClave = certificado.TamanoClave,
                NumeroSerie = certificado.NumeroSerie,
                HuellaDigital = certificado.HuellaDigital,
                Estado = estado,
                Vigente = vigente
            };
        }).ToArray();
    }

    public async Task<bool> EliminarAsync(
        int id,
        string rfc,
        string redComercialGuid,
        CancellationToken cancellationToken)
    {
        CertificadoSelloDigital? certificado = await _repository.ObtenerPorIdRfcYRedComercialAsync(
            id, rfc, redComercialGuid, cancellationToken);
        if (certificado is null) return false;

        bool archivosCompartidos = await _repository.ExisteOtroActivoConArchivosAsync(
            certificado.Id,
            certificado.EntidadFiscalId,
            certificado.ArchivoCer,
            certificado.ArchivoKey,
            cancellationToken);
        if (!archivosCompartidos)
        {
            await _storage.MoverCertificadoALaPapeleraAsync(
                rfc,
                certificado.ArchivoCer,
                certificado.ArchivoKey,
                certificado.Id,
                cancellationToken);
        }
        certificado.DeletedAt = DateTime.UtcNow;
        await _repository.GuardarCambiosAsync(cancellationToken);
        return true;
    }
}
