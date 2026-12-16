var builder = DistributedApplication.CreateBuilder(args);

// SQL Server в контейнере Docker. Данные хранятся в томе и сохраняются между запусками
var sqlServer = builder.AddSqlServer("sql")
    .WithDataVolume("autoservice-sql-data");

var database = sqlServer.AddDatabase("autoservice");

builder.AddProject<Projects.AutoService_Api>("api")
    .WithReference(database)
    .WaitFor(database)
    .WithHttpHealthCheck("/health");

builder.Build().Run();
