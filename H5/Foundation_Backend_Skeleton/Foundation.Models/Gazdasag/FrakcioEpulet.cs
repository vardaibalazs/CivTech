using Foundation.Models.Enums;

namespace Foundation.Models.Gazdasag;

/// <summary>
/// Frakció-specifikus egyedi épület (Lovagi tornák tere, Teve bazár, Lombkorona Szentély) (H4 5.6.6).
/// Saját biomon azonnal 2-es szinten indul.
/// </summary>
public class FrakcioEpulet : Epulet
{
    public FrakcioTipus FrakcioTipus { get; set; }
    public string SpecialisHatas { get; set; } = string.Empty;
    public bool RejtettAIElol { get; set; }

    public int SajatBiomKezdoSzint()
    {
        throw new NotImplementedException();
    }

    public float BonuszAlkalmazasa()
    {
        throw new NotImplementedException();
    }
}
