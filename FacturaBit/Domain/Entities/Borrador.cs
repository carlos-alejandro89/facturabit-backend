using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;
using FacturaBit.Domain.Interfaces;

namespace FacturaBit.Domain.Entities;

[Table("borradores")]
public sealed class Borrador : IEntity
{
    [Key]
    public int Id { get; set; }
    public int RedComercialId { get; set; }
    public RedComercial RedComercial { get; set; } = null!;
    [MaxLength(36)]
    public string EmisorGuid { get; set; } = string.Empty;
    [MaxLength(180)]
    public string ReceptorNombre { get; set; } = string.Empty;
    [MaxLength(13)]
    public string ReceptorRfc { get; set; } = string.Empty;
    [Column(TypeName = "jsonb")]
    public JsonDocument Contenido { get; set; } = null!;
    [MaxLength(36)]
    public string Guid { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
