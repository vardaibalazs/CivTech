using Foundation.Logic.Interfaces;
using Foundation.Models.TerkepEsMunkamenet;

namespace Foundation.Data.Repositories;

/// <summary>
/// MySQL implementáció a szerveroldali JSON játékállapot-mentések kezeléséhez.
/// </summary>
public class MentesRepository : IMentesRepository
{
    private readonly MySqlDbContext _dbContext;

    public MentesRepository(MySqlDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Mentes? KeresIdAlapjan(int mentesId)
    {
        throw new NotImplementedException();
    }

    public List<Mentes> ListazasJatekosAlapjan(int jatekosId)
    {
        throw new NotImplementedException();
    }

    public List<Mentes> OsszesMentesListazasa(string? felhasznalonevSzuro = null)
    {
        throw new NotImplementedException();
    }

    public int Ment(Mentes mentes)
    {
        throw new NotImplementedException();
    }

    public bool Torol(int mentesId)
    {
        throw new NotImplementedException();
    }
}