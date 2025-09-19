using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductosApp.Data;
using ProductosApp.Models;
using System.Diagnostics;

namespace ProductosApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var stats = new
            {
                TotalProductos = await _context.Productos.CountAsync(p => p.Activo),
                TotalCategorias = await _context.Categorias.CountAsync(c => c.Activo),
                ProductosStockBajo = await _context.Productos.CountAsync(p => p.Stock <= 5 && p.Activo),
                ValorInventario = await _context.Productos
                    .Where(p => p.Activo)
                    .SumAsync(p => p.Precio * p.Stock)
            };

            ViewBag.Stats = stats;

            var productosRecientes = await _context.Productos
                .Include(p => p.Categoria)
                .Where(p => p.Activo)
                .OrderByDescending(p => p.FechaCreacion)
                .Take(5)
                .ToListAsync();

            return View(productosRecientes);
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
}