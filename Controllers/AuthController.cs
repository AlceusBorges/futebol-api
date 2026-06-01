using FootballApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FootballApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    [HttpPost("login")]
    public IActionResult Login([FromBody] Login login)
    {
        if (login.Usuario != "admin" || login.Senha != "123")
            return Unauthorized(new { mensagem = "Usuário ou senha inválidos." });

        var token = GerarToken(login.Usuario);

        return Ok(new { token });
    }

    [Authorize]
    [HttpGet("verificar")]
    public IActionResult Verificar()
    {
        return Ok(new { mensagem = "Token válido! Acesso autorizado." });
    }
    private string GerarToken(string usuario)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("futebol-api-chave-super-secreta-com-mais-de-32-caracteres"));

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, usuario)
        };

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.Now.AddHours(1),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}