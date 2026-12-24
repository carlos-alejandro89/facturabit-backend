using Microsoft.EntityFrameworkCore;

namespace FacturaBit.Infrastructure.Persistence;

public static class Folios
{
    public static async Task<long> ReservarAsync(AppDBContext db, int emisor, string tipo, CancellationToken ct)
    {
        var rows = await db.Database.SqlQuery<long>($"""
            INSERT INTO folios_emisor (entidad_fiscal_id, tipo, siguiente)
            VALUES ({emisor}, {tipo}, 2)
            ON CONFLICT (entidad_fiscal_id, tipo) DO UPDATE SET siguiente = folios_emisor.siguiente + 1
            RETURNING siguiente - 1 AS "Value"
            """).ToListAsync(ct);
        return rows.Single();
    }

    public static Task<int> ConfigurarAsync(AppDBContext db, int emisor, string tipo, long siguiente, CancellationToken ct) =>
        db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO folios_emisor (entidad_fiscal_id, tipo, siguiente)
            VALUES ({emisor}, {tipo}, {siguiente})
            ON CONFLICT (entidad_fiscal_id, tipo) DO UPDATE SET siguiente = EXCLUDED.siguiente
            WHERE folios_emisor.siguiente <= EXCLUDED.siguiente
            """, ct);
}
