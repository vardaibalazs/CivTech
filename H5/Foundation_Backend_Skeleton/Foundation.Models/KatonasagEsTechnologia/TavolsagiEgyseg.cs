using Foundation.Models.TerkepEsMunkamenet;

namespace Foundation.Models.KatonasagEsTechnologia;

/// <summary>
/// Távolsági harci egység (pl. Íjász) lőtávolsággal (H4 6.6.2).
/// </summary>
public class TavolsagiEgyseg : Egyseg
{
    public int Lotavolsag { get; set; } = 2;

    public List<Egyseg> CelpontokLekerese(Terkep terkep)
    {
        throw new NotImplementedException();
    }

    public int TavolsagiTamadas(Egyseg celpont)
    {
        throw new NotImplementedException();
    }
}
