using Foundation.Models.Enums;

namespace Foundation.Models.TerkepEsMunkamenet;

/// <summary>
/// Kitermelhető nyersanyag-lelőhely egy cellán (Fa, Kő, Vas, Nemesfém, Állatok) (H4 4.6.6).
/// </summary>
public class NyersanyagLelohely : Palyatartalom
{
    public NyersanyagTipus NyersanyagTipus { get; set; }
    public int AlapHozam { get; set; }
    public bool KesobbFelfedezheto { get; set; }

    public int Kitermeles(float frakcioBonusz)
    {
        throw new NotImplementedException();
    }

    public override string BonuszLekerese()
    {
        throw new NotImplementedException();
    }
}
