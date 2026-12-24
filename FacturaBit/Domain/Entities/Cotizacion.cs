using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace FacturaBit.Domain.Entities;

[Table("cotizaciones")]
public sealed class Cotizacion
{
    public const string Completada = "a9c3ee31-6bb3-4e4c-8d12-80a455bd635f";
    public const string Facturada = "9f805572-e48e-49ff-886d-97b4c8f94085";
    public long Folio { get; set; }
    public int Id { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public int RedComercialId { get; set; }
    public int EntidadFiscalId { get; set; }
    public EntidadFiscal Emisor { get; set; } = null!;
    public int EstatusId { get; set; }
    public Estatus Estatus { get; set; } = null!;
    [MaxLength(180)] public string ReceptorNombre { get; set; } = "";
    [MaxLength(13)] public string ReceptorRfc { get; set; } = "";
    [Column(TypeName = "jsonb")] public JsonDocument Contenido { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public Guid? CfdiUuid { get; set; }
}
