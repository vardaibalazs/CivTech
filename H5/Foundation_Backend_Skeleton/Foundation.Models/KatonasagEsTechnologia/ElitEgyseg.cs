using Foundation.Models.Enums;

namespace Foundation.Models.KatonasagEsTechnologia;

/// <summary>
/// Frakció-specifikus elit egység (Nehéz Lovasság, Tevés Íjász, Gorilla Lovas) (H4 6.6.4).
/// </summary>
public class ElitEgyseg : Egyseg
{
    public FrakcioTipus FrakcioTipus { get; set; }
    public string SpecialisKepesseg { get; set; } = string.Empty;
    public bool ElsoTamadasVegrehajtva { get; set; }

    public float SpecialisBonuszSzamitasa(Tereptipus terep)
    {
        throw new NotImplementedException();
    }
}
