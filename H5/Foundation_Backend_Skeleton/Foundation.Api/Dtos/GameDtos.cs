using Foundation.Models.Enums;

namespace Foundation.Api.Dtos;

public record UjJatekKeresDto(
    FrakcioTipus FrakcioTipus,
    TerkepMeret TerkepMeret,
    int AiEllenfelekSzama,
    NehezsegiSzint NehezsegiSzint,
    float NyersanyagSebessegSzorzo);

public record MentesKeresDto(int MunkamenetId, string MentesNev);
public record EpuletEpitesKeresDto(int MunkamenetId, int VarosId, string EpuletTipus, int X, int Y);
public record EpuletFejlesztesKeresDto(int MunkamenetId, int VarosId, int EpuletId);
public record ToborzasKeresDto(int MunkamenetId, int VarosId, string EgysegTipus);
public record MozgasTamadasKeresDto(int MunkamenetId, int EgysegId, int CelX, int CelY);
public record KutatasKeresDto(int MunkamenetId, int TechId);
public record KorVegeKeresDto(int MunkamenetId, bool Megerositve);

public record KereskedelemKeresDto(
    int MunkamenetId,
    int KuldoFrakcioId,
    int FogadoFrakcioId,
    Dictionary<NyersanyagTipus, int> Felajanlott,
    Dictionary<NyersanyagTipus, int> Kert);
