using Foundation.Models.Enums;
using Foundation.Models.TerkepEsMunkamenet;

namespace Foundation.Logic.Vezerlok;

/// <summary>
/// Vezérlő osztály a 2D földgömb-jellegű pálya generálásához (H3 3.3.3, H4 4.3. ábra).
/// Betartja a százalékos eloszlási és szomszédsági szabályokat.
/// </summary>
public class TerkepGenerator
{
    public Terkep General(JatekBeallitasok beallitas)
    {
        throw new NotImplementedException();
    }

    public void TereptipusokElosztasa(Terkep terkep, int seed)
    {
        throw new NotImplementedException();
    }

    public void NyersanyagokEsSpecialisElemekElhelyezese(Terkep terkep, int seed)
    {
        throw new NotImplementedException();
    }

    public bool SzomszedsagiSzabalyEllenorzes(Terkep terkep, int x, int y, Tereptipus tipus)
    {
        throw new NotImplementedException();
    }
}
