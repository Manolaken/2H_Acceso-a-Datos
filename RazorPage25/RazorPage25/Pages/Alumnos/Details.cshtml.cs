using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Modelos;
using Services;

namespace RazorPage25.Pages.Alumnos
{
    public class DetailsModel : PageModel
    {
        //Inyección de dependencias
        //Propiedades de la clase DetailsModel
        private readonly IAlumnoRepositorio alumnoRepositorio;
        public Alumno Alumno { get; set; }

        //Constructor
        public DetailsModel(IAlumnoRepositorio alumnoRepositorio)
        {
            this.alumnoRepositorio = alumnoRepositorio;
        }

        //Métodos de la clase DetailsModel
        public void OnGet(int id)
        {
            Alumno = alumnoRepositorio.GetAlumno(id);
        }
    }
}
