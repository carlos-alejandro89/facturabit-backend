using FacturaBit.Domain.Entities;

namespace FacturaBit.Application.Abstractions;

public interface IDocumentPdfService
{
    Task<byte[]> GenerarCfdiAsync(string xml, EntidadFiscal? entidadFiscal = null, CancellationToken cancellationToken = default);
    byte[] GenerarAcuseCancelacion(string xml);
}
