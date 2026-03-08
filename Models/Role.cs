namespace SecureAuthAPI.Models;

public class Role
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // Ex: "Admin", "User"

    // Relacionamento: Um perfil pode pertencer a vários usuários
    public ICollection<User> Users { get; set; } = new List<User>();
}