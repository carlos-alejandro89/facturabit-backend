using FacturaBit.Application.Abstractions;
using FacturaBit.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FacturaBit.Infrastructure.Persistence.Repositories;

public sealed class BorradorRepository : IBorradorRepository
{
    private readonly AppDBContext _dbContext;
    public BorradorRepository(AppDBContext dbContext) => _dbContext = dbContext;

    public Task<RedComercial?> ObtenerRedComercialAsync(string redComercialGuid, CancellationToken cancellationToken) =>
        _dbContext.Set<RedComercial>().SingleOrDefaultAsync(item => item.Guid == redComercialGuid, cancellationToken);

    public async Task AgregarAsync(Borrador borrador, CancellationToken cancellationToken)
    {
        _dbContext.Add(borrador);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
