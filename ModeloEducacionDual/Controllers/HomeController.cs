using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ModeloEducacionDual.Data;
using ModeloEducacionDual.Models;

namespace ModeloEducacionDual.Controllers;
  
[Authorize]
public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var viewModel = new DashboardViewModel
        {
            // Métricas principales
            TotalEmpresas = await _context.Empresas.CountAsync(),
            TotalVacantesActivas = await _context.Vacantes.CountAsync(v => v.Activa),
            TotalEstudiantes = await _context.Estudiantes.CountAsync(),
            TotalPostulaciones = await _context.Postulaciones.CountAsync(),

            // Postulaciones por estado
            PostulacionesPendientes = await _context.Postulaciones
                .CountAsync(p => p.Estado == EstadoPostulacion.Pendiente),
            PostulacionesAceptadas = await _context.Postulaciones
                .CountAsync(p => p.Estado == EstadoPostulacion.Aceptada),
            PostulacionesRechazadas = await _context.Postulaciones
                .CountAsync(p => p.Estado == EstadoPostulacion.Rechazada),

            // Vacantes recientes (5 más recientes activas)
            VacantesRecientes = await _context.Vacantes
                .Where(v => v.Activa)
                .Include(v => v.Empresa)
                .OrderByDescending(v => v.FechaPublicacion)
                .Take(5)
                .ToListAsync(),

            // Postulaciones recientes (5 más recientes)
            PostulacionesRecientes = await _context.Postulaciones
                .Include(p => p.Estudiante)
                .Include(p => p.Vacante)
                .OrderByDescending(p => p.FechaPostulacion)
                .Take(5)
                .ToListAsync(),

            // Empresas destacadas (ordenadas por cantidad de vacantes activas)
            EmpresasDestacadas = await _context.Empresas
                .Include(e => e.Vacantes)
                .OrderByDescending(e => e.Vacantes.Count(v => v.Activa))
                .Take(5)
                .ToListAsync()
        };

        return View(viewModel);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
