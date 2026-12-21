var builder = DistributedApplication.CreateBuilder(args);

var sqlServer = builder.AddSqlServer("sql")
    .WithDataVolume("hotel-mssql-data")
    .AddDatabase("hoteldb");

builder.AddProject<Projects.Hotel_Api>("hotel-api")
    .WithReference(sqlServer)
    .WaitFor(sqlServer);

builder.Build().Run();
