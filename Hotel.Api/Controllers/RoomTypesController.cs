using Hotel.Application.Contracts.RoomTypes;
using Hotel.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomTypesController(RoomTypeService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IList<RoomTypeDto>>> GetAll() => Ok(await service.GetAll());

    [HttpGet("{id:long}")]
    public async Task<ActionResult<RoomTypeDto>> Get(long id)
    {
        var dto = await service.Get(id);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<RoomTypeDto>> Create([FromBody] RoomTypeCreateUpdateDto dto)
    {
        var created = await service.Create(dto);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<RoomTypeDto>> Update(long id, [FromBody] RoomTypeCreateUpdateDto dto)
    {
        try { return Ok(await service.Update(dto, id)); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id) => await service.Delete(id) ? NoContent() : NotFound();
}
