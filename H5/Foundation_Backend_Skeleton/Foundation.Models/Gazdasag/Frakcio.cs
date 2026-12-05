using Foundation.Models.Enums;
using Foundation.Models.KatonasagEsTechnologia;

namespace Foundation.Models.Gazdasag;

/// <summary>
/// Egy civilizáció (játékos vagy AI) reprezentációja (H4 5.6.1).
/// </summary>
public class Frakcio
{
    public int FrakcioId { get; set; }
    public string Nev { get; set; } = string.Empty;
    public FrakcioTipus Tipus { get; set; }
    public Tereptipus HazaiBiom { get; set; }
    public bool AiVezerelt { get; set; }
    public int DiplomaciaiViszony { get; set; }
    public bool Kiesett { get; set; }

    /// <summary>Kompozíció (1 : 1): a frakció nyersanyagkészlete.</summary>
    public NyersanyagKeszlet Keszlet { get; set; } = new();

    /// <summary>Kompozíció (1 : 0..*): a frakció által birtokolt városok.</summary>
    public List<Varos> Varosok { get; set; } = new();

    /// <summary>Kompozíció (1 : 0..*): a frakció által irányított egységek.</summary>
    public List<Egyseg> Egysegek { get; set; } = new();

    /// <summary>Kompozíció (1 : 1): a frakció 5 korszakos technológiai fája.</summary>
    public TechnologiaiFa TechnologiaiFa { get; set; } = new();

    /// <summary>Asszociáció (1 : 0..*): aktív vagy lezárt kereskedelmi ajánlatok.</summary>
    public List<KereskedelmiAjanlat> KereskedelmiAjanlatok { get; set; } = new();

    public float BiomBonuszLekerese(Tereptipus tereptipus)
    {
        throw new NotImplementedException();
    }

    public void KorVegiTermelesBegyujtese()
    {
        throw new NotImplementedException();
    }

    public bool AktivE()
    {
        throw new NotImplementedException();
    }
}
