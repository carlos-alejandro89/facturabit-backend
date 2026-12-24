using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FacturaBit.Domain.Interfaces;

namespace FacturaBit.Domain.Entities;

[Table("receptores")]
public sealed class Receptor : IEntity
{
    [Key] public int Id { get; set; }
    public int RedComercialId { get; set; }
    public int SatRegimenFiscalId { get; set; }
    [MaxLength(300)] public string RazonSocial { get; set; } = string.Empty;
    [MaxLength(13)] public string Rfc { get; set; } = string.Empty;
    [MaxLength(5)] public string CodigoPostal { get; set; } = string.Empty;
    [MaxLength(254)] public string? CorreoElectronico { get; set; }
    [MaxLength(36)] public string Guid { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public RedComercial RedComercial { get; set; } = null!;
    public SatRegimenFiscal SatRegimenFiscal { get; set; } = null!;
}
