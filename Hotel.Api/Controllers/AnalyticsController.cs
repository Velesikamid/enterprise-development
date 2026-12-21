using Hotel.Application.Contracts;
using Hotel.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnalyticsController(HotelAnalyticsService service) : ControllerBase
{
    [HttpGet("clients-by-room-type/{roomTypeId:long}")]
    public async Task<ActionResult<IList<ClientNameDto>>> ClientsByRoomType(long roomTypeId) =>
        Ok(await service.GetClientsByRoomType(roomTypeId));

    [HttpGet("booked-rooms")]
    public async Task<ActionResult<IList<RoomNumberDto>>> BookedRooms([FromQuery] DateTime date) =>
        Ok(await service.GetBookedRooms(date));

    [HttpGet("top-booked-rooms")]
    public async Task<ActionResult<IList<RoomNumberDto>>> TopBookedRooms([FromQuery] int count = 5) =>
        Ok(await service.GetTopBookedRooms(count));

    [HttpGet("booking-counts")]
    public async Task<ActionResult<IList<RoomBookingCountDto>>> BookingCounts() =>
        Ok(await service.GetBookingCounts());

    [HttpGet("top-clients")]
    public async Task<ActionResult<IList<ClientNameDto>>> TopClients([FromQuery] int count = 5) =>
        Ok(await service.GetTopClients(count));
}
