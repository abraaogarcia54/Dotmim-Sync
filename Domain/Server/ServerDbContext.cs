using DotmimSync.Teste.Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace DotmimSync.Teste.Domain;

public class ServerDbContext : DbContext
{
    public ServerDbContext(DbContextOptions options) : base(options) { }
    
    public DbSet<Pessoa> Pessoa { get; set; }
}