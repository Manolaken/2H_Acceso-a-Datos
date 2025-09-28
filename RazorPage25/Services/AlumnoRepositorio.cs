using Modelos;
using System.Linq;

namespace Services
{ 

    public class AlumnoRepositorio : IAlumnoRepositorio
    {
        //Propiedades de la clase AlumnoRepositorio
        public List<Alumno> listaAlumnos;

        // Contructor
        public AlumnoRepositorio()
        {
            listaAlumnos = new List<Alumno>()
            {
                new Alumno() {Id = 1, Nombre = "Victor Archidona", CursoID = Curso.H2, Email = "archidona@gmail.com", Foto = "victorarchidona.jpg"},
                new Alumno() {Id = 2, Nombre = "Silvia Arnas", CursoID = Curso.H1, Email = "silviaarnas@gmail.com", Foto = "silviaarnas.jpg"},
                new Alumno() {Id = 3, Nombre = "Diego Ballonga", CursoID = Curso.H2, Email = "diegoballonga@gmail.com", Foto = "diegoballonga.jpg"},
                new Alumno() {Id = 4, Nombre = "Mario Bueno", CursoID = Curso.E2, Email = "mariobueno@gmail.com", Foto = "mariobueno.jpg"}
            };
        }

        public IEnumerable<Alumno> GetAllAlumnos()
        {
            return listaAlumnos;
        }

        public Alumno GetAlumno(int id)
        {
            return listaAlumnos.FirstOrDefault(a => a.Id == id);
        }
    }
}