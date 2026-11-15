using FacturaBit.Api.Contracts.Responses;
using FacturaBit.Application.Abstractions;
using FacturaBit.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FacturaBit.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/sat")]
public sealed class SatCatalogosController(ISatCatalogosService service) : ControllerBase
{
    [HttpGet("unidades-medida")]
    public Task<ActionResult<ApiResponse<IReadOnlyCollection<SatCatalogoDto>>>> Unidades(CancellationToken ct) => Responder(service.ObtenerUnidadesMedidaAsync(ct), "Unidades de medida");

    [HttpGet("usos-cfdi")]
    public Task<ActionResult<ApiResponse<IReadOnlyCollection<SatCatalogoDto>>>> Usos(CancellationToken ct) => Responder(service.ObtenerUsosCfdiAsync(ct), "Usos CFDI");

    [HttpGet("formas-pago")]
    public Task<ActionResult<ApiResponse<IReadOnlyCollection<SatCatalogoDto>>>> Formas(CancellationToken ct) => Responder(service.ObtenerFormasPagoAsync(ct), "Formas de pago");

    [HttpGet("metodos-pago")]
    public Task<ActionResult<ApiResponse<IReadOnlyCollection<SatCatalogoDto>>>> Metodos(CancellationToken ct) => Responder(service.ObtenerMetodosPagoAsync(ct), "Métodos de pago");

    private async Task<ActionResult<ApiResponse<IReadOnlyCollection<SatCatalogoDto>>>> Responder(
        Task<IReadOnlyCollection<SatCatalogoDto>> consulta, string nombre)
    {
        var data = await consulta;
        return Ok(new ApiResponse<IReadOnlyCollection<SatCatalogoDto>> { Success=true, Mensaje=$"{nombre} obtenidos correctamente.", HttpCode=StatusCodes.Status200OK, Data=data });
    }
}
