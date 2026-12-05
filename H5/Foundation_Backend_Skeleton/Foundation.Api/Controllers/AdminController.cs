using Foundation.Api.Dtos;
using Foundation.Logic.Szolgaltatasok;
using Microsoft.AspNetCore.Mvc;

namespace Foundation.Api.Controllers;

/// <summary>
/// REST API végpontok az adminisztrátori funkciókhoz (H3 3.3.8).
/// Minden művelet admin jogosultság-ellenőrzéshez és naplózáshoz kötött.
/// </summary>

[ApiController]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    private readonly AdminSzolgaltatas _adminSzolgaltatas;
    private readonly HitelesitoSzolgaltatas _hitelesitoSzolgaltatas;

    public AdminController(
        AdminSzolgaltatas adminSzolgaltatas,
        HitelesitoSzolgaltatas hitelesitoSzolgaltatas)
    {
        _adminSzolgaltatas = adminSzolgaltatas;
        _hitelesitoSzolgaltatas = hitelesitoSzolgaltatas;
    }

    [HttpGet("balance")]
    public IActionResult BalanceListazas([FromHeader(Name = "X-Session-Token")] string token)
    {
        throw new NotImplementedException();
    }

    [HttpPut("balance")]
    public IActionResult BalanceModositas(
        [FromHeader(Name = "X-Session-Token")] string token,
        [FromBody] BalanceModositasKeresDto keres)
    {
        throw new NotImplementedException();
    }

    [HttpGet("mentesek")]
    public IActionResult MentesekListazasa(
        [FromHeader(Name = "X-Session-Token")] string token,
        [FromQuery] string? felhasznalonev = null)
    {
        throw new NotImplementedException();
    }

    [HttpDelete("mentesek/{mentesId:int}")]
    public IActionResult MentesTorlese(
        [FromHeader(Name = "X-Session-Token")] string token,
        int mentesId)
    {
        throw new NotImplementedException();
    }

    [HttpPost("fiokok/inaktivalas")]
    public IActionResult FiokInaktivalasa(
        [FromHeader(Name = "X-Session-Token")] string token,
        [FromBody] FiokInaktivalasKeresDto keres)
    {
        throw new NotImplementedException();
    }

    [HttpPost("fiokok/{felhasznaloId:int}/ujraaktivalas")]
    public IActionResult FiokUjraaktivalasa(
        [FromHeader(Name = "X-Session-Token")] string token,
        int felhasznaloId)
    {
        throw new NotImplementedException();
    }

    [HttpDelete("fiokok/{felhasznaloId:int}")]
    public IActionResult FiokTorlese(
        [FromHeader(Name = "X-Session-Token")] string token,
        int felhasznaloId)
    {
        throw new NotImplementedException();
    }

    [HttpPost("fiokok/{felhasznaloId:int}/jelszo-reset")]
    public IActionResult JelszoResetKuldese(
        [FromHeader(Name = "X-Session-Token")] string token,
        int felhasznaloId)
    {
        throw new NotImplementedException();
    }
}
