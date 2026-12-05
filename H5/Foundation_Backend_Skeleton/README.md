# Foundation – C# Backend Skeleton (H5)

**Csoport:** CivTech  
**Felelős (Backend & Játéklogika):** Kálmán Gábor József  
**Célplatform:** .NET 8 (ASP.NET Core Web API + Class Libraries)

## Modulok és OMT tervezési felépítés

A megoldás a H4-es Analízis modell osztályaira, kapcsolataira és operációira épül, három különálló C# modulba (projektbe) szervezve:

1. **`Foundation.Models`** (Passzív adatobjektumok és tartományi entitások)
   - `Enums/`: `JatekEnumok.cs` (állapotok, tereptípusok, frakciók, nyersanyagok, korszakok, győzelmi típusok)
   - `Felhasznalok/`: `Felhasznalo`, `Jatekos`, `Admin`, `MunkamenetToken`, `JelszoVisszaallitoKerelem`, `NaploBejegyzes`, `BalanceKonfiguracio`
   - `TerkepEsMunkamenet/`: `JatekMunkamenet`, `JatekBeallitasok`, `Mentes`, `Terkep`, `Cella`, `Palyatartalom`, `NyersanyagLelohely`, `SpecialisElem`
   - `Gazdasag/`: `Frakcio`, `NyersanyagKeszlet`, `Varos`, `Epulet`, `KozpontiEpulet`, `TermeloEpulet`, `KatonaiEpulet`, `FrakcioEpulet`, `KereskedelmiAjanlat`
   - `KatonasagEsTechnologia/`: `Egyseg`, `KozelharciEgyseg`, `TavolsagiEgyseg`, `Telepes`, `ElitEgyseg`, `TechnologiaiFa`, `Technologia`

2. **`Foundation.Logic`** (Aktív / vezérlő objektumok, üzleti logika és adatréteg-interfészek)
   - `Interfaces/`: `IFelhasznaloRepository`, `IMentesRepository`, `IBalanceRepository`, `INaploRepository`, `IJelszoKezelo` *(ezeket valósítja meg Braun Milán a `Foundation.Data` MySQL rétegben)*
   - `Vezerlok/`: `TerkepGenerator`, `HarcKezelo`, `Korkezelo`, `AIVezerlo`, `GyozelemEllenorzo`
   - `Szolgaltatasok/`: `HitelesitoSzolgaltatas`, `JatekSzolgaltatas`, `AdminSzolgaltatas`

3. **`Foundation.Api`** (Implementációs REST API réteg és DTO-k)
   - `Controllers/`: `AuthController`, `GameController`, `AdminController`
   - `Dtos/`: `AuthDtos`, `GameDtos`, `AdminDtos`
   - `Program.cs`: DI (Dependency Injection) regisztráció és CORS konfiguráció

## Fordítás

```bash
dotnet build Foundation.sln
```
