using System.Text.Json;
using Bogus;
using Hotel.Application.Contracts.Bookings;
using Hotel.Application.Contracts.Clients;
using Hotel.Application.Contracts.RoomTypes;
using Hotel.Application.Contracts.Rooms;
using Hotel.Shared;
using NATS.Client.Core;

namespace Hotel.Generator;

public class Worker(ILogger<Worker> logger, IConfiguration configuration) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var natsUrl = configuration.GetConnectionString("nats")
            ?? configuration["NATS_URL"]
            ?? "nats://localhost:4222";

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var connection = new NatsConnection(new NatsOpts { Url = natsUrl });

                var faker = new Faker("en");
                var contractsSent = 0;

                while (!stoppingToken.IsCancellationRequested)
                {
                    var clientId = faker.Random.Long(1, 15);
                    var roomId = faker.Random.Long(1, 15);
                    var roomTypeId = roomId;

                    var roomType = new RoomTypeDto(roomTypeId, RoomCategory.Standard, 20m, 2, false, 4000m);
                    var room = new RoomDto(roomId, 200 + roomId, (roomId - 1) / 5 + 1, false, roomType);
                    var client = new ClientDto(clientId, faker.Random.Replace("##########"), faker.Person.LastName, faker.Person.FirstName, null,
                        faker.Person.DateOfBirth, faker.Address.CountryCode());

                    var contract = new BookingCreateUpdateDto(
                        faker.Date.Future(),
                        faker.Random.Long(1, 10),
                        client,
                        room);

                    var json = JsonSerializer.Serialize(contract);
                    await connection.PublishAsync("hotel.bookings", json, cancellationToken: stoppingToken);
                    contractsSent++;
                    logger.LogInformation("Sent generated booking contract #{Count}", contractsSent);

                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogWarning(exception, "NATS connection failed; retrying in 5 seconds");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }
}
