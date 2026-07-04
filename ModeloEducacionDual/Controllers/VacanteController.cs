using System.ComponentModel.Design;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ModeloEducacionDual.Data;
using ModeloEducacionDual.Models;

namespace ModeloEducacionDual.Controllers
{
    public class VacanteController : Controller
    {
        private readonly AppDbContext _context;

        public VacanteController(AppDbContext context)
        {
            _context = context;
        }

        // Get: /Vacante 
        public async Task<IActionResult> Index()
        {
            var vacantes = await _context.Vacantes
            .Include(v => v.Empresa)
            .OrderByDescending(v => v.FechaPublicacion)
            .ToListAsync();

            return View(vacantes);
        }

        // Get: /Vacante/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vacante = await _context.Vacantes
                .Include(v => v.Empresa)
                .Include(v => v.Postulaciones)
                .ThenInclude(p => p.Estudiante)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (vacante == null) return NotFound();

            return View(vacante);
        }

        //Get: /Vacante/Create
        public IActionResult Create()
        {
            CargarEmpresas();
            return View();
        }


        //POST: /Vacante/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Vacante vacante)
        {
            if (ModelState.IsValid)
            {
                vacante.FechaPublicacion = DateTime.Now;
                _context.Add(vacante);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));

            }

            CargarEmpresas();
            return View(vacante);
        }

        // Get: /Vacante/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var vacante = await _context.Vacantes.FindAsync(id);

            if (vacante == null) return NotFound();

            CargarEmpresas();
            return View(vacante);
        }


        // POST: /Vacante/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Vacante vacante)
        {
            if (id != vacante.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(vacante);
                    await _context.SaveChangesAsync();

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VacanteExiste(vacante.Id)) return NotFound();
                    throw;

                }
                return RedirectToAction(nameof(Index));
            }

            CargarEmpresas();
            return View(vacante);
        }

        //Get: /Vacante/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var vacante = await _context.Vacantes
            .Include(v => v.Empresa)
            .FirstOrDefaultAsync(v => v.Id == id);

            if (vacante == null) return NotFound();

            return View(vacante);
        }

        // POST: /Vacante/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var vacante = await _context.Vacantes.FindAsync(id);
            if (vacante != null)
            {
                _context.Vacantes.Remove(vacante);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        //Metodos privados
        private void CargarEmpresas(int? selectedId = null)
        {
            ViewBag.Empresas = new SelectList(
                _context.Empresas.OrderBy(e => e.NombreEmpresa).ToList(),
                "IdEmpresa",
                "NombreEmpresa",
                selectedId
            );
        }


        private bool VacanteExiste(int id) =>
        _context.Vacantes.Any(e => e.Id == id);
    }
}