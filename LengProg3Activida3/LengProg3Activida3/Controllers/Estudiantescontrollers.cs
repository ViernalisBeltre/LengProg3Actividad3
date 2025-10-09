
using Microsoft.AspNetCore.Mvc;

namespace Actividad3LengProg3.Controllers
{
    public class EstudiantesController : Controller
    {
        private static List<Models.EstudianteViewModel> listaEstudiantes = new List<Models.EstudianteViewModel>();

        public ActionResult Index()
        {
            ViewBag.Carreras = ObtenerCarreras();
            ViewBag.Recintos = ObtenerRecintos();
            ViewBag.Generos = ObtenerGeneros();
            ViewBag.Turnos = ObtenerTurnos();
            return View();
        }

        [HttpPost]
        public ActionResult Registrar(Models.EstudianteViewModel estudiante)
        {
            if (estudiante.EstaBecado && (estudiante.PorcentajeBeca == null || estudiante.PorcentajeBeca < 0))
            {
                ModelState.AddModelError("PorcentajeBeca", "Debe ingresar un porcentaje válido de beca.");
            }

            if (ModelState.IsValid)
            {
                listaEstudiantes.Add(estudiante);
                return RedirectToAction("Lista");
            }

            ViewBag.Carreras = ObtenerCarreras();
            ViewBag.Recintos = ObtenerRecintos();
            ViewBag.Generos = ObtenerGeneros();
            ViewBag.Turnos = ObtenerTurnos();

            return View("Index", estudiante);
        }

        public ActionResult Lista()
        {
            return View(listaEstudiantes);
        }

        public ActionResult Editar(string matricula)
        {
            var estudiante = listaEstudiantes.FirstOrDefault(e => e.Matricula == matricula);
            if (estudiante == null) return HttpNotFound();

            ViewBag.Carreras = ObtenerCarreras();
            ViewBag.Recintos = ObtenerRecintos();
            ViewBag.Generos = ObtenerGeneros();
            ViewBag.Turnos = ObtenerTurnos();

            return View(estudiante);
        }

        private ActionResult HttpNotFound()
        {
            throw new NotImplementedException();
        }

        [HttpPost]
        public ActionResult Editar(Models.EstudianteViewModel estudiante)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Carreras = ObtenerCarreras();
                ViewBag.Recintos = ObtenerRecintos();
                ViewBag.Generos = ObtenerGeneros();
                ViewBag.Turnos = ObtenerTurnos();
                return View(estudiante);
            }

            var existente = listaEstudiantes.FirstOrDefault(e => e.Matricula == estudiante.Matricula);
            if (existente != null)
            {
                listaEstudiantes.Remove(existente);
                listaEstudiantes.Add(estudiante);
            }

            return RedirectToAction("Lista");
        }

        public ActionResult Eliminar(string matricula)
        {
            var estudiante = listaEstudiantes.FirstOrDefault(e => e.Matricula == matricula);
            if (estudiante != null)
                listaEstudiantes.Remove(estudiante);

            return RedirectToAction("Lista");
        }


        private List<string> ObtenerCarreras() => new List<string> { "Ingeniería de Software", "Administración", "Contabilidad", "Derechos" };
        private List<string> ObtenerRecintos() => new List<string> { "Santiago", "Santo Domingo", "San juan" };
        private List<string> ObtenerGeneros() => new List<string> { "Masculino", "Femenino", "Otro" };
        private List<string> ObtenerTurnos() => new List<string> { "Mañana", "Tarde", "Noche" };



    }
}
