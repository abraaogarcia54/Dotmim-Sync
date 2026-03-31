using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DotmimSync.Teste.Domain;

public class ClientDbContextFactory : IDesignTimeDbContextFactory<ClientDbContext>
{
    public ClientDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ClientDbContext>();

        var connectionString = "Server=localhost;Port=3308;User=root;Database=client_db;Password=genesysjp;";
        
        optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
        return new ClientDbContext(optionsBuilder.Options);
    }
}