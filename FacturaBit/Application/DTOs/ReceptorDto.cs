namespace FacturaBit.Application.DTOs;

public sealed class ReceptorDto
{
    public required string Guid { get; init; }
    public required string RazonSocial { get; init; }
    public required string Rfc { get; init; }
    public required string CodigoPostal { get; init; }
    public string? CorreoElectronico { get; init; }
    public int SatRegimenFiscalId { get; init; }
    public required string SatRegimenFiscalClave { get; init; }
    public required string SatRegimenFiscalNombre { get; init; }
}

public sealed class CrearReceptorDto
{
    public required string RazonSocial { get; init; }
    public required string Rfc { get; init; }
    public required string CodigoPostal { get; init; }
    public string? CorreoElectronico { get; init; }
    public int SatRegimenFiscalId { get; init; }
}
