using Foundation.Models.Felhasznalok;

namespace Foundation.Logic.Interfaces;

/// <summary>
/// Adatbázis-hozzáférési interfész az adminisztrátori és hibanaplóhoz.
/// </summary>
public interface INaploRepository
{
    void Rogzit(NaploBejegyzes bejegyzes);
    List<NaploBejegyzes> LegutobbiBejegyzesek(int darab);
}
