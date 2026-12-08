var builder = DistributedApplication.CreateBuilder(args);

var connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=AutoServiceDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";

var api = builder.AddProject("api", "../AutoService.Api/AutoService.Api.csproj")
                 .WithEnvironment("ConnectionStrings__autoservice", connectionString);

builder.AddProject("datagenerator", "../AutoService.DataGenerator/AutoService.DataGenerator.csproj")
       .WithReference(api)
       .WithEnvironment("API_URL", api.GetEndpoint("http"))
       .WaitFor(api)
       .WithExplicitStart();

builder.Build().Run();