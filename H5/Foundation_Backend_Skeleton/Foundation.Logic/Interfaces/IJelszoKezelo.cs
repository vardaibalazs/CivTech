namespace Foundation.Logic.Interfaces;

/// <summary>
/// Jelszó hash-elés (bcrypt) és ellenőrzés implementációs interfésze.
/// </summary>
public interface IJelszoKezelo
{
    string HashKeszites(string nyiltJelszo);
    bool Ellenorzes(string nyiltJelszo, string taroltHash);
}
