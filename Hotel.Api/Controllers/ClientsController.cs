using Hotel.Application.Contracts.Clients;
using Hotel.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientsController(ClientService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IList<ClientDto>>> GetAll() => Ok(await service.GetAll());

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ClientDto>> Get(long id)
    {
        var dto = await service.Get(id);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<ClientDto>> Create([FromBody] ClientCreateUpdateDto dto)
    {
        try
        {
            var created = await service.Create(dto);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }
        catch (DbUpdateException)
        {
            return Conflict();
        }
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<ClientDto>> Update(long id, [FromBody] ClientCreateUpdateDto dto)
    {
        try { return Ok(await service.Update(dto, id)); }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (DbUpdateException) { return Conflict(); }
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id) => await service.Delete(id) ? NoContent() : NotFound();
}
