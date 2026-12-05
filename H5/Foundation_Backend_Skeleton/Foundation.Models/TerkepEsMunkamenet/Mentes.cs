namespace Foundation.Models.TerkepEsMunkamenet;

/// <summary>
/// Adatbázisban tárolt szerveroldali játékállapot-pillanatkép (H4 4.6.3).
/// </summary>
public class Mentes
{
    public int MentesId { get; set; }
    public int JatekosId { get; set; }
    public string MentesNev { get; set; } = string.Empty;
    public DateTime MentesDatuma { get; set; } = DateTime.UtcNow;
    public int MeretBajtban { get; set; }
    public string JatekAllapotJson { get; set; } = string.Empty;
    public bool Serult { get; set; }

    public bool MentesTarolasa()
    {
        throw new NotImplementedException();
    }

    public string MentesBetoltese()
    {
        throw new NotImplementedException();
    }

    public bool MentesTorlese()
    {
        throw new NotImplementedException();
    }
}
