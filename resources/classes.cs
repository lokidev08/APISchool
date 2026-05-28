using System.ComponentModel.DataAnnotations.Schema;

public class Mandatory
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public DateOnly CreatedAt { get; set; } = DateOnly.FromDateTime(DateTime.Now);

    [Column(TypeName = "nvarchar(20)")]
    public required string CreatedBy { get; set; }

    [Column(TypeName = "nvarchar(5)")]
    public required string Status { get; set; }
}

public class Curso : Mandatory
{
    public required string Name { get; set; }

    public ICollection<Curso> Cursos { get; set; } = new List<Curso>();
}

public class Seccion : Mandatory
{
    public Guid IdCurso { get; set; }

    public required string Name { get; set; }

    public required string ProfesorEncargado { get; set; }

    public required DateOnly FechaInicio { get; set; }

    public required DateOnly FechaFin { get; set; }

    public ICollection<Seccion> Secciones { get; set; } = new List<Seccion>();
}

public class Alumno : Mandatory
{
    public required string Name { get; set; }

    public required string Apellido { get; set; }

    [Column(TypeName = "nvarchar(1)")]
    public required string Sexo { get; set; }

    public required DateOnly FechaNacimiento { get; set; }

    public required string NumeroIdentificacion { get; set; }

    public ICollection<Alumno> Alumnos { get; set; } = new List<Alumno>();
}

public class Profesor : Mandatory
{
    public required string Name { get; set; }

    public required string Apellido { get; set; }

    [Column(TypeName = "nvarchar(1)")]
    public required string Sexo { get; set; }

    public required string Cedula { get; set; }

    public ICollection<Profesor> Profesores { get; set; } = new List<Profesor>();
}

public class SeccionAlumno : Mandatory
{
    public Guid IdSeccion { get; set; }

    public Guid IdAlumno { get; set; }

    public ICollection<SeccionAlumno> SeccionesAlumnos { get; set; } = new List<SeccionAlumno>();
}

public class AlumnoCreateRequest
{
    public required string Name { get; set; }
    public required string Apellido { get; set; }
    public required string Sexo { get; set; }
    public required DateOnly FechaNacimiento { get; set; }
    public required string NumeroIdentificacion { get; set; }
    public required string CreatedBy { get; set; }
    public required string Status { get; set; }
}

public class CursoCreateRequest
{
    public required string Name { get; set; }
    public required string CreatedBy { get; set; }
    public required string Status { get; set; }
}

public class ProfesorCreateRequest
{
    public required string Name { get; set; }
    public required string Apellido { get; set; }
    public required string Sexo { get; set; }
    public required string Cedula { get; set; }
    public required string CreatedBy { get; set; }
    public required string Status { get; set; }
}

public class SeccionCreateRequest
{
    public required Guid IdCurso { get; set; }
    public required string Name { get; set; }
    public required string ProfesorEncargado { get; set; }
    public required DateOnly FechaInicio { get; set; }
    public required DateOnly FechaFin { get; set; }
    public required string CreatedBy { get; set; }
    public required string Status { get; set; }
}

public class SeccionAlumnoCreateRequest
{
    public required Guid IdSeccion { get; set; }
    public required Guid IdAlumno { get; set; }
    public required string CreatedBy { get; set; }
    public required string Status { get; set; }
}