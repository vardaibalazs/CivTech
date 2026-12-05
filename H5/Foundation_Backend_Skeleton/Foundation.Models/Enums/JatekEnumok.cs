namespace Foundation.Models.Enums;

/// <summary>A felhasználói fiók lehetséges állapotai (H4 3.3. ábra).</summary>
public enum FiokAllapot
{
    Aktiv,
    IdeiglenesenZarolt,
    Inaktiv,
    Torolt
}

/// <summary>A játék munkamenet életciklus-állapotai (H4 4.2. ábra).</summary>
public enum MunkamenetAllapot
{
    Beallitas,
    Generalas,
    Betoltes,
    JatekosKore,
    KorvaltasEsAI,
    Befejezett,
    Megszakitva
}

/// <summary>A választható pályaméretek (H3 3.3.3).</summary>
public enum TerkepMeret
{
    /// <summary>10 x 30 cella (300 cella), 2-3 játékos.</summary>
    Kicsi,
    /// <summary>15 x 50 cella (750 cella), 3-4 játékos.</summary>
    Kozepes,
    /// <summary>20 x 80 cella (1600 cella), 4-6 játékos.</summary>
    Nagy
}

/// <summary>AI nehézségi szintek.</summary>
public enum NehezsegiSzint
{
    Konnyu,
    Kozepes,
    Nehez
}

/// <summary>A térképet alkotó 8 tereptípus (H3 3.3.3).</summary>
public enum Tereptipus
{
    Erdo,
    Mezo,
    Sivatag,
    Viz,
    Dzsungel,
    Jeg,
    Tundra,
    Hegy
}

/// <summary>A játékban szereplő erőforrás-típusok.</summary>
public enum NyersanyagTipus
{
    Fa,
    Ko,
    Vas,
    Nemesfem,
    Elelem,
    Allatok,
    TudomanyosPont
}

/// <summary>A 4 ritka speciális pálya-elem (H3 3.3.3).</summary>
public enum SpecialisElemTipus
{
    Oazis,
    Obeliszk,
    Vizeses,
    Edenkert
}

/// <summary>A három játszható frakciótípus (H3 3.3.2 és 3.3.4).</summary>
public enum FrakcioTipus
{
    Szarazfoldi,
    Sivatagi,
    Dzsungel
}

/// <summary>Kereskedelmi ajánlat állapotai (H4 5.2. ábra).</summary>
public enum AjanlatAllapot
{
    Letrehozva,
    ErtekelesAlatt,
    Ellenajanlat,
    Elfogadva,
    Elutasitva,
    Teljesitve
}

/// <summary>A technológiai fa 5 korszaka (H3 3.3.6).</summary>
public enum KorszakTipus
{
    Okor,
    Kozepkor,
    Reneszansz,
    IpariForradalom,
    TechnologiaiKor
}

/// <summary>Egy technológia kutatási állapota (H4 6.3. ábra).</summary>
public enum TechnologiaAllapot
{
    Zarolt,
    Kutathato,
    KutatasAlatt,
    Kifejlesztve
}

/// <summary>A győzelmi feltételek típusai prioritási sorrendben (H3 3.3.7).</summary>
public enum GyozelemTipus
{
    Katonai,
    Gazdasagi,
    Technologiai
}
