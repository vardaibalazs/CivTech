namespace Foundation.Models.Felhasznalok;

/// <summary>
/// Időkorlátos, egyszer használatos jelszó-visszaállítási kérelem (H4 3.6.5).
/// </summary>
public class JelszoVisszaallitoKerelem
{
    public string ResetToken { get; set; } = string.Empty;
    public int FelhasznaloId { get; set; }
    public DateTime LejaratIdeje { get; set; }
    public bool Felhasznalt { get; set; }

    public bool TokenEllenorzes()
    {
        throw new NotImplementedException();
    }

    public void FelhasznaltnakJelol()
    {
        throw new NotImplementedException();
    }
}
