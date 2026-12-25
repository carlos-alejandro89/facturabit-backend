using System.Net;
using System.Net.Mail;
using FacturaBit.Application.Abstractions;
using Microsoft.Extensions.Options;

namespace FacturaBit.Infrastructure.Services;

public sealed class SmtpEmailService : IEmailService
{
    private readonly EmailOptions _options;
    private readonly ILogger<SmtpEmailService> _logger;

    public SmtpEmailService(
        IOptions<EmailOptions> options,
        ILogger<SmtpEmailService> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public async Task EnviarCodigoRecuperacionAsync(
        string email,
        string fullName,
        string code,
        int expirationMinutes,
        CancellationToken cancellationToken)
    {
        string maskedEmail = EnmascararEmail(email);
        try
        {
            ValidarConfiguracion();
            _logger.LogInformation(
                "Iniciando envío de código de recuperación a {Email} mediante {Host}:{Port} con SSL={EnableSsl}.",
                maskedEmail,
                _options.Host,
                _options.Port,
                _options.EnableSsl);

            string safeName = WebUtility.HtmlEncode(fullName);
            string safeCode = WebUtility.HtmlEncode(code);
            using var message = new MailMessage
            {
                From = new MailAddress(_options.FromEmail, _options.FromName),
                Subject = "Código para recuperar tu contraseña",
                IsBodyHtml = true,
                Body = $"""
                    <div style="font-family:Arial,sans-serif;background:#f6f8f7;padding:32px;color:#17322f">
                      <div style="max-width:520px;margin:auto;background:white;border-radius:18px;padding:32px;border:1px solid #e2e8e5">
                        <p style="color:#0f8f79;font-size:12px;font-weight:700;letter-spacing:1.5px;text-transform:uppercase">Carti · Acceso seguro</p>
                        <h1 style="font-size:24px;margin:18px 0 10px">Recupera tu contraseña</h1>
                        <p style="color:#65736f;line-height:1.6">Hola {safeName}, utiliza este código para continuar:</p>
                        <div style="margin:26px 0;padding:18px;text-align:center;background:#edf9f5;border-radius:14px;font-size:32px;font-weight:800;letter-spacing:10px;color:#174f49">{safeCode}</div>
                        <p style="color:#65736f;line-height:1.6">El código vence en {expirationMinutes} minutos. Si no solicitaste este cambio, ignora este correo.</p>
                      </div>
                    </div>
                    """
            };
            message.To.Add(new MailAddress(email));

            using var client = new SmtpClient(_options.Host, _options.Port)
            {
                EnableSsl = _options.EnableSsl,
                Credentials = new NetworkCredential(_options.Username, _options.Password)
            };
            await client.SendMailAsync(message, cancellationToken);
            _logger.LogInformation(
                "Correo de recuperación enviado correctamente a {Email}.",
                maskedEmail);
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning(
                "El envío del correo de recuperación a {Email} fue cancelado.",
                maskedEmail);
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Error SMTP al enviar el correo de recuperación a {Email} mediante {Host}:{Port}.",
                maskedEmail,
                _options.Host,
                _options.Port);
            throw;
        }
    }

    public async Task EnviarCotizacionAsync(IReadOnlyList<string> destinatarios, string folio, string emisor, byte[] pdf, CancellationToken ct)
    {
        ValidarConfiguracion();
        using var message = new MailMessage
        {
            From = new MailAddress(_options.FromEmail, _options.FromName),
            Subject = $"Cotización {folio}",
            Body = $"Hola,\n\nAdjuntamos la cotización {folio} de {emisor}.\n\nSaludos."
        };
        foreach (var destinatario in destinatarios) message.Bcc.Add(new MailAddress(destinatario));
        message.Attachments.Add(new Attachment(new MemoryStream(pdf, writable: false), $"Cotizacion-{folio}.pdf", "application/pdf"));
        using var client = new SmtpClient(_options.Host, _options.Port)
        {
            EnableSsl = _options.EnableSsl,
            Credentials = new NetworkCredential(_options.Username, _options.Password)
        };
        await client.SendMailAsync(message, ct);
        _logger.LogInformation("Cotización enviada por SMTP a {Cantidad} destinatarios.", destinatarios.Count);
    }

    private void ValidarConfiguracion()
    {
        if (string.IsNullOrWhiteSpace(_options.Host) ||
            string.IsNullOrWhiteSpace(_options.FromEmail))
            throw new InvalidOperationException("La configuración SMTP está incompleta.");
    }

    private static string EnmascararEmail(string email)
    {
        int separator = email.IndexOf('@');
        if (separator <= 0 || separator == email.Length - 1) return "***";
        return $"{email[0]}***@{email[(separator + 1)..]}";
    }
}
