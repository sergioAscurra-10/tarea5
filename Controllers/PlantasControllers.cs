// En Controllers/PlantasController.cs
using BotanicaPeru.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BotanicaPeru.Controllers
{
    public class PlantasController : Controller
    {
        // Esta variable privada guardará la conexión a la base de datos.
        private readonly ApplicationDbContext _context;

        // El constructor recibe el DbContext a través de Inyección de Dependencias.
        // ¡ASP.NET Core se encarga de esto por nosotros!
        public PlantasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- Acción para mostrar la LISTA de todas las plantas ---
        // Se ejecutará cuando vayas a la URL: /Plantas
        public async Task<IActionResult> Index()
        {
            // Usa el DbContext para pedir todas las plantas de la tabla.
            // .ToListAsync() ejecuta la consulta a la base de datos de forma asíncrona.
            var todasLasPlantas = await _context.Plantas.ToListAsync();
            
            // Pasa la lista de plantas a la vista para que las muestre.
            return View(todasLasPlantas);
        }

        // --- Acción para mostrar los DETALLES de UNA planta ---
        // Se ejecutará cuando vayas a una URL como: /Plantas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            // Comprobación de seguridad: si no nos dan un ID, es un error.
            if (id == null)
            {
                return NotFound(); // Muestra una página de error 404.
            }

            // Busca en la base de datos UNA SOLA planta cuyo Id coincida con el que nos pasaron.
            var planta = await _context.Plantas
                .FirstOrDefaultAsync(p => p.Id == id);

            // Si no se encontró ninguna planta con ese ID, también es un error.
            if (planta == null)
            {
                return NotFound();
            }

            // Pasa el objeto de la planta encontrada a la vista de detalles.
            return View(planta);
        }
    }
}