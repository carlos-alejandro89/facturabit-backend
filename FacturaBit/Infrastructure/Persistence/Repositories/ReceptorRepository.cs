using FacturaBit.Application.Abstractions;
using FacturaBit.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FacturaBit.Infrastructure.Persistence.Repositories;

public sealed class ReceptorRepository(AppDBContext dbContext) : IReceptorRepository
{
    public async Task<IReadOnlyCollection<Receptor>> BuscarAsync(string redComercialGuid, string? busqueda, CancellationToken cancellationToken)
    {
        IQueryable<Receptor> query = dbContext.Set<Receptor>().AsNoTracking()
            .Include(item => item.SatRegimenFiscal)
            .Where(item => item.RedComercial.Guid == redComercialGuid);
        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            string term = busqueda.Trim().ToUpperInvariant();
            query = query.Where(item => item.RazonSocial.ToUpper().Contains(term)
                || item.Rfc.ToUpper().Contains(term)
                || (item.CorreoElectronico != null && item.CorreoElectronico.ToUpper().Contains(term)));
        }
        return await query.OrderBy(item => item.RazonSocial).Take(50).ToArrayAsync(cancellationToken);
    }

    public Task<RedComercial?> ObtenerRedComercialAsync(string guid, CancellationToken cancellationToken) =>
        dbContext.Set<RedComercial>().SingleOrDefaultAsync(item => item.Guid == guid, cancellationToken);
    public Task<SatRegimenFiscal?> ObtenerRegimenFiscalAsync(int id, CancellationToken cancellationToken) =>
        dbContext.Set<SatRegimenFiscal>().SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
    public Task<bool> ExisteRfcAsync(int redComercialId, string rfc, CancellationToken cancellationToken) =>
        dbContext.Set<Receptor>().AnyAsync(item => item.RedComercialId == redComercialId && item.Rfc == rfc, cancellationToken);
    public async Task AgregarAsync(Receptor receptor, CancellationToken cancellationToken)
    {
        dbContext.Add(receptor);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
