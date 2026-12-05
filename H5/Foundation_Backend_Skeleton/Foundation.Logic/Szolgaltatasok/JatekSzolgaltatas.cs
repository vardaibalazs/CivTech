using Foundation.Logic.Interfaces;
using Foundation.Logic.Vezerlok;
using Foundation.Models.Gazdasag;
using Foundation.Models.TerkepEsMunkamenet;

namespace Foundation.Logic.Szolgaltatasok;

/// <summary>
/// Központi játékmenet-koordináló szolgáltatás az aktív munkamenetek, mentések,
/// gazdasági, katonai és technológiai műveletek kiszolgálására.
/// </summary>
public class JatekSzolgaltatas
{
    private readonly TerkepGenerator _terkepGenerator;
    private readonly HarcKezelo _harcKezelo;
    private readonly Korkezelo _korkezelo;
    private readonly AIVezerlo _aiVezerlo;
    private readonly IMentesRepository? _mentesRepository;

    public JatekSzolgaltatas(
        TerkepGenerator terkepGenerator,
        HarcKezelo harcKezelo,
        Korkezelo korkezelo,
        AIVezerlo aiVezerlo,
        IMentesRepository? mentesRepository = null)
    {
        _terkepGenerator = terkepGenerator;
        _harcKezelo = harcKezelo;
        _korkezelo = korkezelo;
        _aiVezerlo = aiVezerlo;
        _mentesRepository = mentesRepository;
    }

    public JatekMunkamenet UjJatekInditasa(int jatekosId, JatekBeallitasok beallitasok)
    {
        throw new NotImplementedException();
    }

    public int JatekAllapotMentese(int munkamenetId, int jatekosId, string mentesNev)
    {
        throw new NotImplementedException();
    }

    public JatekMunkamenet JatekAllapotBetoltese(int mentesId, int jatekosId)
    {
        throw new NotImplementedException();
    }

    public bool EpuletFelhuzasa(int munkamenetId, int varosId, string epuletTipus, int x, int y)
    {
        throw new NotImplementedException();
    }

    public bool EpuletFejlesztese(int munkamenetId, int varosId, int epuletId)
    {
        throw new NotImplementedException();
    }

    public bool EgysegToborzasa(int munkamenetId, int varosId, string egysegTipus)
    {
        throw new NotImplementedException();
    }

    public string EgysegMozgatasaVagyTamadas(int munkamenetId, int egysegId, int celX, int celY)
    {
        throw new NotImplementedException();
    }

    public bool TechnologiaKutatasa(int munkamenetId, int techId)
    {
        throw new NotImplementedException();
    }

    public KereskedelmiAjanlat KereskedelmiAjanlatKuldese(int munkamenetId, KereskedelmiAjanlat ajanlat)
    {
        throw new NotImplementedException();
    }

    public bool KorBefejezese(int munkamenetId, bool megerositve)
    {
        throw new NotImplementedException();
    }
}
