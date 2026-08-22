using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmpleadosApi.Data;
using EmpleadosApi.DTOs;
using EmpleadosApi.Models;

namespace EmpleadosApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmpleadoController : ControllerBase
{
    private readonly AppDbContext _context;

    public EmpleadoController(AppDbContext context) => _context = context;

    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var empleados = await _context.Empleados
            .Include(e => e.Ciudad)
            .Include(e => e.EmpleadoDepartamentos)
                .ThenInclude(ed => ed.Departamento)
            .ToListAsync();

        return Ok(empleados);
    }

    
    [HttpPost]
    public async Task<IActionResult> Create(CrearEmpleadoDto dto)
    {
        var ciudad = await _context.Ciudades.FindAsync(dto.CiudadId);
        if (ciudad is null) return BadRequest("La ciudad indicada no existe.");

        var empleado = new Empleado
        {
            Nombre = dto.Nombre,
            FechaIngreso = dto.FechaIngreso,
            Puesto = dto.Puesto,
            Sueldo = dto.Sueldo,
            CiudadId = dto.CiudadId
        };

        _context.Empleados.Add(empleado);
        

        foreach (var depId in dto.DepartamentoIds)
        {
            var depExiste = await _context.Departamentos.AnyAsync(d => d.DepartamentoId == depId);
            if (!depExiste) continue; // ignora ids inválidos, o podrías devolver BadRequest

            _context.EmpleadoDepartamentos.Add(new EmpleadoDepartamento
            {
                EmpleadoId = empleado.EmpleadoId,
                DepartamentoId = depId
            });
        }

        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), null, empleado);
    }

    
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, ActualizarEmpleadoDto dto)
    {
        var empleado = await _context.Empleados.FindAsync(id);
        if (empleado is null) return NotFound();

        var ciudad = await _context.Ciudades.FindAsync(dto.CiudadId);
        if (ciudad is null) return BadRequest("La ciudad indicada no existe.");

        empleado.Nombre = dto.Nombre;
        empleado.FechaIngreso = dto.FechaIngreso;
        empleado.Puesto = dto.Puesto;
        empleado.Sueldo = dto.Sueldo;
        empleado.CiudadId = dto.CiudadId;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var empleado = await _context.Empleados
            .Include(e => e.EmpleadoDepartamentos)
            .FirstOrDefaultAsync(e => e.EmpleadoId == id);

        if (empleado is null) return NotFound();

        _context.EmpleadoDepartamentos.RemoveRange(empleado.EmpleadoDepartamentos);
        _context.Empleados.Remove(empleado);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}