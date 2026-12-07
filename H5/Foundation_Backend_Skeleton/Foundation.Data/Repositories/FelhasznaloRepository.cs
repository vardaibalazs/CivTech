using Foundation.Logic.Interfaces;
using Foundation.Models.Felhasznalok;

namespace Foundation.Data.Repositories;

/// <summary>
/// MySQL implementáció a felhasználók, munkamenet-tokenek és jelszó-visszaállítási kérelmek tárolásához.
/// </summary>
public class FelhasznaloRepository : IFelhasznaloRepository
{
    private readonly MySqlDbContext _dbContext;

    public FelhasznaloRepository(MySqlDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Felhasznalo? KeresIdAlapjan(int felhasznaloId)
    {
        throw new NotImplementedException();
    }

    public Felhasznalo? KeresEmailAlapjan(string email)
    {
        throw new NotImplementedException();
    }

    public Felhasznalo? KeresFelhasznalonevAlapjan(string felhasznalonev)
    {
        throw new NotImplementedException();
    }

    public void Letrehoz(Felhasznalo felhasznalo)
    {
        throw new NotImplementedException();
    }

    public void Frissit(Felhasznalo felhasznalo)
    {
        throw new NotImplementedException();
    }

    public void Torol(int felhasznaloId)
    {
        throw new NotImplementedException();
    }

    public void TokenMentese(MunkamenetToken token)
    {
        throw new NotImplementedException();
    }

    public MunkamenetToken? TokenKeresese(string tokenErtek)
    {
        throw new NotImplementedException();
    }

    public void OsszesTokenErvenytelenitese(int felhasznaloId)
    {
        throw new NotImplementedException();
    }

    public void ResetKerelemMentese(JelszoVisszaallitoKerelem kerelem)
    {
        throw new NotImplementedException();
    }

    public JelszoVisszaallitoKerelem? ResetKerelemKeresese(string resetToken)
    {
        throw new NotImplementedException();
    }
}