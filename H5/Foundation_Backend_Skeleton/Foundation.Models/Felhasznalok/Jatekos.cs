using Foundation.Models.TerkepEsMunkamenet;

namespace Foundation.Models.Felhasznalok;

/// <summary>
/// A játék böngészőből játszó végfelhasználója (H4 3.6.2).
/// </summary>
public class Jatekos : Felhasznalo
{
    private int lejatszottMeccsek;
    private int megnyertMeccsek;
    private string feluletBeallitasokJson = "{}";

    public int LejatszottMeccsek
    {
        get => lejatszottMeccsek;
        set => lejatszottMeccsek = value;
    }

    public int MegnyertMeccsek
    {
        get => megnyertMeccsek;
        set => megnyertMeccsek = value;
    }

    public string FeluletBeallitasokJson
    {
        get => feluletBeallitasokJson;
        set => feluletBeallitasokJson = value;
    }

    /// <summary>Asszociáció: a játékos mentett mérkőzései.</summary>
    public List<Mentes> Mentesek { get; set; } = new();

    public string ProfilLekerese()
    {
        throw new NotImplementedException();
    }

    public List<Mentes> MentesekListazasa()
    {
        throw new NotImplementedException();
    }

    public void StatisztikaFrissites(bool nyert)
    {
        throw new NotImplementedException();
    }
}
