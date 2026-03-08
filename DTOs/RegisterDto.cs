namespace SecureAuthAPI.DTOs;

public class RegisterDto
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty; // Aqui recebemos a senha "limpa" (ex: senha123)
}