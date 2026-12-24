using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace FacturaBit.Infrastructure.Persistence.Migrations;

[DbContext(typeof(AppDBContext))]
[Migration("20261213000000_CreateReceptores")]
public sealed class CreateReceptores : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "receptores",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                red_comercial_id = table.Column<int>(type: "integer", nullable: false),
                sat_regimen_fiscal_id = table.Column<int>(type: "integer", nullable: false),
                razon_social = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                rfc = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                codigo_postal = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                correo_electronico = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                guid = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_receptores", item => item.id);
                table.ForeignKey(
                    name: "fk_receptores_redes_comeciales_red_comercial_id",
                    column: item => item.red_comercial_id,
                    principalTable: "redes_comeciales",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_receptores_sat_regimen_fiscal_sat_regimen_fiscal_id",
                    column: item => item.sat_regimen_fiscal_id,
                    principalTable: "sat_regimen_fiscal",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(name: "ix_receptores_guid", table: "receptores", column: "guid", unique: true);
        migrationBuilder.CreateIndex(
            name: "ix_receptores_red_comercial_id_rfc",
            table: "receptores",
            columns: new[] { "red_comercial_id", "rfc" },
            unique: true);
        migrationBuilder.CreateIndex(
            name: "ix_receptores_sat_regimen_fiscal_id",
            table: "receptores",
            column: "sat_regimen_fiscal_id");
    }

    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.DropTable(name: "receptores");
}
