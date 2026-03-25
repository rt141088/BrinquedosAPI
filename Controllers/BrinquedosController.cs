
using Microsoft.AspNetCore.Mvc;
using BrinquedosAPI.Services;
using BrinquedosAPI.DTOs;

namespace BrinquedosAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BrinquedosController : ControllerBase
{
    private readonly IBrinquedoService _service;

    public BrinquedosController(IBrinquedoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await _service.GetAll());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _service.GetById(id);
        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Post(BrinquedoDTO dto)
    {
        var created = await _service.Create(dto);
        return Created($"/api/brinquedos/{created.Id}", created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, BrinquedoDTO dto)
    {
        await _service.Update(id, dto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.Delete(id);
        return NoContent();
    }
}
