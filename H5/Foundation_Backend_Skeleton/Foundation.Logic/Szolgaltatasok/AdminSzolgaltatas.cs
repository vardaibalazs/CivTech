using Foundation.Logic.Interfaces;
using Foundation.Models.Felhasznalok;
using Foundation.Models.TerkepEsMunkamenet;

namespace Foundation.Logic.Szolgaltatasok;

/// <summary>
/// Adminisztrátori use-case-eket (balance, mentések, fiókok kezelése) koordináló szolgáltatás (H4 3.2. ábra).
/// </summary>
public class AdminSzolgaltatas
{
    private readonly IFelhasznaloRepository? _felhasznaloRepository;
    private readonly IMentesRepository? _mentesRepository;
    private readonly IBalanceRepository? _balanceRepository;
    private readonly INaploRepository? _naploRepository;

    public AdminSzolgaltatas(
        IFelhasznaloRepository? felhasznaloRepository = null,
        IMentesRepository? mentesRepository = null,
        IBalanceRepository? balanceRepository = null,
        INaploRepository? naploRepository = null)
    {
        _felhasznaloRepository = felhasznaloRepository;
        _mentesRepository = mentesRepository;
        _balanceRepository = balanceRepository;
        _naploRepository = naploRepository;
    }

    public bool BalanceModositas(int adminId, string parameterKulcs, float ujErtek)
    {
        throw new NotImplementedException();
    }

    public List<BalanceKonfiguracio> BalanceParameterekLekerese()
    {
        throw new NotImplementedException();
    }

    public List<Mentes> MentesekListazasa(string? felhasznalonevSzuro = null)
    {
        throw new NotImplementedException();
    }

    public bool MentesTorlese(int adminId, int mentesId)
    {
        throw new NotImplementedException();
    }

    public bool FiokInaktivalasa(int adminId, int celFelhasznaloId, string indok)
    {
        throw new NotImplementedException();
    }

    public bool FiokUjraaktivalasa(int adminId, int celFelhasznaloId)
    {
        throw new NotImplementedException();
    }

    public bool FiokTorlese(int adminId, int celFelhasznaloId)
    {
        throw new NotImplementedException();
    }

    public bool JelszoResetKuldese(int adminId, int celFelhasznaloId)
    {
        throw new NotImplementedException();
    }
}
