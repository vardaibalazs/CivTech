using MySqlConnector;

namespace Foundation.Data;

/// <summary>
/// MySQL adatbázis-kapcsolat és tranzakciókezelő implementációs osztály (MySqlConnector).
/// </summary>
public class MySqlDbContext
{
    private readonly string _connectionString;

    public MySqlDbContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    /// <summary>Új MySQL kapcsolat példányosítása.</summary>
    public MySqlConnection KapcsolatLetrehozasa()
    {
        return new MySqlConnection(_connectionString);
    }

    /// <summary>Tranzakció indítása atomikus műveletekhez (pl. körváltás, fióktörlés).</summary>
    public MySqlTransaction TranzakcioInditasa(MySqlConnection kapcsolat)
    {
        throw new NotImplementedException();
    }
}