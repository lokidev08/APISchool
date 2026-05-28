using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using APISchool.Data;
using APISchool;

namespace APISchool.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProfesoresController : ControllerBase
{
    private readonly ColegioDbContext _context;

    public ProfesoresController(ColegioDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Profesor>>> Get()
    {
        return await _context.Profesores.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Profesor>> Get(Guid id)
    {
        var profesor = await _context.Profesores.FindAsync(id);
        if (profesor == null) return NotFound();
        return profesor;
    }

    [HttpPost]
    public async Task<ActionResult<Profesor>> Post(ProfesorCreateRequest request)
    {
        var profesor = new Profesor
        {
            Name = request.Name,
            Apellido = request.Apellido,
            Sexo = request.Sexo,
            Cedula = request.Cedula,
            CreatedBy = request.CreatedBy,
            Status = request.Status
        };
        _context.Profesores.Add(profesor);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = profesor.Id }, profesor);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(Guid id, Profesor profesor)
    {
        if (id != profesor.Id) return BadRequest();
        _context.Entry(profesor).State = EntityState.Modified;
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Profesores.AnyAsync(e => e.Id == id)) return NotFound();
            throw;
        }
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var profesor = await _context.Profesores.FindAsync(id);
        if (profesor == null) return NotFound();
        _context.Profesores.Remove(profesor);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
