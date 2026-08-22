using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmpleadosApi.Data;
using EmpleadosApi.Models;

namespace EmpleadosApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DepartamentoController : ControllerBase
{
    private readonly AppDbContext _context;

    public DepartamentoController(AppDbContext context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var departamentos = await _context.Departamentos.ToListAsync();
        return Ok(departamentos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var dep = await _context.Departamentos.FindAsync(id);
        if (dep is null) return NotFound();
        return Ok(dep);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Departamento dto)
    {
        _context.Departamentos.Add(dto);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = dto.DepartamentoId }, dto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Departamento dto)
    {
        var dep = await _context.Departamentos.FindAsync(id);
        if (dep is null) return NotFound();

        dep.Nombre = dto.Nombre;
        dep.Descripcion = dto.Descripcion;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var dep = await _context.Departamentos.FindAsync(id);
        if (dep is null) return NotFound();

        _context.Departamentos.Remove(dep);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}