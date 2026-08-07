using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ModeloEducacionDual.Data;
using ModeloEducacionDual.Models;

namespace ModeloEducacionDual.Controllers
{
    public class PostulacionController : Controller
    {
        private readonly AppDbContext _context;

        public PostulacionController(AppDbContext context)
        {
            _context = context;
        }


        //Get: /Postulacion
        //Este método responde a una petición HTTP GET cuando entras a la ruta /Postulacion
        public async Task<IActionResult> Index()
        {
            var postulaciones = await _context.Postulaciones
            .Include(p => p.Vacante!).ThenInclude(v => v.Empresa!)
            .Include(p => p.Estudiante)
            .OrderByDescending(p => p.Id)
            .ToListAsync();

            return View(postulaciones);
        }

        //Get: Postulaciones/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var postulacion = await _context.Postulaciones
            .Include(p => p.Vacante!)
            .ThenInclude(v => v.Empresa!)
            .Include(p => p.Estudiante)
            .FirstOrDefaultAsync(p => p.Id == id);

            if (postulacion == null) return NotFound();

            return View(postulacion);
        }

        //Get: /Postulacion/Create
        public IActionResult Create()
        {
            CargarVacantes();
            CargarEstudiantes();
            return View();
        }

        //POST: /Postulacion/Create
        // Este metodo se ejecuta cuando el formulario de creacion se envia
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Postulacion postulacion)
        {
            // Verificar que no exista ya una postulacion del mismo estudiante 
            // a la misma vacante
            bool YaPostulado = await _context.Postulaciones
            .AnyAsync(p => p.NumControl == postulacion.NumControl
                        && p.IdVacante == postulacion.IdVacante);

            if (YaPostulado)
            {
                ModelState.AddModelError("",
                "Este estudiante ya tiene una postulacion para esta vacante.");
            }

            if (ModelState.IsValid)
            {
                postulacion.Estado = EstadoPostulacion.Pendiente;
                _context.Add(postulacion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            CargarVacantes(postulacion.IdVacante);
            CargarEstudiantes(postulacion.NumControl);
            return View(postulacion);

        }

        //GET: /Postulacion/Edit/5
        //En postulaciones, editar significa cambiar el estado solamente
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var postulacion = await _context.Postulaciones
            .Include(p => p.Vacante!)
            .Include(p => p.Estudiante!)
            .FirstOrDefaultAsync(p => p.Id == id);

            if (postulacion == null) return NotFound();

            return View(postulacion);
        }

        //POST: Postulacion/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Postulacion postulacion)
        {
            if (id != postulacion.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    //solo actualizamos el estado, no tocamos el resto
                    var postulacionExistente = await _context.Postulaciones
                    .FindAsync(id);

                    if (postulacionExistente == null) return NotFound();

                    postulacionExistente.Estado = postulacion.Estado;
                    await _context.SaveChangesAsync();
                }
                catch
                {
                    if (!PostulacionExiste(postulacion.Id)) return NotFound();
                    throw;
                }

                return RedirectToAction(nameof(Index));
            }
            return View(postulacion);
        }


        //Get: /Postulacion/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var postulacion = await _context.Postulaciones
            .Include(p => p.Vacante!)
                .ThenInclude(v => v.Empresa!)
            .Include(p => p.Estudiante)
            .FirstOrDefaultAsync(p => p.Id == id);

            if (postulacion == null) return NotFound();

            return View(postulacion);
        }

        //POST: /Postulacion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var postulacion = await _context.Postulaciones.FindAsync(id);

            if (postulacion != null)
            {
                _context.Postulaciones.Remove(postulacion);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // metodos privados

        private void CargarVacantes(int? selectedId = null)
        {
            var vacantes = _context.Vacantes
            .Where(v => v.Activa)
            .Include(v => v.Empresa)
            .OrderBy(v => v.Titulo)
            .Select(v => new
            {
                //En lugar de solo mostrar el titulo de la vacante, muestra el nombre de la empresa
                //Asi el usuario sabe exactamente a que empresa corresponde cada vacante sin abrir
                //otra pantalla
                v.Id,
                Nombre = v.Titulo + " - " + v.Empresa!.NombreEmpresa

            })
            .ToList();

            ViewBag.IdVacante = new SelectList(vacantes, "Id", "Nombre", selectedId);
        }

        private void CargarEstudiantes(int? selectedNumControl = null)
        {
            var estudiantes = _context.Estudiantes
            .OrderBy(e => e.Apellido)
            .Select(e => new
            {
                e.NumControl,
                Nombre = e.Apellido + ", " + e.Nombre +
                    " (" + e.NumControl + ")"
            })
            .ToList();

            ViewBag.NumControl = new SelectList(
                estudiantes, "NumControl", "Nombre", selectedNumControl);
        }

        private bool PostulacionExiste(int id) =>
        _context.Postulaciones.Any(p => p.Id == id);
    }
}
