using Foundation.Models.Enums;

namespace Foundation.Models.KatonasagEsTechnologia;

/// <summary>
/// Egy konkrét kutatható fejlesztés a technológiai fán (H4 6.6.7).
/// </summary>
public class Technologia
{
    public int TechId { get; set; }
    public string Nev { get; set; } = string.Empty;
    public KorszakTipus Korszak { get; set; }
    public int TudomanyosKoltseg { get; set; }
    public int NyersanyagKoltseg { get; set; }
    public int KutatasiIdoKorben { get; set; }
    public TechnologiaAllapot Allapot { get; set; } = TechnologiaAllapot.Zarolt;
    public string FeloldottHatas { get; set; } = string.Empty;

    /// <summary>Önasszociáció (0..* : 0..*): előfeltétel technológiák azonosítói.</summary>
    public List<int> ElofeltetelTechIdk { get; set; } = new();

    public bool ElofeltetelekTeljesulnekE(List<int> kifejlesztettIdk)
    {
        throw new NotImplementedException();
    }

    public void Felold()
    {
        throw new NotImplementedException();
    }
}
