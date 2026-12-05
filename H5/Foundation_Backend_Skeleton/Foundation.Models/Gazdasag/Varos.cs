using Foundation.Models.TerkepEsMunkamenet;

namespace Foundation.Models.Gazdasag;

/// <summary>
/// Egy frakció térképen lévő városa és annak épületei (H4 5.6.3).
/// </summary>
public class Varos
{
    public int VarosId { get; set; }
    public string Nev { get; set; } = string.Empty;
    public int KozpontX { get; set; }
    public int KozpontY { get; set; }
    public bool Fovaros { get; set; }
    public int VedelmiEro { get; set; }
    public int BefolyasiOvezetSugar { get; set; } = 2;

    /// <summary>Kompozíció (1 : 1..*): a városban felépített épületek.</summary>
    public List<Epulet> Epuletek { get; set; } = new();

    public bool EpuletFelhuzasa(Epulet epulet, Cella cella)
    {
        throw new NotImplementedException();
    }

    public bool EpuletFejlesztese(int epuletId)
    {
        throw new NotImplementedException();
    }

    public bool KereskedelemEngedelyezettE()
    {
        throw new NotImplementedException();
    }

    public void Elfoglalas(int ujFrakcioId)
    {
        throw new NotImplementedException();
    }
}
