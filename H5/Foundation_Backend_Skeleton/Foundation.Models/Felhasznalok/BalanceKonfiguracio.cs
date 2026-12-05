namespace Foundation.Models.Felhasznalok;

/// <summary>
/// Globális játékegyensúlyi (balance) paraméter (H4 3.6.7).
/// </summary>
public class BalanceKonfiguracio
{
    public string ParameterKulcs { get; set; } = string.Empty;
    public string Kategoria { get; set; } = string.Empty;
    public float Ertek { get; set; }
    public float MinErtek { get; set; }
    public float MaxErtek { get; set; }
    public DateTime Modositva { get; set; } = DateTime.UtcNow;

    public bool ErtekValidalasa(float ujErtek)
    {
        throw new NotImplementedException();
    }

    public void ErtekFrissitese(float ujErtek)
    {
        throw new NotImplementedException();
    }
}
