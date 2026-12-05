using Foundation.Models.Felhasznalok;

namespace Foundation.Logic.Interfaces;

/// <summary>
/// Adatbázis-hozzáférési interfész a felhasználókhoz és munkamenet-tokenekhez.
/// A MySQL implementációt a Foundation.Data réteg biztosítja.
/// </summary>
public interface IFelhasznaloRepository
{
    Felhasznalo? KeresIdAlapjan(int felhasznaloId);
    Felhasznalo? KeresEmailAlapjan(string email);
    Felhasznalo? KeresFelhasznalonevAlapjan(string felhasznalonev);
    void Letrehoz(Felhasznalo felhasznalo);
    void Frissit(Felhasznalo felhasznalo);
    void Torol(int felhasznaloId);

    void TokenMentese(MunkamenetToken token);
    MunkamenetToken? TokenKeresese(string tokenErtek);
    void OsszesTokenErvenytelenitese(int felhasznaloId);

    void ResetKerelemMentese(JelszoVisszaallitoKerelem kerelem);
    JelszoVisszaallitoKerelem? ResetKerelemKeresese(string resetToken);
}
