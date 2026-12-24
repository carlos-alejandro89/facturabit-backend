using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace FacturaBit.Infrastructure.Persistence.Migrations;

[DbContext(typeof(AppDBContext))]
[Migration("20261217020000_FoliosPorEmisor")]
public sealed class FoliosPorEmisor : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        CREATE TABLE folios_emisor (
            entidad_fiscal_id integer NOT NULL REFERENCES entidades_fiscales(id) ON DELETE CASCADE,
            tipo text NOT NULL CHECK (tipo IN ('cfdi', 'cotizacion')),
            siguiente bigint NOT NULL CHECK (siguiente > 0),
            PRIMARY KEY (entidad_fiscal_id, tipo)
        );
        ALTER TABLE cotizaciones ADD COLUMN folio bigint;
        WITH numeradas AS (
            SELECT id, row_number() OVER (PARTITION BY entidad_fiscal_id ORDER BY id) AS folio FROM cotizaciones
        )
        UPDATE cotizaciones c SET folio = n.folio FROM numeradas n WHERE c.id = n.id;
        ALTER TABLE cotizaciones ALTER COLUMN folio SET NOT NULL;
        CREATE UNIQUE INDEX ix_cotizaciones_entidad_fiscal_id_folio ON cotizaciones(entidad_fiscal_id, folio);
        INSERT INTO folios_emisor SELECT entidad_fiscal_id, 'cotizacion', max(folio) + 1
            FROM cotizaciones GROUP BY entidad_fiscal_id;
        INSERT INTO folios_emisor
            SELECT entidad_fiscal_id, 'cfdi', max(folio::bigint) + 1
            FROM comprobantes_fiscales WHERE folio ~ '^[0-9]{1,18}$' GROUP BY entidad_fiscal_id;
        """);

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        DROP TABLE folios_emisor;
        ALTER TABLE cotizaciones DROP COLUMN folio;
        """);
}
