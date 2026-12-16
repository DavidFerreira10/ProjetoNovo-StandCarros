
using Microsoft.EntityFrameworkCore;
using ProjetoNovo.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
public class AppDbContext : IdentityDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Carro> Carros { get; set; }
}