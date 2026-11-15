using System.Security.Claims;
using FacturaBit.Api.Contracts.Responses;
using FacturaBit.Application.Abstractions;
using FacturaBit.Application.DTOs;
using FacturaBit.Application.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FacturaBit.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/borradores")]
public sealed class BorradoresController : ControllerBase
{
    private readonly IBorradorService _service;
    private readonly ILogger<BorradoresController> _logger;
    public BorradoresController(IBorradorService service, ILogger<BorradoresController> logger) { _service = service; _logger = logger; }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<BorradorDto>>> Guardar(GuardarBorradorDto request, CancellationToken cancellationToken)
    {
        string? redGuid = User.FindFirstValue("red_comercial_guid");
        if (string.IsNullOrWhiteSpace(redGuid)) return Unauthorized(Response<BorradorDto>(false, "La sesión no contiene una organización válida.", 401, null));
        try
        {
            BorradorDto result = await _service.GuardarAsync(redGuid, request, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, Response(true, "Borrador guardado correctamente.", 201, result));
        }
        catch (ArgumentException exception) { return BadRequest(Response<BorradorDto>(false, exception.Message, 400, null)); }
        catch (EntidadNoEncontradaException exception) { return NotFound(Response<BorradorDto>(false, exception.Message, 404, null)); }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Error inesperado al guardar el borrador de factura.");
            return StatusCode(500, Response<BorradorDto>(false, "Ocurrió un error inesperado al guardar el borrador.", 500, null));
        }
    }

    private static ApiResponse<T> Response<T>(bool success, string message, int code, T? data) => new() { Success = success, Mensaje = message, HttpCode = code, Data = data };
}
