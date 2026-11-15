namespace FacturaBit.Application.DTOs;

public sealed class SatCatalogoDto
{
    public int Id { get; init; }
    public required string Guid { get; init; }
    public required string Clave { get; init; }
    public required string Descripcion { get; init; }
}
