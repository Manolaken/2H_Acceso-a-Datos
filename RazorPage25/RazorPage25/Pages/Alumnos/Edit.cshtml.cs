using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Modelos;
using Services;

namespace RazorPage25.Pages.Alumnos
{
    public class EditModel : PageModel
    {
        private readonly IAlumnoRepositorio alumnoRepositorio;
        public Alumno Alumno { get; set; }

        //Constructor
        public EditModel(IAlumnoRepositorio alumnoRepositorio)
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

