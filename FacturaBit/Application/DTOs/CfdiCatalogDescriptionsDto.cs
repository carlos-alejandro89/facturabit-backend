namespace FacturaBit.Application.DTOs;

public sealed class CfdiCatalogDescriptionsDto
{
    public string? RegimenEmisor { get; init; }
    public string? RegimenReceptor { get; init; }
    public string? UsoCfdi { get; init; }
    public string? FormaPago { get; init; }
    public string? MetodoPago { get; init; }
}
