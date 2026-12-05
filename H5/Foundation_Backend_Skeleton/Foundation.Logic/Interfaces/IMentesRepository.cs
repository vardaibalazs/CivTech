using Foundation.Models.TerkepEsMunkamenet;

namespace Foundation.Logic.Interfaces;

/// <summary>
/// Adatbázis-hozzáférési interfész a szerveroldali mentésekhez (MySQL).
/// </summary>
public interface IMentesRepository
{
    Mentes? KeresIdAlapjan(int mentesId);
    List<Mentes> ListazasJatekosAlapjan(int jatekosId);
    List<Mentes> OsszesMentesListazasa(string? felhasznalonevSzuro = null);
    int Ment(Mentes mentes);
    bool Torol(int mentesId);
}
