using Foundation.Models.TerkepEsMunkamenet;

namespace Foundation.Models.KatonasagEsTechnologia;

/// <summary>
/// A térképen mozgó, harcoló vagy várost alapító egységek absztrakt bázisosztálya (H4 6.6.1).
/// </summary>
public abstract class Egyseg
{
    protected int egysegId;
    protected int frakcioId;
    protected string nev = string.Empty;
    protected int eletero;
    protected int maxEletero;
    protected int minSebzes;
    protected int maxSebzes;
    protected int vedelmiEro;
    protected int mozgasiPont;
    protected int aktualisMozgasiPont;
    protected int pozicioX;
    protected int pozicioY;

    public int EgysegId
    {
        get => egysegId;
        set => egysegId = value;
    }

    public int FrakcioId
    {
        get => frakcioId;
        set => frakcioId = value;
    }

    public string Nev
    {
        get => nev;
        set => nev = value;
    }

    public int Eletero
    {
        get => eletero;
        set => eletero = value;
    }

    public int MaxEletero
    {
        get => maxEletero;
        set => maxEletero = value;
    }

    public int MinSebzes
    {
        get => minSebzes;
        set => minSebzes = value;
    }

    public int MaxSebzes
    {
        get => maxSebzes;
        set => maxSebzes = value;
    }

    public int VedelmiEro
    {
        get => vedelmiEro;
        set => vedelmiEro = value;
    }

    public int MozgasiPont
    {
        get => mozgasiPont;
        set => mozgasiPont = value;
    }

    public int AktualisMozgasiPont
    {
        get => aktualisMozgasiPont;
        set => aktualisMozgasiPont = value;
    }

    public int PozicioX
    {
        get => pozicioX;
        set => pozicioX = value;
    }

    public int PozicioY
    {
        get => pozicioY;
        set => pozicioY = value;
    }

    public virtual bool Mozgat(int celX, int celY, Terkep terkep)
    {
        throw new NotImplementedException();
    }

    public virtual void SebzesElszenvedese(int sebz)
    {
        throw new NotImplementedException();
    }

    public virtual void MozgaspontVisszaallitas()
    {
        throw new NotImplementedException();
    }

    public virtual bool ElE()
    {
        throw new NotImplementedException();
    }
}
