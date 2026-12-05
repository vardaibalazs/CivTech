namespace Foundation.Models.KatonasagEsTechnologia;

/// <summary>
/// Közelharci alapegységek (Barbár, Felderítő, Zsoldos) (H4 6.6.2).
/// </summary>
public class KozelharciEgyseg : Egyseg
{
    public string Kategoria { get; set; } = string.Empty;

    public int KozelharciTamadas(Egyseg celpont)
    {
        throw new NotImplementedException();
    }
}
