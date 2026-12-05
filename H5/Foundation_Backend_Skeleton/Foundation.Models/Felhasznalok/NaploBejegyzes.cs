namespace Foundation.Models.Felhasznalok;

/// <summary>
/// Adminisztrátori műveletek és rendszerhibák audit-naplója (H4 3.6.6).
/// </summary>
public class NaploBejegyzes
{
    public int BejegyzesId { get; set; }
    public int AdminId { get; set; }
    public DateTime Idopont { get; set; } = DateTime.UtcNow;
    public string MuveletTipus { get; set; } = string.Empty;
    public string Reszletek { get; set; } = string.Empty;

    public void Rogzit()
    {
        throw new NotImplementedException();
    }
}
