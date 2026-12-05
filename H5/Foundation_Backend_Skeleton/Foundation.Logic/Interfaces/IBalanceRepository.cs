using Foundation.Models.Felhasznalok;

namespace Foundation.Logic.Interfaces;

/// <summary>
/// Adatbázis-hozzáférési interfész a globális balance paraméterekhez.
/// </summary>
public interface IBalanceRepository
{
    BalanceKonfiguracio? KeresKulcsAlapjan(string parameterKulcs);
    List<BalanceKonfiguracio> OsszesLekerese();
    void Frissit(BalanceKonfiguracio konfiguracio);
}
