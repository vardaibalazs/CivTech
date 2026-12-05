using Foundation.Models.Enums;

namespace Foundation.Models.Felhasznalok;

/// <summary>
/// A rendszerben regisztrált felhasználók (Jatekos, Admin) közös absztrakt bázisosztálya (H4 3.6.1).
/// Passzív adatobjektum hitelesítési segédműveletekkel.
/// </summary>
public abstract class Felhasznalo
{
    protected int azonosito;
    protected string felhasznalonev = string.Empty;
    protected string email = string.Empty;
    protected string jelszoHash = string.Empty;
    protected FiokAllapot allapot = FiokAllapot.Aktiv;
    protected int sikertelenKiserletek;
    protected DateTime? zarolasVege;
    protected DateTime letrehozasIdeje = DateTime.UtcNow;

    public int Azonosito
    {
        get => azonosito;
        set => azonosito = value;
    }

    public string Felhasznalonev
    {
        get => felhasznalonev;
        set => felhasznalonev = value;
    }

    public string Email
    {
        get => email;
        set => email = value;
    }

    public string JelszoHash
    {
        get => jelszoHash;
        set => jelszoHash = value;
    }

    public FiokAllapot Allapot
    {
        get => allapot;
        set => allapot = value;
    }

    public int SikertelenKiserletek
    {
        get => sikertelenKiserletek;
        set => sikertelenKiserletek = value;
    }

    public DateTime? ZarolasVege
    {
        get => zarolasVege;
        set => zarolasVege = value;
    }

    public DateTime LetrehozasIdeje
    {
        get => letrehozasIdeje;
        set => letrehozasIdeje = value;
    }

    /// <summary>Kompozíció (1 : 0..*): a felhasználóhoz tartozó aktív munkamenet-tokenek.</summary>
    public List<MunkamenetToken> MunkamenetTokenek { get; set; } = new();

    /// <summary>Kompozíció (1 : 0..*): a felhasználó jelszó-visszaállítási kérelmei.</summary>
    public List<JelszoVisszaallitoKerelem> JelszoVisszaallitoKerelmek { get; set; } = new();

    public virtual bool JelszoEllenorzes(string jelszo)
    {
        throw new NotImplementedException("A bcrypt hash összehasonlítás a végső implementációban kerül kidolgozásra.");
    }

    public virtual void JelszoFrissites(string ujJelszoHash)
    {
        throw new NotImplementedException();
    }

    public virtual bool BruteForceEllenorzes()
    {
        throw new NotImplementedException();
    }

    public virtual void SikertelenKiserletNovelese()
    {
        throw new NotImplementedException();
    }

    public virtual void SikertelenKiserletekNullazasa()
    {
        throw new NotImplementedException();
    }
}
