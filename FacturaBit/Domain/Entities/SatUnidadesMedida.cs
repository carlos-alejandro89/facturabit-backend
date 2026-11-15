using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FacturaBit.Domain.Interfaces;

namespace FacturaBit.Domain.Entities;

public class SatUnidadesMedida : IEntity
{
    [Key]
    [Column(Order = 1)]
    public int Id { get; set; }
    [Column(Order = 2)]
    public string Clave { get; set; }
    [Column(Order = 3)]
    public string NombreUnidad { get; set; }
    
    [Column(Order = 4)]
    public string DescripcionUso { get; set; }
    
    [Column(Order = 5)]
    public bool IsActive { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string Guid { get; set; }
}