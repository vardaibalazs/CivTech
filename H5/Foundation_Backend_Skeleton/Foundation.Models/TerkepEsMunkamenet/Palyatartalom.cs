namespace Foundation.Models.TerkepEsMunkamenet;

/// <summary>
/// A cellákon elhelyezhető erőforrások és speciális elemek közös absztrakt bázisosztálya (H4 4.1.3).
/// </summary>
public abstract class Palyatartalom
{
    protected int tartalomId;
    protected string nev = string.Empty;
    protected bool kitermelve;

    public int TartalomId
    {
        get => tartalomId;
        set => tartalomId = value;
    }

    public string Nev
    {
        get => nev;
        set => nev = value;
    }

    public bool Kitermelve
    {
        get => kitermelve;
        set => kitermelve = value;
    }

    public abstract string BonuszLekerese();
}
