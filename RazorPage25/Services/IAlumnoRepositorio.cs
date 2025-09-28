using Modelos;

namespace Services
{
    //Definición de la interfaz IAlumnoRepositorio
    public interface IAlumnoRepositorio
    {
        IEnumerable<Alumno> GetAllAlumnos();

        Alumno GetAlumno(int id);
    }
}