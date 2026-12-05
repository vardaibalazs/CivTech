using Foundation.Models.Enums;
using Foundation.Models.Gazdasag;
using Foundation.Models.KatonasagEsTechnologia;

namespace Foundation.Logic.Vezerlok;

/// <summary>
/// Vezérlő osztály az egységek közötti harcok és városostromok kiértékeléséhez (H4 6.6.5).
/// </summary>
public class HarcKezelo
{
    public string TamadasVegrehajtasa(Egyseg tamado, Egyseg vedekezo, Tereptipus terep)
    {
        throw new NotImplementedException();
    }

    public int SebzesSzamitasa(Egyseg tamado, Egyseg vedekezo, float terepBonusz, float techBonusz)
    {
        throw new NotImplementedException();
    }

    public bool VarosOstrom(Egyseg tamado, Varos varos)
    {
        throw new NotImplementedException();
    }
}
