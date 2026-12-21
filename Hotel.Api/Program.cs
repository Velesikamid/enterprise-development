using Hotel.Application.Services;
using Hotel.Domain;
using Hotel.Domain.Model;
using Hotel.Infrastructure.EFCore;
using Hotel.Infrastructure.Nats;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddSqlServerDbContext<HotelDbContext>("hoteldb");

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddScoped<IRepository<RoomType, long>, EfCoreRepository<RoomType, long>>();
builder.Services.AddScoped<IRepository<Room, long>, EfCoreRepository<Room, long>>();
builder.Services.AddScoped<IRepository<Client, long>, EfCoreRepository<Client, long>>();
builder.Services.AddScoped<IRepository<Booking, long>, EfCoreRepository<Booking, long>>();

builder.Services.AddScoped<RoomTypeService>();
builder.Services.AddScoped<RoomService>();
builder.Services.AddScoped<ClientService>();
builder.Services.AddScoped<BookingService>();
builder.Services.AddScoped<HotelAnalyticsService>();

var natsUrl = builder.Configuration.GetConnectionString("nats")
    ?? builder.Configuration["NATS_URL"]
    ?? "nats://localhost:4222";
builder.Services.AddSingleton(sp => new NatsBookingConsumer(
    sp.GetRequiredService<IServiceScopeFactory>(),
    sp.GetRequiredService<ILogger<NatsBookingConsumer>>(),
    natsUrl));
builder.Services.AddHostedService(sp => sp.GetRequiredService<NatsBookingConsumer>());

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<HotelDbContext>();
    await dbContext.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();
app.MapControllers();
app.MapDefaultEndpoints();

app.Run();
