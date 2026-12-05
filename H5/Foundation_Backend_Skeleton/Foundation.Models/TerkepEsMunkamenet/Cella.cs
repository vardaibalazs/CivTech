using Foundation.Models.Enums;

namespace Foundation.Models.TerkepEsMunkamenet;

/// <summary>
/// A 2D térkép egyetlen 80x80 px-es rácsmezője (H4 4.6.5).
/// </summary>
public class Cella
{
    public int X { get; set; }
    public int Y { get; set; }
    public Tereptipus Tereptipus { get; set; }
    public bool Jarhato { get; set; } = true;
    public bool ViziCella { get; set; }
    public int? BirtokoloFrakcioId { get; set; }

    /// <summary>Aggregáció (1 : 0..1): opcionális nyersanyag-lelőhely a cellán.</summary>
    public NyersanyagLelohely? Lelohely { get; set; }

    /// <summary>Aggregáció (1 : 0..1): opcionális speciális pálya-elem a cellán.</summary>
    public SpecialisElem? SpecialisElem { get; set; }

    public bool SzabadE()
    {
        throw new NotImplementedException();
    }

    public bool JarhatoE(bool hajoepitesKutatva)
    {
        throw new NotImplementedException();
    }

    public int MozgasiKoltsegLekerese(FrakcioTipus frakcioTipus)
    {
        throw new NotImplementedException();
    }
}
