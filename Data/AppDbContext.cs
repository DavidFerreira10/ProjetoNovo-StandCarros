
using Microsoft.EntityFrameworkCore;
using ProjetoNovo.Models;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Carro> Carros { get; set; }
}