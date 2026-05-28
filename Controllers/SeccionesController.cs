using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using APISchool.Data;
using APISchool;

namespace APISchool.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SeccionesController : ControllerBase
{
    private readonly ColegioDbContext _context;

    public SeccionesController(ColegioDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Seccion>>> Get()
    {
        return await _context.Secciones.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Seccion>> Get(Guid id)
    {
        var seccion = await _context.Secciones.FindAsync(id);
        if (seccion == null) return NotFound();
        return seccion;
    }

    [HttpPost]
    public async Task<ActionResult<Seccion>> Post(SeccionCreateRequest request)
    {
        var seccion = new Seccion
        {
            IdCurso = request.IdCurso,
            Name = request.Name,
            ProfesorEncargado = request.ProfesorEncargado,
            FechaInicio = request.FechaInicio,
            FechaFin = request.FechaFin,
            CreatedBy = request.CreatedBy,
            Status = request.Status
        };
        _context.Secciones.Add(seccion);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = seccion.Id }, seccion);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(Guid id, Seccion seccion)
    {
        if (id != seccion.Id) return BadRequest();
        _context.Entry(seccion).State = EntityState.Modified;
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Secciones.AnyAsync(e => e.Id == id)) return NotFound();
            throw;
        }
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var seccion = await _context.Secciones.FindAsync(id);
        if (seccion == null) return NotFound();
        _context.Secciones.Remove(seccion);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
