using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Modelos;
using Services;


namespace RazorPage25.Pages.Alumnos
{
    public class IndexModel : PageModel
    {
        // Inyectar el repositorio
        private readonly IAlumnoRepositorio alumnoRepositorio;
        public IEnumerable<Alumno> Alumnos;
        // Constructor
        public IndexModel(IAlumnoRepositorio alumnoRepositorio)
        {
            this.alumnoRepositorio = alumnoRepositorio;
        }
        // Método OnGet que se carga al entrar en la página
        public void OnGet()
        {
            Alumnos = alumnoRepositorio.GetAllAlumnos();
        }
    }
}
