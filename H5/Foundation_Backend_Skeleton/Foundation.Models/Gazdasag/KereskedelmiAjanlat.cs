using Foundation.Models.Enums;

namespace Foundation.Models.Gazdasag;

/// <summary>
/// Játékos és AI közötti Nemesfém-alapú csereajánlat (H4 5.6.7).
/// </summary>
public class KereskedelmiAjanlat
{
    public int AjanlatId { get; set; }
    public int KuldoFrakcioId { get; set; }
    public int FogadoFrakcioId { get; set; }
    public Dictionary<NyersanyagTipus, int> Felajanlott { get; set; } = new();
    public Dictionary<NyersanyagTipus, int> Kert { get; set; } = new();
    public int ExtraNemesfemIgeny { get; set; }
    public AjanlatAllapot Allapot { get; set; } = AjanlatAllapot.Letrehozva;

    public bool Veglegesit()
    {
        throw new NotImplementedException();
    }

    public void Elutasit()
    {
        throw new NotImplementedException();
    }
}
