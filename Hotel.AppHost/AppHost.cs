var builder = DistributedApplication.CreateBuilder(args);

var sqlServer = builder.AddSqlServer("sql")
    .WithDataVolume("hotel-mssql-data")
    .AddDatabase("hoteldb");

var nats = builder.AddNats("nats")
    .WithDataVolume("hotel-nats-data");

builder.AddProject<Projects.Hotel_Api>("hotel-api")
    .WithReference(sqlServer)
    .WithReference(nats)
    .WaitFor(sqlServer)
    .WaitFor(nats);

builder.AddProject<Projects.Hotel_Generator>("hotel-generator")
    .WithReference(nats)
    .WaitFor(nats);

builder.Build().Run();
