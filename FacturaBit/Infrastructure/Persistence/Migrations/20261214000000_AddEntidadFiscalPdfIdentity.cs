using FacturaBit.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FacturaBit.Infrastructure.Persistence.Migrations;

[DbContext(typeof(AppDBContext))]
[Migration("20261214000000_AddEntidadFiscalPdfIdentity")]
public sealed class AddEntidadFiscalPdfIdentity : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(name: "plantilla_pdf", table: "entidades_fiscales", type: "character varying(30)", maxLength: 30, nullable: false, defaultValue: "carti-verde");
        migrationBuilder.AddColumn<string>(name: "logo_base64", table: "entidades_fiscales", type: "text", nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "plantilla_pdf", table: "entidades_fiscales");
        migrationBuilder.DropColumn(name: "logo_base64", table: "entidades_fiscales");
    }
}
