using FacturaBit.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace FacturaBit.Infrastructure.Persistence.Migrations;

[DbContext(typeof(AppDBContext))]
[Migration("20261114000000_CreateBorradores")]
public sealed class CreateBorradores : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(name: "borradores", columns: table => new
        {
            id = table.Column<int>(type: "integer", nullable: false).Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
            red_comercial_id = table.Column<int>(type: "integer", nullable: false),
            emisor_guid = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
            receptor_nombre = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
            receptor_rfc = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
            contenido = table.Column<System.Text.Json.JsonDocument>(type: "jsonb", nullable: false),
            guid = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
            created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
            updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
        }, constraints: table =>
        {
            table.PrimaryKey("pk_borradores", x => x.id);
            table.ForeignKey(name: "fk_borradores_redes_comeciales_red_comercial_id", column: x => x.red_comercial_id, principalTable: "redes_comeciales", principalColumn: "id", onDelete: ReferentialAction.Cascade);
        });
        migrationBuilder.CreateIndex(name: "ix_borradores_guid", table: "borradores", column: "guid", unique: true);
        migrationBuilder.CreateIndex(name: "ix_borradores_red_comercial_id_created_at", table: "borradores", columns: new[] { "red_comercial_id", "created_at" });
    }
    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.DropTable(name: "borradores");
}
