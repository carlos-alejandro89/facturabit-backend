using System.Text.Json;

namespace FacturaBit.Application.DTOs;

public sealed record ConceptoCotizacion(string Description, decimal Quantity, decimal UnitPrice,
    decimal Discount, string DiscountType, decimal TaxRate, string TaxObject)
{
    public string? InternalCode { get; init; }
    public string? SatCode { get; init; }
    public decimal Importe => Quantity * UnitPrice;
    public decimal Descuento => DiscountType == "percent" ? Importe * Discount / 100 : Discount;
    public decimal Iva => TaxObject == "02" ? (Importe - Descuento) * TaxRate / 100 : 0;
}

public sealed record CotizacionDto(Guid Guid, long Folio, string EmisorGuid, string ReceptorNombre, string ReceptorRfc,
    DateTime CreatedAt, Guid? CfdiUuid, bool Facturada, JsonElement Contenido);
