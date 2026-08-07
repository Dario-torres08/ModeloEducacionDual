using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ModeloEducacionDual.Data;
using ModeloEducacionDual.Models;

namespace ModeloEducacionDual.Controllers
{
    public class EmpresaController : Controller
    {
        private readonly AppDbContext _context;

        public EmpresaController(AppDbContext context)
        {
            _context = context;
        }

        //Get: /Empresa
        public async Task<IActionResult> Index()
        {
            var now = DateTime.Now;

            var model = new DashboardViewModel
            {
                TotalEmpresas = await _context.Empresas.CountAsync(),
                TotalVacantesActivas = await _context.Vacantes.CountAsync(v => v.Activa),
                TotalEstudiantes = await _context.Estudiantes.CountAsync(),
                TotalPostulaciones = await _context.Postulaciones.CountAsync(),

                PostulacionesPendientes = await _context.Postulaciones
                    .CountAsync(p => p.Estado == EstadoPostulacion.Pendiente),
                PostulacionesAceptadas = await _context.Postulaciones
                    .CountAsync(p => p.Estado == EstadoPostulacion.Aceptada),
                PostulacionesRechazadas = await _context.Postulaciones
                    .CountAsync(p => p.Estado == EstadoPostulacion.Rechazada),

                VacantesRecientes = await _context.Vacantes
                    .Where(v => v.Activa)
                    .Include(v => v.Empresa)
                    .OrderByDescending(v => v.FechaPublicacion)
                    .Take(5)
                    .ToListAsync(),

                PostulacionesRecientes = await _context.Postulaciones
                    .Include(p => p.Vacante)
                    .Include(p => p.Estudiante)
                    .OrderByDescending(p => p.FechaPostulacion)
                    .Take(5)
                    .ToListAsync(),

                EmpresasDestacadas = await _context.Empresas
                    .Include(e => e.Vacantes)
                    .OrderByDescending(e => e.Vacantes.Count(v => v.Activa))
                    .Take(5)
                    .ToListAsync()
            };

            return View(model);
        }

        //Get: /Empresa/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var empresa = await _context.Empresas
                .Include(e => e.Vacantes)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (empresa == null) return NotFound();

            return View(empresa);
        }

        //Get: /Empresa/Create
        public IActionResult Create()
        {
            return View();
        }

        //POST: /Empresa/create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Empresa empresa)
        {
            if (ModelState.IsValid)
            {
                _context.Add(empresa);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(empresa);
        }

        //Get: /Empresa/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var empresa = await _context.Empresas.FindAsync(id);

            if (empresa == null) return NotFound();

            return View(empresa);
        }


        //POST: /Empresa/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Empresa empresa)
        {
            if (id != empresa.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(empresa);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmpresaExiste(empresa.Id)) return NotFound();
                    throw;
                }

                return RedirectToAction(nameof(Index));
            }
            return View(empresa);
        }

        //Get: /Empresa/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var empresa = await _context.Empresas
            .Include(e => e.Vacantes)
            .FirstOrDefaultAsync(e => e.Id == id);

            if (empresa == null) return NotFound();

            return View(empresa);
        }

        //POST: /Empresa/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            var empresa = await _context.Empresas.FindAsync(id);

            if (empresa != null)
            {
                _context.Empresas.Remove(empresa);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool EmpresaExiste(int id)
        {
            return _context.Empresas.Any(e => e.Id == id);
        }
    }
}