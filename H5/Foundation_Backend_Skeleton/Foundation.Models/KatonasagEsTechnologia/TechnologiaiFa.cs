using Foundation.Models.Enums;
using Foundation.Models.Gazdasag;

namespace Foundation.Models.KatonasagEsTechnologia;

/// <summary>
/// Egy frakció 5 korszakot (Ókor -> Technológiai kor) átfogó fejlesztési fája (H4 6.6.6).
/// </summary>
public class TechnologiaiFa
{
    public KorszakTipus AktualisKorszak { get; set; } = KorszakTipus.Okor;
    public int? AktualisKutatasId { get; set; }
    public int HatralevoKorok { get; set; }

    /// <summary>Kompozíció (1 : 1..*): a fához tartozó technológiák listája.</summary>
    public List<Technologia> Technologiak { get; set; } = new();

    public List<Technologia> KutathatoTechnologiak()
    {
        throw new NotImplementedException();
    }

    public bool KutatasInditasa(int techId, NyersanyagKeszlet keszlet)
    {
        throw new NotImplementedException();
    }

    public void KorVegiKutatasHaladas()
    {
        throw new NotImplementedException();
    }

    public void KorszakEllenorzes()
    {
        throw new NotImplementedException();
    }
}
