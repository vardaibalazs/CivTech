using Foundation.Models.Enums;

namespace Foundation.Models.TerkepEsMunkamenet;

/// <summary>
/// A földgömb-imitáló 2D cellarács és generálási szabályainak reprezentációja (H4 4.6.4).
/// </summary>
public class Terkep
{
    public const int AlapertelmezettCellaMeretPx = 80;

    public int Szelesseg { get; set; }
    public int Magassag { get; set; }
    public int CellaMeretPx { get; set; } = AlapertelmezettCellaMeretPx;
    public int Seed { get; set; }

    /// <summary>
    /// Kompozíció (1 : 300..1600): kétdimenziós tömbként implementált cellarács.
    /// </summary>
    public Cella[,] Cellak { get; set; } = new Cella[0, 0];

    public void General(JatekBeallitasok beallitas)
    {
        throw new NotImplementedException();
    }

    public Cella CellaLekerese(int x, int y)
    {
        throw new NotImplementedException();
    }

    public (int X, int Y) KoordinataAtforditas(int x, int y)
    {
        throw new NotImplementedException();
    }

    public List<Cella> SzomszedokLekerese(int x, int y, bool atlosEngedelyezett)
    {
        throw new NotImplementedException();
    }

    public bool SzomszedsagiSzabalyEllenorzes(int x, int y, Tereptipus tipus)
    {
        throw new NotImplementedException();
    }
}
