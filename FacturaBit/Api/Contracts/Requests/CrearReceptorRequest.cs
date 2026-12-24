using System.ComponentModel.DataAnnotations;

namespace FacturaBit.Api.Contracts.Requests;

public sealed class CrearReceptorRequest
{
    [Required, MaxLength(300)] public string RazonSocial { get; init; } = string.Empty;
    [Required, StringLength(13, MinimumLength = 12)] public string Rfc { get; init; } = string.Empty;
    [Required, RegularExpression(@"^\d{5}$", ErrorMessage = "El código postal debe contener 5 dígitos.")] public string CodigoPostal { get; init; } = string.Empty;
    [EmailAddress, MaxLength(254)] public string? CorreoElectronico { get; init; }
    [Range(1, int.MaxValue)] public int SatRegimenFiscalId { get; init; }
}
