namespace Foundation.Models.Gazdasag;

/// <summary>
/// Településközponti és diplomáciai/kereskedelmi épületek (Városháza, Piac) (H4 5.6.5).
/// </summary>
public class KozpontiEpulet : Epulet
{
    public string Szerep { get; set; } = string.Empty;

    public int BefolyasiOvezetNoveles()
    {
        throw new NotImplementedException();
    }
}
