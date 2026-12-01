using ApiLivros.Models;
using ApiLivros.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ApiLivros.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoginController : ControllerBase
{
    private readonly UsuarioRepository _repository;

    public LoginController(UsuarioRepository repository)
    {
        _repository = repository;
    }

    [HttpPost]
    public IActionResult Login(Usuario dadosLogin)
    {
        try
        {
            Usuario? usuarioBuscado = _repository.Login(dadosLogin.Email, dadosLogin.Senha);

            if (usuarioBuscado == null)
            {
                return Unauthorized(new { mensagem = "E-mail ou senha inválidos." });
            }

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Email, usuarioBuscado.Email),
                new Claim(JwtRegisteredClaimNames.Jti, usuarioBuscado.Id.ToString())
            };

            var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("chapter-chave-autenticacao-segura-2026"));
            var credenciais = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "ApiLivros",
                audience: "ApiLivros",
                claims: claims,
                expires: DateTime.Now.AddMinutes(60),
                signingCredentials: credenciais
            );

            return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token) });
        }
        catch (Exception)
        {
            return StatusCode(500, "Erro interno ao realizar login.");
        }
    }
}