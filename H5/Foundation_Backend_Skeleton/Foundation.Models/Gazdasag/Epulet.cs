using Foundation.Models.Enums;

namespace Foundation.Models.Gazdasag;

/// <summary>
/// A városokban építhető, 1-10-es szintig fejleszthető épületek közös absztrakt bázisosztálya (H4 5.6.4).
/// </summary>
public abstract class Epulet
{
    protected int epuletId;
    protected string nev = string.Empty;
    protected int szint = 1;
    protected int maxSzint = 10;
    protected int alapFaKoltseg;
    protected int alapKoKoltseg;

    public int EpuletId
    {
        get => epuletId;
        set => epuletId = value;
    }

    public string Nev
    {
        get => nev;
        set => nev = value;
    }

    public int Szint
    {
        get => szint;
        set => szint = value;
    }

    public int MaxSzint
    {
        get => maxSzint;
        set => maxSzint = value;
    }

    public int AlapFaKoltseg
    {
        get => alapFaKoltseg;
        set => alapFaKoltseg = value;
    }

    public int AlapKoKoltseg
    {
        get => alapKoKoltseg;
        set => alapKoKoltseg = value;
    }

    /// <summary>Az 1,5x-es szorzó alapján kiszámítja a következő szintlépés költségét.</summary>
    public virtual Dictionary<NyersanyagTipus, int> KovetkezoSzintKoltsege()
    {
        throw new NotImplementedException();
    }

    public virtual bool SzintNoveles()
    {
        throw new NotImplementedException();
    }
}
