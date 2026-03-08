using Microsoft.EntityFrameworkCore;
using SecureAuthAPI.Models;

namespace SecureAuthAPI.Data;

public class AppDbContext : DbContext
{
    // O construtor recebe as opções (como a string de conexão) e passa para a classe base do Entity Framework
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Aqui nós dizemos ao C# quais classes vão virar tabelas de verdade
    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }

    // Este método é executado na hora de criar o banco, permitindo configurações avançadas
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1. Regra de Segurança: Garantir que o E-mail seja único no banco inteiro
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // 2. Seed de Dados: Já criar os perfis "Admin" e "User" automaticamente
        modelBuilder.Entity<Role>().HasData(
            new Role { Id = 1, Name = "Admin" },
            new Role { Id = 2, Name = "User" }
        );
    }
}