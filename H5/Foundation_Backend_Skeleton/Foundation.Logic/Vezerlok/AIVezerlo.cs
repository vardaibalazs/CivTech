using Foundation.Models.Enums;
using Foundation.Models.Gazdasag;
using Foundation.Models.TerkepEsMunkamenet;

namespace Foundation.Logic.Vezerlok;

/// <summary>
/// Aktív vezérlő osztály a gépi ellenfelek döntéshozatalához és kereskedelmi kiértékeléséhez (H4 6.6.9).
/// Tiszteletben tartja a Fog of War-t és a nyersanyag-költségeket.
/// </summary>
public class AIVezerlo
{
    private readonly HarcKezelo _harcKezelo;

    public NehezsegiSzint NehezsegiSzint { get; set; } = NehezsegiSzint.Kozepes;
    public float AgresszivitasSuly { get; set; } = 0.35f;
    public float GazdasagiSuly { get; set; } = 0.40f;
    public float KutatasiSuly { get; set; } = 0.25f;

    public AIVezerlo(HarcKezelo harcKezelo)
    {
        _harcKezelo = harcKezelo;
    }

    public void LepesekKiszamitasaEsVegrehajtasa(Frakcio aiFrakcio, Terkep terkep)
    {
        throw new NotImplementedException();
    }

    public List<Cella> LathatoCellakSzurese(Frakcio aiFrakcio, Terkep terkep)
    {
        throw new NotImplementedException();
    }

    public float KereskedelmiHajlandosagSzamitasa(KereskedelmiAjanlat ajanlat)
    {
        throw new NotImplementedException();
    }
}
