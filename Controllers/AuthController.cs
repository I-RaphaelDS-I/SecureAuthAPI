using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureAuthAPI.Data;
using SecureAuthAPI.Models;
using SecureAuthAPI.DTOs;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization; // <-- Linha obrigatória para o [Authorize] funcionar!

namespace SecureAuthAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto request)
    {
        if (await _context.Users.AnyAsync(u => u.Email == request.Email))
            return BadRequest("User already exists.");

        string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        var user = new User
        {
            Name = request.Name,
            Email = request.Email,
            PasswordHash = passwordHash
        };

        var userRole = await _context.Roles.FindAsync(2);
        if (userRole != null) user.Roles.Add(userRole);

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return Ok("User successfully registered!");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto request)
    {
        // 1. Busca o usuário
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
        if (user == null)
            return BadRequest("User not found.");

        // 2. Verifica a senha
        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return BadRequest("Wrong password.");

        // 3. Gera o Token
        string token = CreateToken(user);

        return Ok(token);
    }

    // --- NOSSA ROTA PROTEGIDA (O COFRE) ---
    [HttpGet("me")]
    [Authorize] // O Cadeado de Segurança!
    public IActionResult GetMe()
    {
        // Como o token é válido, podemos ler os dados de dentro dele
        var userEmail = User.FindFirstValue(ClaimTypes.Email);
        var userName = User.FindFirstValue(ClaimTypes.Name);

        return Ok($"Acesso Autorizado! Bem-vindo(a) à área VIP, {userName}. Seu e-mail registrado é {userEmail}.");
    }

    // --- MÉTODO FÁBRICA DE TOKENS ---
    private string CreateToken(User user)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Email, user.Email)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
            _configuration.GetSection("Jwt:Key").Value!));

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.Now.AddDays(1),
            signingCredentials: creds
        );

        var jwt = new JwtSecurityTokenHandler().WriteToken(token);

        return jwt;
    }
}