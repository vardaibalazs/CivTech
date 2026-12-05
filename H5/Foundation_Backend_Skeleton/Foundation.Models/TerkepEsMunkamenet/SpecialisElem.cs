using Foundation.Models.Enums;

namespace Foundation.Models.TerkepEsMunkamenet;

/// <summary>
/// Ritka speciális pálya-elem (Oázis, Obeliszk, Vízesés, Édenkert) (H4 4.6.7).
/// </summary>
public class SpecialisElem : Palyatartalom
{
    public SpecialisElemTipus ElemTipus { get; set; }
    public string PasszivBonusz { get; set; } = string.Empty;
    public string EgyszeriJutalom { get; set; } = string.Empty;

    public string PasszivHatasAlkalmazasa()
    {
        throw new NotImplementedException();
    }

    public string EgyszeriKitermeles()
    {
        throw new NotImplementedException();
    }

    public override string BonuszLekerese()
    {
        throw new NotImplementedException();
    }
}
