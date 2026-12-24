using System.ComponentModel.DataAnnotations;

namespace FacturaBit.Api.Contracts.Requests;

public sealed class ActualizarIdentidadVisualRequest
{
    [Required, MaxLength(30)]
    public string PlantillaPdf { get; init; } = "carti-verde";
    public string? LogoBase64 { get; init; }
}
