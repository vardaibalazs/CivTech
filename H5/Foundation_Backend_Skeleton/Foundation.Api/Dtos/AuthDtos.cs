namespace Foundation.Api.Dtos;

public record RegisztracioKeresDto(string Felhasznalonev, string Email, string Jelszo);
public record BejelentkezesKeresDto(string Email, string Jelszo);
public record JelszoResetKeresDto(string Email);
public record JelszoModositasDto(string ResetToken, string UjJelszo, string UjJelszoMegerosites);
public record BejelentkezesValaszDto(string SessionToken, int FelhasznaloId, string Felhasznalonev, bool AdminE);
