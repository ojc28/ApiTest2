using Microsoft.AspNetCore.Mvc;
using ApiTest2.Models;
using ApiTest2.Service;

namespace ApiTest2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmpleadoController : ControllerBase
{
    private readonly EmpleadoService _empleadoService;

    public EmpleadoController(EmpleadoService empleadoService)
    {
        _empleadoService = empleadoService;
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetEmpleado(int id)
    {
        var empleado = await _empleadoService.ConsultarempleadoxIDAsync(id);
        if (empleado == null)
        {
            return NotFound();
        }
        return Ok(empleado);
    }

    [HttpGet]
    public async Task<IActionResult> GetEmpleados()
    {
        var empleados = await _empleadoService.ConsultarempleadosAsync();
        return Ok(empleados);
    }

    [HttpPost("Insertar")]
    public async Task<IActionResult> CreateEmpleado([FromBody] CrearEmpleadoRequest request)
    {
        var empleado = await _empleadoService.CrearEmpleadoAsync(request);
        return CreatedAtAction(nameof(GetEmpleado), new { id = empleado.Id }, empleado);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateEmpleado(int id, [FromBody] CrearEmpleadoRequest request)
    {
        var success = await _empleadoService.ActualizarEmpleadoAsync(id, request);
        if (!success)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteEmpleado(int id)
    {
        var success = await _empleadoService.EliminarEmpleadoAsync(id);
        if (!success)
        {
            return NotFound();
        }
        return NoContent();
    }
}
