using Foundation.Models.Enums;
using Foundation.Models.Gazdasag;

namespace Foundation.Models.TerkepEsMunkamenet;

/// <summary>
/// Egy aktív vagy befejezett mérkőzés központi fogalmi egysége (H4 4.6.1).
/// </summary>
public class JatekMunkamenet
{
    public int MunkamenetId { get; set; }
    public int JatekosId { get; set; }
    public int AktualisKor { get; set; } = 1;
    public MunkamenetAllapot Allapot { get; set; } = MunkamenetAllapot.Beallitas;
    public bool HarcFolyamatban { get; set; }
    public GyozelemTipus? GyoztesTipus { get; set; }
    public int? GyoztesFrakcioId { get; set; }

    /// <summary>Kompozíció (1 : 1): a mérkőzés konfigurációs paraméterei.</summary>
    public JatekBeallitasok Beallitasok { get; set; } = new();

    /// <summary>Kompozíció (1 : 1): a generált 2D játéktér.</summary>
    public Terkep Terkep { get; set; } = new();

    /// <summary>Asszociáció (1 : 2..6): a mérkőzésben részt vevő játékos- és AI-frakciók.</summary>
    public List<Frakcio> Frakciok { get; set; } = new();

    /// <summary>Irányított asszociáció (1 : 0..*): a munkamenetről készült mentések.</summary>
    public List<Mentes> Mentesek { get; set; } = new();

    public void UjJatekInditasa(JatekBeallitasok beallitas)
    {
        throw new NotImplementedException();
    }

    public string AllapotExportJson()
    {
        throw new NotImplementedException();
    }

    public void AllapotBetoltesJson(string json)
    {
        throw new NotImplementedException();
    }

    public bool MenthetoE()
    {
        throw new NotImplementedException();
    }

    public void MunkamenetLezarasa(int gyoztesFrakcioId, GyozelemTipus tipus)
    {
        throw new NotImplementedException();
    }
}
