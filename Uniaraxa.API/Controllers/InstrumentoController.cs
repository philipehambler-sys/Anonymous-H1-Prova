using Microsoft.AspNetCore.Mvc;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Service.Services;

namespace Uniaraxa.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InstrumentoController : ControllerBase
{
    private readonly IInstrumentoService _service;

    public InstrumentoController(IInstrumentoService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetAll() => Ok(_service.GetAll());

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var instrumento = _service.GetById(id);
        return instrumento is null ? NotFound() : Ok(instrumento);
    }

    [HttpPost]
    public IActionResult Add(Instrumento instrumento)
    {
        try
        {

            instrumento.Id = _service.Add(instrumento);
            return CreatedAtAction(nameof(GetById), new { id = instrumento.Id }, instrumento);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Instrumento instrumento)
    {
        try
        {
            instrumento.Id = id;
            return _service.Update(instrumento) ? NoContent() : NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
        => _service.Delete(id) ? NoContent() : NotFound();

}
    