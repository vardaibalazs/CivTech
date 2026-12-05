using Foundation.Api.Dtos;
using Foundation.Logic.Szolgaltatasok;
using Microsoft.AspNetCore.Mvc;

namespace Foundation.Api.Controllers;

/// <summary>
/// REST API végpontok a játékmenethez, pályageneráláshoz, mentéshez, gazdasághoz,
/// </summary>

[ApiController]
[Route("api/[controller]")]
public class GameController : ControllerBase
{
    private readonly JatekSzolgaltatas _jatekSzolgaltatas;
    private readonly HitelesitoSzolgaltatas _hitelesitoSzolgaltatas;

    public GameController(
        JatekSzolgaltatas jatekSzolgaltatas,
        HitelesitoSzolgaltatas hitelesitoSzolgaltatas)
    {
        _jatekSzolgaltatas = jatekSzolgaltatas;
        _hitelesitoSzolgaltatas = hitelesitoSzolgaltatas;
    }

    [HttpPost("uj-jatek")]
    public IActionResult UjJatekInditasa(
        [FromHeader(Name = "X-Session-Token")] string token,
        [FromBody] UjJatekKeresDto keres)
    {
        throw new NotImplementedException();
    }

    [HttpPost("mentes")]
    public IActionResult JatekMentese(
        [FromHeader(Name = "X-Session-Token")] string token,
        [FromBody] MentesKeresDto keres)
    {
        throw new NotImplementedException();
    }

    [HttpGet("betoltes/{mentesId:int}")]
    public IActionResult JatekBetoltese(
        [FromHeader(Name = "X-Session-Token")] string token,
        int mentesId)
    {
        throw new NotImplementedException();
    }

    [HttpPost("epulet/epites")]
    public IActionResult EpuletFelhuzasa(
        [FromHeader(Name = "X-Session-Token")] string token,
        [FromBody] EpuletEpitesKeresDto keres)
    {
        throw new NotImplementedException();
    }

    [HttpPut("epulet/fejlesztes")]
    public IActionResult EpuletFejlesztese(
        [FromHeader(Name = "X-Session-Token")] string token,
        [FromBody] EpuletFejlesztesKeresDto keres)
    {
        throw new NotImplementedException();
    }

    [HttpPost("egyseg/toborzas")]
    public IActionResult EgysegToborzasa(
        [FromHeader(Name = "X-Session-Token")] string token,
        [FromBody] ToborzasKeresDto keres)
    {
        throw new NotImplementedException();
    }

    [HttpPost("egyseg/mozgas-tamadas")]
    public IActionResult EgysegMozgasVagyTamadas(
        [FromHeader(Name = "X-Session-Token")] string token,
        [FromBody] MozgasTamadasKeresDto keres)
    {
        throw new NotImplementedException();
    }

    [HttpPost("technologia/kutatas")]
    public IActionResult TechnologiaKutatasa(
        [FromHeader(Name = "X-Session-Token")] string token,
        [FromBody] KutatasKeresDto keres)
    {
        throw new NotImplementedException();
    }

    [HttpPost("kereskedelem/ajanlat")]
    public IActionResult KereskedelmiAjanlatKuldese(
        [FromHeader(Name = "X-Session-Token")] string token,
        [FromBody] KereskedelemKeresDto keres)
    {
        throw new NotImplementedException();
    }

    [HttpPost("kor-vege")]
    public IActionResult KorBefejezese(
        [FromHeader(Name = "X-Session-Token")] string token,
        [FromBody] KorVegeKeresDto keres)
    {
        throw new NotImplementedException();
    }
}
