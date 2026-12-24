using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FacturaBit.Infrastructure.Persistence.Migrations;

[DbContext(typeof(AppDBContext))]
[Migration("20261217000000_AddCertificateSoftDelete")]
public sealed class AddCertificateSoftDelete : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "deleted_at",
            table: "certificados_fiscales",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.Sql("""
            UPDATE certificados_fiscales
            SET numero_serie = convert_from(decode(numero_serie, 'hex'), 'UTF8')
            WHERE numero_serie ~ '^(3[0-9])+$'
              AND length(numero_serie) % 2 = 0;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "deleted_at",
            table: "certificados_fiscales");
    }
}
