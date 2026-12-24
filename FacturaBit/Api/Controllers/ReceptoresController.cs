using System.Security.Claims;
using FacturaBit.Api.Contracts.Requests;
using FacturaBit.Api.Contracts.Responses;
using FacturaBit.Application.Abstractions;
using FacturaBit.Application.DTOs;
using FacturaBit.Application.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FacturaBit.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/receptores")]
public sealed class ReceptoresController(IReceptorService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<ReceptorDto>>>> Buscar(
        [FromQuery] string? busqueda,
        CancellationToken cancellationToken)
    {
        string? redComercialGuid = User.FindFirstValue("red_comercial_guid");
        if (redComercialGuid is null)
        {
            return Unauthorized(Respuesta<IReadOnlyCollection<ReceptorDto>>(
                false, "La sesión no contiene una organización válida.", StatusCodes.Status401Unauthorized, null));
        }

        IReadOnlyCollection<ReceptorDto> receptores =
            await service.BuscarAsync(redComercialGuid, busqueda, cancellationToken);
        return Ok(Respuesta(true, "Clientes obtenidos correctamente.", StatusCodes.Status200OK, receptores));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ReceptorDto>>> Crear(
        CrearReceptorRequest request,
        CancellationToken cancellationToken)
    {
        string? redComercialGuid = User.FindFirstValue("red_comercial_guid");
        if (redComercialGuid is null)
        {
            return Unauthorized(Respuesta<ReceptorDto>(
                false, "La sesión no contiene una organización válida.", StatusCodes.Status401Unauthorized, null));
        }

        try
        {
            ReceptorDto receptor = await service.CrearAsync(redComercialGuid, new CrearReceptorDto
            {
                RazonSocial = request.RazonSocial,
                Rfc = request.Rfc,
                CodigoPostal = request.CodigoPostal,
                CorreoElectronico = request.CorreoElectronico,
                SatRegimenFiscalId = request.SatRegimenFiscalId
            }, cancellationToken);

            return StatusCode(StatusCodes.Status201Created,
                Respuesta(true, "Cliente creado correctamente.", StatusCodes.Status201Created, receptor));
        }
        catch (EntidadNoEncontradaException exception)
        {
            return NotFound(Respuesta<ReceptorDto>(false, exception.Message, StatusCodes.Status404NotFound, null));
        }
        catch (ConflictoException exception)
        {
            return Conflict(Respuesta<ReceptorDto>(false, exception.Message, StatusCodes.Status409Conflict, null));
        }
    }

    private static ApiResponse<T> Respuesta<T>(bool success, string mensaje, int httpCode, T? data) => new()
    {
        Success = success,
        Mensaje = mensaje,
        HttpCode = httpCode,
        Data = data
    };
}
