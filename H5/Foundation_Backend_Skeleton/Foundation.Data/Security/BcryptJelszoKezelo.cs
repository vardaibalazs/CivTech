using Foundation.Logic.Interfaces;

namespace Foundation.Data.Security;

/// <summary>
/// Bcrypt alapú jelszó hash-elés és ellenőrzés implementációs váza.
/// </summary>
public class BcryptJelszoKezelo : IJelszoKezelo
{
    private const int WorkFactor = 12;

    public string HashKeszites(string nyiltJelszo)
    {
        throw new NotImplementedException();
    }

    public bool Ellenorzes(string nyiltJelszo, string taroltHash)
    {
        throw new NotImplementedException();
    }
}