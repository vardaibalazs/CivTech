using Foundation.Models.Enums;

namespace Foundation.Models.TerkepEsMunkamenet;

/// <summary>
/// Új mérkőzés indításához megadott beállítások (H4 4.6.2).
/// </summary>
public class JatekBeallitasok
{
    public FrakcioTipus JatekosFrakcioTipus { get; set; } = FrakcioTipus.Szarazfoldi;
    public TerkepMeret TerkepMeret { get; set; } = TerkepMeret.Kozepes;
    public int AiEllenfelekSzama { get; set; } = 2;
    public NehezsegiSzint NehezsegiSzint { get; set; } = NehezsegiSzint.Kozepes;
    public float NyersanyagSebessegSzorzo { get; set; } = 1.0f;
    public int GeneralasiSeed { get; set; }

    public bool Validal()
    {
        throw new NotImplementedException();
    }

    public string JsonbeAlakit()
    {
        throw new NotImplementedException();
    }
}
