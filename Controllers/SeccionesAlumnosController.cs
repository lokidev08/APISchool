using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using APISchool.Data;
using APISchool;

namespace APISchool.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SeccionesAlumnosController : ControllerBase
{
    private readonly ColegioDbContext _context;

    public SeccionesAlumnosController(ColegioDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SeccionAlumno>>> Get()
    {
        return await _context.SeccionesAlumnos.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SeccionAlumno>> Get(Guid id)
    {
        var sa = await _context.SeccionesAlumnos.FindAsync(id);
        if (sa == null) return NotFound();
        return sa;
    }

    [HttpPost]
    public async Task<ActionResult<SeccionAlumno>> Post(SeccionAlumnoCreateRequest request)
    {
        var sa = new SeccionAlumno
        {
            IdSeccion = request.IdSeccion,
            IdAlumno = request.IdAlumno,
            CreatedBy = request.CreatedBy,
            Status = request.Status
        };
        _context.SeccionesAlumnos.Add(sa);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = sa.Id }, sa);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(Guid id, SeccionAlumno sa)
    {
        if (id != sa.Id) return BadRequest();
        _context.Entry(sa).State = EntityState.Modified;
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.SeccionesAlumnos.AnyAsync(e => e.Id == id)) return NotFound();
            throw;
        }
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var sa = await _context.SeccionesAlumnos.FindAsync(id);
        if (sa == null) return NotFound();
        _context.SeccionesAlumnos.Remove(sa);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
