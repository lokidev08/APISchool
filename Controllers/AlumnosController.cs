using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using APISchool.Data;
using APISchool;

namespace APISchool.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AlumnosController : ControllerBase
{
    private readonly ColegioDbContext _context;

    public AlumnosController(ColegioDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Alumno>>> Get()
    {
        return await _context.Alumnos.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Alumno>> Get(Guid id)
    {
        var alumno = await _context.Alumnos.FindAsync(id);
        if (alumno == null) return NotFound();
        return alumno;
    }

    [HttpPost]
    public async Task<ActionResult<Alumno>> Post(AlumnoCreateRequest request)
    {
        var alumno = new Alumno
        {
            Name = request.Name,
            Apellido = request.Apellido,
            Sexo = request.Sexo,
            FechaNacimiento = request.FechaNacimiento,
            NumeroIdentificacion = request.NumeroIdentificacion,
            CreatedBy = request.CreatedBy,
            Status = request.Status
        };
        _context.Alumnos.Add(alumno);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = alumno.Id }, alumno);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(Guid id, Alumno alumno)
    {
        if (id != alumno.Id) return BadRequest();
        _context.Entry(alumno).State = EntityState.Modified;
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Alumnos.AnyAsync(e => e.Id == id)) return NotFound();
            throw;
        }
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var alumno = await _context.Alumnos.FindAsync(id);
        if (alumno == null) return NotFound();
        _context.Alumnos.Remove(alumno);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
