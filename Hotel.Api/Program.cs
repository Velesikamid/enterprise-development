using Hotel.Application.Services;
using Hotel.Domain;
using Hotel.Domain.Model;
using Hotel.Infrastructure.InMemory;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddSingleton<IRepository<RoomType, long>, RoomTypeInMemoryRepository>();
builder.Services.AddSingleton<IRepository<Room, long>, RoomInMemoryRepository>();
builder.Services.AddSingleton<IRepository<Client, long>, ClientInMemoryRepository>();
builder.Services.AddSingleton<IRepository<Booking, long>, BookingInMemoryRepository>();

builder.Services.AddSingleton<RoomTypeService>();
builder.Services.AddSingleton<RoomService>();
builder.Services.AddSingleton<ClientService>();
builder.Services.AddSingleton<BookingService>();
builder.Services.AddSingleton<HotelAnalyticsService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();
app.MapControllers();

app.Run();
