using FacturaBit.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FacturaBit.Infrastructure.Persistence.Seeders;

public static class SatUnidadesMedidaSeeder
{
    public static void SeedSatUnidadesMedida(this ModelBuilder modelBuilder)
    {
        var createdAt = new DateTime(2022, 4, 29, 17, 21, 55, DateTimeKind.Utc);
        var updatedAt = new DateTime(2026, 3, 6, 3, 8, 5, DateTimeKind.Utc);
        modelBuilder.Entity<SatUnidadesMedida>().HasData(
            Unit(1,"H2","MEDIO LITRO","e8dfddaa-078b-4868-a09f-4240f1d25be2"), Unit(2,"LTR","LITRO","0fc828ce-6847-4658-99bd-f065ea9b5fea"),
            Unit(3,"H87","PIEZA","ed5180cb-78de-4f13-81f1-8ce5305ba506"), Unit(4,"KGM","KILOGRAMO","69a62d2b-07ca-432c-bf88-95e2180556b7"),
            Unit(5,"MTR","METRO","67a335dd-f8ef-498b-96a7-57cb7216bfbf"), Unit(6,"GLI","GALON","4a023b57-d12f-459c-971f-1229dbeafe68"),
            Unit(7,"XBX","CAJA","3958333d-852f-4875-b4d8-8607de850e88"), Unit(8,"XKI","KIT","380a7fb7-1e5b-4aba-9c18-9506c4f4458a"),
            Unit(9,"XPK","PAQUETE","1c7ce960-a0cf-4b90-9f42-02905a1aa53c"), Unit(10,"E48","UNIDAD DE SERVICIO","8a9829f1-24b6-42c3-bcad-0e2078d3df01"),
            Unit(11,"XLT","LOTE","aaa67487-b531-4f2f-9094-ec08da20e19e"), Unit(12,"ACT","ACTIVIDAD","908e1cea-da2d-4ddb-b719-60dd14c227a0"),
            Unit(13,"MTK","MTR CUADRADO","db210696-e761-4f7b-adfa-66bc660ed349")
        );

        SatUnidadesMedida Unit(int id, string clave, string nombre, string guid) => new()
        { Id = id, Clave = clave, NombreUnidad = nombre, DescripcionUso = nombre, IsActive = true, CreatedAt = createdAt, UpdatedAt = updatedAt, Guid = guid };
    }
}
