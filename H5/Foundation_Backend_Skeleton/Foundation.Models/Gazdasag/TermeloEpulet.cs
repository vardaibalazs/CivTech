using Foundation.Models.Enums;

namespace Foundation.Models.Gazdasag;

/// <summary>
/// Nyersanyagtermelő épületek (Farm, Kőbánya, Fafeldolgozó) (H4 5.6.5).
/// </summary>
public class TermeloEpulet : Epulet
{
    public NyersanyagTipus TermeltNyersanyag { get; set; }
    public int AlapTermelesKoronkent { get; set; }

    public int KoronkentiHozamSzamitasa(float biomBonusz)
    {
        throw new NotImplementedException();
    }
}
