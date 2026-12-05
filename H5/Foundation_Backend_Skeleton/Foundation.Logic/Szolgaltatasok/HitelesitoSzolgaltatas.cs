using Foundation.Logic.Interfaces;
using Foundation.Models.Felhasznalok;

namespace Foundation.Logic.Szolgaltatasok;

/// <summary>
/// Vezérlő szolgáltatás a felhasználókezelési és hitelesítési use-case-ekhez (H4 3.1. ábra).
/// </summary>
public class HitelesitoSzolgaltatas
{
    private readonly IFelhasznaloRepository? _felhasznaloRepository;
    private readonly IJelszoKezelo? _jelszoKezelo;

    public HitelesitoSzolgaltatas(
        IFelhasznaloRepository? felhasznaloRepository = null,
        IJelszoKezelo? jelszoKezelo = null)
    {
        _felhasznaloRepository = felhasznaloRepository;
        _jelszoKezelo = jelszoKezelo;
    }

    public Jatekos Regisztracio(string felhasznalonev, string email, string jelszo)
    {
        throw new NotImplementedException();
    }

    public MunkamenetToken Bejelentkezes(string email, string jelszo)
    {
        throw new NotImplementedException();
    }

    public void Kijelentkezes(string tokenErtek)
    {
        throw new NotImplementedException();
    }

    public void JelszoVisszaallitasKeres(string email)
    {
        throw new NotImplementedException();
    }

    public bool JelszoModositasTokennel(string resetToken, string ujJelszo)
    {
        throw new NotImplementedException();
    }

    public Felhasznalo? JogosultsagEllenorzes(string tokenErtek, bool adminKotelezo = false)
    {
        throw new NotImplementedException();
    }
}
