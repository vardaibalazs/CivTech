using Foundation.Logic.Interfaces;
using Foundation.Models.Felhasznalok;

namespace Foundation.Data.Repositories;

/// <summary>
/// MySQL implementáció a globális játékegyensúlyi (balance) konfigurációk tárolásához.
/// </summary>
public class BalanceRepository : IBalanceRepository
{
    private readonly MySqlDbContext _dbContext;

    public BalanceRepository(MySqlDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public BalanceKonfiguracio? KeresKulcsAlapjan(string parameterKulcs)
    {
        throw new NotImplementedException();
    }

    public List<BalanceKonfiguracio> OsszesLekerese()
    {
        throw new NotImplementedException();
    }

    public void Frissit(BalanceKonfiguracio konfiguracio)
    {
        throw new NotImplementedException();
    }
}