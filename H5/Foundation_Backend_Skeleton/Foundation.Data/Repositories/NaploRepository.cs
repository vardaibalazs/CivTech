using Foundation.Logic.Interfaces;
using Foundation.Models.Felhasznalok;

namespace Foundation.Data.Repositories;

/// <summary>
/// MySQL implementáció az adminisztrátori műveletek és rendszerhibák naplózásához.
/// </summary>
public class NaploRepository : INaploRepository
{
    private readonly MySqlDbContext _dbContext;

    public NaploRepository(MySqlDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public void Rogzit(NaploBejegyzes bejegyzes)
    {
        throw new NotImplementedException();
    }

    public List<NaploBejegyzes> LegutobbiBejegyzesek(int darab)
    {
        throw new NotImplementedException();
    }
}