using Dotmim.Sync;
using Dotmim.Sync.MySql;

var serverConnection = "Server=localhost;Port=3307;User=root;Database=server_db;Password=genesysjp;";
var clientConnection = "Server=localhost;Port=3308;User=root;Database=client_db;Password=genesysjp;";

var serverProvider = new MySqlSyncProvider(serverConnection);
var clientProvider = new MySqlSyncProvider(clientConnection);

var setup = new SyncSetup();

setup.Tables.Add("Pessoa");

setup.Filters.Add("Pessoa", "cliente_id");

var agent = new SyncAgent(clientProvider, serverProvider);

var parameters = new SyncParameters
{
    {"cliente_id", 1}
};

while (true)
{
    try
    {
        var result = await agent.SynchronizeAsync(setup, parameters);
        Console.WriteLine(result);
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
    await Task.Delay(5000);
}

/*
 * dotnet ef migrations add InitialClient \
   --context ClientDbContext \
   --output-dir Migrations/Client
   
   dotnet ef migrations add InitialServer \
   --context ServerDbContext \
   --output-dir Migrations/Server
 */
 
 /*
  * dotnet ef database update --context ClientDbContext
  * dotnet ef database update --context ServerDbContext
  */