using System.Text.Json;
using Hotel.Application.Contracts.Bookings;
using Hotel.Domain.Model;
using Hotel.Infrastructure.EFCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NATS.Client.Core;

namespace Hotel.Infrastructure.Nats;

public sealed class NatsBookingConsumer(
    IServiceScopeFactory scopeFactory,
    ILogger<NatsBookingConsumer> logger,
    string natsUrl) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var connection = new NatsConnection(new NatsOpts { Url = natsUrl });
                await foreach (var message in connection.SubscribeAsync<string>("hotel.bookings", cancellationToken: stoppingToken))
                {
                    if (string.IsNullOrWhiteSpace(message.Data))
                    {
                        logger.LogWarning("Received an empty booking contract");
                        continue;
                    }

                    var dto = JsonSerializer.Deserialize<BookingCreateUpdateDto>(message.Data);
                    if (dto is null)
                    {
                        logger.LogWarning("Received an invalid booking contract");
                        continue;
                    }

                    using var scope = scopeFactory.CreateScope();
                    var dbContext = scope.ServiceProvider.GetRequiredService<HotelDbContext>();

                    var client = await dbContext.Clients.FindAsync([dto.Client.Id], stoppingToken);
                    var room = await dbContext.Rooms.Include(x => x.Type).FirstOrDefaultAsync(x => x.Id == dto.Room.Id, stoppingToken);
                    if (client is null || room is null)
                    {
                        logger.LogWarning("Booking references missing client {ClientId} or room {RoomId}", dto.Client.Id, dto.Room.Id);
                        continue;
                    }

                    var nextId = await dbContext.Bookings.CountAsync(stoppingToken) == 0
                        ? 1
                        : await dbContext.Bookings.MaxAsync(x => x.Id, stoppingToken) + 1;

                    dbContext.Bookings.Add(new Booking
                    {
                        Id = nextId,
                        ArrivalDate = dto.ArrivalDate,
                        DayNumber = dto.DayNumber,
                        Client = client,
                        Room = room
                    });
                    await dbContext.SaveChangesAsync(stoppingToken);
                    logger.LogInformation("Saved generated booking {BookingId}", nextId);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogWarning(exception, "NATS connection failed; retrying in 5 seconds");
                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
            }
        }
    }
}
