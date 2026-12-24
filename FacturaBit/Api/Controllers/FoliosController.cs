using System.Security.Claims;
using FacturaBit.Domain.Entities;
using FacturaBit.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FacturaBit.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/entidades-fiscales/{guid}/folios")]
public sealed class FoliosController(AppDBContext db) : ControllerBase
{
    public sealed record Configuracion(long? Cfdi, long? Cotizacion);
    private Task<int?> Emisor(string guid, CancellationToken ct)
    {
        var red = User.FindFirstValue("red_comercial_guid");
        return db.Set<EntidadFiscal>().Where(e => e.Guid == guid && red != null &&
            e.RedesComerciales.Any(r => r.RedComercial.Guid == red)).Select(e => (int?)e.Id).SingleOrDefaultAsync(ct);
    }

    [HttpGet]
    public async Task<ActionResult<Configuracion>> Leer(string guid, CancellationToken ct)
    {
        var id = await Emisor(guid, ct);
        if (id is null) return NotFound();
        var rows = await db.Database.SqlQuery<FolioActual>($"""
            SELECT tipo AS "Tipo", siguiente AS "Siguiente" FROM folios_emisor WHERE entidad_fiscal_id = {id.Value}
            """).ToListAsync(ct);
        return new Configuracion(rows.FirstOrDefault(r => r.Tipo == "cfdi")?.Siguiente ?? 1,
            rows.FirstOrDefault(r => r.Tipo == "cotizacion")?.Siguiente ?? 1);
    }

    [HttpPut]
    public async Task<IActionResult> Configurar(string guid, Configuracion request, CancellationToken ct)
    {
        var id = await Emisor(guid, ct);
        if (id is null) return NotFound();
        if (request.Cfdi is <= 0 or > 999999999999999L || request.Cotizacion is <= 0 or > 999999999999999L)
            return BadRequest(new { mensaje = "El folio debe ser un entero positivo de hasta 15 dígitos." });
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        if ((request.Cfdi.HasValue && await Folios.ConfigurarAsync(db, id.Value, "cfdi", request.Cfdi.Value, ct) == 0) ||
            (request.Cotizacion.HasValue && await Folios.ConfigurarAsync(db, id.Value, "cotizacion", request.Cotizacion.Value, ct) == 0))
            return Conflict(new { mensaje = "El folio no puede ser menor al siguiente número disponible." });
        await transaction.CommitAsync(ct);
        return NoContent();
    }

    public sealed record FolioActual(string Tipo, long Siguiente);
}
