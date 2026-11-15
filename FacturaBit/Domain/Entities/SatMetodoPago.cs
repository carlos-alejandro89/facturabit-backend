using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FacturaBit.Domain.Interfaces;

namespace FacturaBit.Domain.Entities;

[Table("sat_metodos_pago")]
public class SatMetodoPago : IEntity
{
    [Key]
    [Column(Order = 1)]
    public int Id { get; set; }
    [Column(Order = 2)]
    public string Clave { get; set; }
    [Column(Order = 3)]
    public string Descripcion { get; set; }
    [Column(Order = 4)]
    public bool IsActive { get; set; }
    public string Guid { get; set; }
}