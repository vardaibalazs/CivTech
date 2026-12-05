namespace Foundation.Models.Gazdasag;

/// <summary>
/// Katonai toborzó épület (Laktanya) (H4 5.6.6).
/// </summary>
public class KatonaiEpulet : Epulet
{
    public int ToborzasiIdoCsokkentes { get; set; }

    public List<string> ElerhetoEgysegekLekerese()
    {
        throw new NotImplementedException();
    }
}
