using Hotel.Application.Contracts.Bookings;
using Hotel.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController(BookingService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IList<BookingDto>>> GetAll() => Ok(await service.GetAll());

    [HttpGet("{id:long}")]
    public async Task<ActionResult<BookingDto>> Get(long id)
    {
        var dto = await service.Get(id);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<BookingDto>> Create([FromBody] BookingCreateUpdateDto dto)
    {
        try
        {
            var created = await service.Create(dto);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }
        catch (KeyNotFoundException) { return BadRequest(); }
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<BookingDto>> Update(long id, [FromBody] BookingCreateUpdateDto dto)
    {
        try { return Ok(await service.Update(dto, id)); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id) => await service.Delete(id) ? NoContent() : NotFound();
}
