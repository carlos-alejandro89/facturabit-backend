using System.Security.Claims;
using System.Net.Mail;
using System.Text.Json;
using FacturaBit.Application.Abstractions;
using FacturaBit.Application.DTOs;
using FacturaBit.Domain.Entities;
using FacturaBit.Infrastructure.Persistence;
using FacturaBit.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace FacturaBit.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/cotizaciones")]
public sealed class CotizacionesController(AppDBContext db) : ControllerBase
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private string? Red => User.FindFirstValue("red_comercial_guid");
    private IQueryable<Cotizacion> Visibles => db.Set<Cotizacion>().AsNoTracking()
        .Where(c => db.Set<RedComercial>().Any(r => r.Id == c.RedComercialId && r.Guid == Red))
        .Include(c => c.Emisor).Include(c => c.Estatus);

    [HttpGet]
    public async Task<ActionResult<CotizacionDto[]>> Listar(CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(Red)) return Unauthorized();
        return (await Visibles.OrderByDescending(c => c.Id).ToArrayAsync(ct)).Select(Map).ToArray();
    }

    [HttpPost]
    public async Task<ActionResult<CotizacionDto>> Crear(GuardarBorradorDto request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(Red)) return Unauthorized();
        var redId = await db.Set<RedComercial>().Where(r => r.Guid == Red).Select(r => (int?)r.Id).SingleOrDefaultAsync(ct);
        if (redId is null) return Unauthorized();
        var emisor = await db.Set<EntidadFiscal>().SingleOrDefaultAsync(e => e.Guid == request.EmisorGuid &&
            e.RedesComerciales.Any(r => r.RedComercial.Guid == Red), ct);
        if (emisor is null) return NotFound(new { mensaje = "No se encontró el emisor en tu organización." });

        if (request.Contenido.ValueKind != JsonValueKind.Object ||
            string.IsNullOrWhiteSpace(request.ReceptorNombre) || request.ReceptorNombre.Length > 180 ||
            string.IsNullOrWhiteSpace(request.ReceptorRfc) || request.ReceptorRfc.Length > 13 ||
            !request.Contenido.TryGetProperty("receiver", out var receiver) || receiver.ValueKind != JsonValueKind.Object ||
            !request.Contenido.TryGetProperty("items", out var items))
            return BadRequest(new { mensaje = "Captura un cliente y al menos un concepto." });

        foreach (var campo in new[] { "vigencia", "tiempoEntrega" })
        {
            if (!request.Contenido.TryGetProperty(campo, out var valor) || valor.ValueKind == JsonValueKind.Null) continue;
            if (valor.ValueKind != JsonValueKind.String)
                return BadRequest(new { mensaje = "Las condiciones comerciales no tienen el formato esperado." });
            var texto = valor.GetString()!;
            if ((campo == "tiempoEntrega" && texto.Length > 160) ||
                (campo == "vigencia" && texto.Length > 0 && !DateOnly.TryParseExact(texto, "yyyy-MM-dd", out _)))
                return BadRequest(new { mensaje = "Revisa la vigencia o el tiempo de entrega." });
        }

        ConceptoCotizacion[]? conceptos;
        try { conceptos = items.Deserialize<ConceptoCotizacion[]>(JsonOptions); }
        catch (JsonException) { return BadRequest(new { mensaje = "Los conceptos no tienen el formato esperado." }); }
        if (conceptos is null || conceptos.Length == 0 || conceptos.Any(c => c is null ||
            string.IsNullOrWhiteSpace(c.Description) || c.Quantity <= 0 || c.Quantity > 1_000_000_000m ||
            c.UnitPrice < 0 || c.UnitPrice > 1_000_000_000m || c.Discount < 0 ||
            (c.DiscountType != "amount" && c.DiscountType != "percent") ||
            (c.DiscountType == "percent" ? c.Discount > 100 : c.Discount > c.Importe) ||
            c.TaxRate < 0 || c.TaxRate > 100))
            return BadRequest(new { mensaje = "Revisa las cantidades, precios, impuestos y descuentos." });

        var estado = await db.Set<Estatus>().SingleAsync(e => e.Guid == Cotizacion.Completada, ct);
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var folio = await Folios.ReservarAsync(db, emisor.Id, "cotizacion", ct);
        var cotizacion = new Cotizacion
        {
            Folio = folio, RedComercialId = redId.Value, Emisor = emisor, Estatus = estado,
            ReceptorNombre = request.ReceptorNombre.Trim(), ReceptorRfc = request.ReceptorRfc.Trim().ToUpperInvariant(),
            Contenido = JsonDocument.Parse(request.Contenido.GetRawText()), CreatedAt = DateTime.UtcNow
        };
        db.Add(cotizacion);
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return StatusCode(201, Map(cotizacion));
    }

    [HttpGet("{guid:guid}/pdf")]
    public async Task<IActionResult> Pdf(Guid guid, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(Red)) return Unauthorized();
        var cotizacion = await Visibles.SingleOrDefaultAsync(c => c.Guid == guid, ct);
        if (cotizacion is null) return NotFound();
        return File(GenerarPdf(cotizacion), "application/pdf");
    }

    [HttpGet("{guid:guid}/correo")]
    public async Task<IActionResult> CorreoCliente(Guid guid, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(Red)) return Unauthorized();
        var cotizacion = await Visibles.SingleOrDefaultAsync(c => c.Guid == guid, ct);
        if (cotizacion is null) return NotFound();
        var receiver = cotizacion.Contenido.RootElement.GetProperty("receiver");
        var email = receiver.TryGetProperty("email", out var stored) && stored.ValueKind == JsonValueKind.String ? stored.GetString() : null;
        if (receiver.TryGetProperty("id", out var id) && id.ValueKind == JsonValueKind.String)
        {
            var receptorGuid = id.GetString();
            var receptor = await db.Set<Receptor>().FirstOrDefaultAsync(r =>
                r.RedComercialId == cotizacion.RedComercialId && r.Guid == receptorGuid, ct);
            if (receptor is not null) email = receptor.CorreoElectronico;
        }
        return Ok(new { email });
    }

    public sealed record EnviarCorreoRequest(string?[]? Destinatarios);

    [HttpPost("{guid:guid}/correo")]
    [EnableRateLimiting("ApiClients")]
    public async Task<IActionResult> EnviarCorreo(Guid guid, EnviarCorreoRequest request,
        [FromServices] IEmailService email, [FromServices] ILogger<CotizacionesController> logger, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(Red)) return Unauthorized();
        if (request.Destinatarios is not { Length: >= 1 and <= 10 })
            return BadRequest(new { mensaje = "Agrega entre 1 y 10 destinatarios." });
        var destinatarios = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var destinatario in request.Destinatarios)
        {
            var valor = destinatario?.Trim();
            if (valor is null || valor.Length > 254 || !MailAddress.TryCreate(valor, out var direccion) ||
                !string.Equals(valor, direccion.Address, StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { mensaje = "Revisa que todos los correos sean válidos." });
            destinatarios.Add(direccion.Address);
        }
        var cotizacion = await Visibles.SingleOrDefaultAsync(c => c.Guid == guid, ct);
        if (cotizacion is null) return NotFound();
        try
        {
            await email.EnviarCotizacionAsync(destinatarios.ToArray(), cotizacion.Folio.ToString("D6"),
                cotizacion.Emisor.RazonSocial, GenerarPdf(cotizacion), ct);
            return NoContent();
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "No se pudo enviar por correo la cotización {CotizacionGuid}.", guid);
            return StatusCode(502, new { mensaje = "No se pudo enviar la cotización. Revisa la configuración de correo o inténtalo de nuevo." });
        }
    }

    private static byte[] GenerarPdf(Cotizacion cotizacion) => DocumentPdfService.GenerarCotizacion(cotizacion,
        cotizacion.Contenido.RootElement.GetProperty("items").Deserialize<ConceptoCotizacion[]>(JsonOptions)!);

    private static CotizacionDto Map(Cotizacion c) => new(c.Guid, c.Folio, c.Emisor.Guid, c.ReceptorNombre,
        c.ReceptorRfc, c.CreatedAt, c.CfdiUuid, c.Estatus.Guid == Cotizacion.Facturada, c.Contenido.RootElement.Clone());
}
