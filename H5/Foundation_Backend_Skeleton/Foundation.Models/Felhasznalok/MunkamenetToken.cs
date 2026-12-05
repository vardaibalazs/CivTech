namespace Foundation.Models.Felhasznalok;

/// <summary>
/// Hitelesített munkamenet (session) azonosító token (H4 3.6.4).
/// </summary>
public class MunkamenetToken
{
    public string TokenErtek { get; set; } = string.Empty;
    public int FelhasznaloId { get; set; }
    public DateTime KiadasIdeje { get; set; } = DateTime.UtcNow;
    public DateTime LejaratIdeje { get; set; }
    public bool Ervenyes { get; set; } = true;

    public bool ErvenyesE()
    {
        throw new NotImplementedException();
    }

    public void Ervenytelenit()
    {
        throw new NotImplementedException();
    }
}
