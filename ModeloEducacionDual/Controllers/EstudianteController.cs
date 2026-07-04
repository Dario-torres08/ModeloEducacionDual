using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ModeloEducacionDual.Data;
using ModeloEducacionDual.Models;

namespace ModeloEducacionDual.Controllers
{
    public class EstudianteController : Controller
    {
        private readonly AppDbContext _context;

        public EstudianteController(AppDbContext context)
        {
            _context = context;
        }

        //Get: /Estudiante
        public async Task<IActionResult> Index()
        {
            var estudiantes = await _context.Estudiantes
            .OrderBy(e => e.Apellido)
            .ToListAsync();

            return View(estudiantes);
        }

        //Get: Estudiante/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var estudiante = await _context.Estudiantes
            .Include(e => e.Postulaciones)
            .ThenInclude(p => p.Vacante)
            .FirstOrDefaultAsync(e => e.NumControl == id.Value);

            if (estudiante == null) return NotFound();

            return View(estudiante);
        }

        //Get: /Estudiante/Create
        public IActionResult Create()
        {
            return View();
        }

        //POST: /Estudiante/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Estudiante estudiante)
        {
            bool numControlExiste = await _context.Estudiantes
                .AnyAsync(e => e.NumControl == estudiante.NumControl);

            if (numControlExiste)
            {
                ModelState.AddModelError("NumControl",
                    "Ya existe un estudiante con ese número de control.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(estudiante);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(estudiante);
        }

        //Get: /Estudiante/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var estudiante = await _context.Estudiantes.FindAsync(id);

            if (estudiante == null) return NotFound();

            return View(estudiante);
        }


        //Post: /Estudiante/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Estudiante estudiante)
        {
            if (id != estudiante.NumControl) return NotFound();

            bool numControlExiste = await _context.Estudiantes
                .AnyAsync(e => e.NumControl == estudiante.NumControl && e.NumControl != id);

            if (numControlExiste)
            {
                ModelState.AddModelError("NumControl",
                    "Ya existe un estudiante con ese número de control.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(estudiante);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EstudianteExiste(estudiante.NumControl)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(estudiante);
        }

        //Get: /Estudiante/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var estudiante = await _context.Estudiantes
            .FirstOrDefaultAsync(e => e.NumControl == id.Value);

            if (estudiante == null) return NotFound();

            return View(estudiante);
        }

        //POST: /Estudiante/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var estudiante = await _context.Estudiantes.FindAsync(id);

            if (estudiante != null)
            {
                _context.Estudiantes.Remove(estudiante);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool EstudianteExiste(int numControl) =>
            _context.Estudiantes.Any(e => e.NumControl == numControl);

    }


}
