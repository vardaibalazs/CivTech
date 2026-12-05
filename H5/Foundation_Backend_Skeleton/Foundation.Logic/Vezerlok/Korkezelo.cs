using Foundation.Models.TerkepEsMunkamenet;

namespace Foundation.Logic.Vezerlok;

/// <summary>
/// Központi vezérlő osztály a körökre osztott ciklus tranzakcionális lebonyolításához (H4 6.6.8).
/// Összehangolja a nyersanyag-begyűjtést, az AIVezerlo lépéseit és a GyozelemEllenorzo futtatását.
/// </summary>
public class Korkezelo
{
    private readonly AIVezerlo _aiVezerlo;
    private readonly GyozelemEllenorzo _gyozelemEllenorzo;

    public int AktualisKor { get; private set; } = 1;

    public Korkezelo(AIVezerlo aiVezerlo, GyozelemEllenorzo gyozelemEllenorzo)
    {
        _aiVezerlo = aiVezerlo;
        _gyozelemEllenorzo = gyozelemEllenorzo;
    }

    public bool KorBefejezese(JatekMunkamenet munkamenet)
    {
        throw new NotImplementedException();
    }

    public bool NemLepettEgysegekEllenorzese(JatekMunkamenet munkamenet, int frakcioId)
    {
        throw new NotImplementedException();
    }

    public void UjKorElokeszitese(JatekMunkamenet munkamenet)
    {
        throw new NotImplementedException();
    }
}
