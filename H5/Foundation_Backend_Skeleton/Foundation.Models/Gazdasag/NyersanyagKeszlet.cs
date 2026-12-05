using Foundation.Models.Enums;

namespace Foundation.Models.Gazdasag;

/// <summary>
/// Egy frakció aktuális erőforrásait és a költséglevonást kezelő osztály (H4 5.6.2).
/// </summary>
public class NyersanyagKeszlet
{
    public int Fa { get; set; }
    public int Ko { get; set; }
    public int Vas { get; set; }
    public int Nemesfem { get; set; }
    public int Elelem { get; set; }
    public int TudomanyosPont { get; set; }

    public bool ElegendoE(Dictionary<NyersanyagTipus, int> koltseg)
    {
        throw new NotImplementedException();
    }

    public bool Levonas(Dictionary<NyersanyagTipus, int> koltseg)
    {
        throw new NotImplementedException();
    }

    public void Jovairas(Dictionary<NyersanyagTipus, int> mennyiseg)
    {
        throw new NotImplementedException();
    }

    public int NemesfemLekerese()
    {
        throw new NotImplementedException();
    }
}
