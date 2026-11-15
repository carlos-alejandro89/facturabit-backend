using System.Text.Json;

namespace FacturaBit.Application.DTOs;

public sealed class GuardarBorradorDto
{
    public string EmisorGuid { get; set; } = string.Empty;
    public string ReceptorNombre { get; set; } = string.Empty;
    public string ReceptorRfc { get; set; } = string.Empty;
    public JsonElement Contenido { get; set; }
}

public sealed class BorradorDto
{
    public string Guid { get; set; } = string.Empty;
    public string EmisorGuid { get; set; } = string.Empty;
    public string ReceptorNombre { get; set; } = string.Empty;
    public string ReceptorRfc { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
