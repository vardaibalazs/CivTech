namespace Foundation.Models.Felhasznalok;

/// <summary>
/// Kiemelt jogosultságú fejlesztő/adminisztrátor felhasználó (H4 3.6.3).
/// </summary>
public class Admin : Felhasznalo
{
    private int adminSzint;

    public int AdminSzint
    {
        get => adminSzint;
        set => adminSzint = value;
    }

    /// <summary>Irányított asszociáció (1 : 0..*): az admin által létrehozott naplóbejegyzések.</summary>
    public List<NaploBejegyzes> NaploBejegyzesek { get; set; } = new();

    public bool BalanceModositas(string kulcs, float ujErtek)
    {
        throw new NotImplementedException();
    }

    public bool MentesTorlese(int mentesId)
    {
        throw new NotImplementedException();
    }

    public bool FiokInaktivalasa(int felhasznaloId, string indok)
    {
        throw new NotImplementedException();
    }

    public bool FiokUjraaktivalasa(int felhasznaloId)
    {
        throw new NotImplementedException();
    }

    public bool FiokTorlese(int felhasznaloId)
    {
        throw new NotImplementedException();
    }

    public bool JelszoResetKuldese(int felhasznaloId)
    {
        throw new NotImplementedException();
    }
}
