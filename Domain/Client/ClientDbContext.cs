using DotmimSync.Teste.Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace DotmimSync.Teste.Domain;

public class ClientDbContext : DbContext
{
    public ClientDbContext(DbContextOptions<ClientDbContext> options) : base(options) { }
    
    public DbSet<Pessoa> Pessoa { get; set; }
}