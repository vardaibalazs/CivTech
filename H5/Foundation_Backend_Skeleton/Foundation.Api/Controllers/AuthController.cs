using Foundation.Api.Dtos;
using Foundation.Logic.Szolgaltatasok;
using Microsoft.AspNetCore.Mvc;

namespace Foundation.Api.Controllers;

/// <summary>
/// REST API végpontok a felhasználókezeléshez és hitelesítéshez (H3 3.3.1).
/// </summary>

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly HitelesitoSzolgaltatas _hitelesitoSzolgaltatas;

    public AuthController(HitelesitoSzolgaltatas hitelesitoSzolgaltatas)
    {
        _hitelesitoSzolgaltatas = hitelesitoSzolgaltatas;
    }

    [HttpPost("regisztracio")]
    public IActionResult Regisztracio([FromBody] RegisztracioKeresDto keres)
    {
        throw new NotImplementedException();
    }

    [HttpPost("bejelentkezes")]
    public ActionResult<BejelentkezesValaszDto> Bejelentkezes([FromBody] BejelentkezesKeresDto keres)
    {
        throw new NotImplementedException();
    }

    [HttpPost("kijelentkezes")]
    public IActionResult Kijelentkezes([FromHeader(Name = "X-Session-Token")] string token)
    {
        throw new NotImplementedException();
    }

    [HttpPost("jelszo-visszaallitas")]
    public IActionResult JelszoVisszaallitas([FromBody] JelszoResetKeresDto keres)
    {
        throw new NotImplementedException();
    }

    [HttpPut("jelszo-modositas")]
    public IActionResult JelszoModositas([FromBody] JelszoModositasDto keres)
    {
        throw new NotImplementedException();
    }
}
