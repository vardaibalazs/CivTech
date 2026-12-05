using Foundation.Models.Enums;
using Foundation.Models.Gazdasag;
using Foundation.Models.TerkepEsMunkamenet;

namespace Foundation.Logic.Vezerlok;

/// <summary>
/// Vezérlő osztály a győzelmi feltételek prioritásos kiértékeléséhez (H4 6.6.10).
/// Sorrend: 1. Katonai -> 2. Gazdasági -> 3. Technológiai.
/// </summary>
public class GyozelemEllenorzo
{
    public int NemesfemCelertek { get; set; } = 10000;

    public (int? GyoztesFrakcioId, GyozelemTipus? Tipus) GyozelmiFeltetelekEllenorzese(JatekMunkamenet munkamenet)
    {
        throw new NotImplementedException();
    }

    public int? KatonaiGyozelemErtekelese(List<Frakcio> frakciok)
    {
        throw new NotImplementedException();
    }

    public int? GazdasagiGyozelemErtekelese(List<Frakcio> frakciok)
    {
        throw new NotImplementedException();
    }

    public int? TechnologiaiGyozelemErtekelese(List<Frakcio> frakciok)
    {
        throw new NotImplementedException();
    }
}
