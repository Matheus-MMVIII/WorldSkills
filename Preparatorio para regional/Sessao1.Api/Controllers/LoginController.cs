using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Mvc;

namespace Sessao1.Api.Controllers;

[ApiController]
[Route("api/login")]
public class LoginController : ControllerBase
{
    [HttpPost]
    public ActionResult Post([FromBody] string newUser)
    {
        if (string.IsNullOrWhiteSpace(newUser))
        {
            return BadRequest("User is invalid. ");
        }

        string[] payload = newUser.Split(",");

        if (payload[0].Equals("admin") && payload[1].Equals("1234"))
        {
            return Ok("Ok");
        }

        return NotFound("User not found. ");
    }
}