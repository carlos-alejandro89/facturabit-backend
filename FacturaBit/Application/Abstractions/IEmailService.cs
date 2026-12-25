namespace FacturaBit.Application.Abstractions;

public interface IEmailService
{
    Task EnviarCotizacionAsync(IReadOnlyList<string> destinatarios, string folio, string emisor, byte[] pdf, CancellationToken ct);
    Task EnviarCodigoRecuperacionAsync(
        string email,
        string fullName,
        string code,
        int expirationMinutes,
        CancellationToken cancellationToken);
}
