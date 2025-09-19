using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProductosApp.Data;
using ProductosApp.Models;

namespace ProductosApp.Controllers
{
    public class ProductosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Productos
        public async Task<IActionResult> Index(int? categoriaId, string? buscar)
        {
            var query = _context.Productos
                .Include(p => p.Categoria)
                .Where(p => p.Activo)
                .AsQueryable();

            if (categoriaId.HasValue)
            {
                query = query.Where(p => p.CategoriaId == categoriaId.Value);
            }

            if (!string.IsNullOrEmpty(buscar))
            {
                query = query.Where(p => p.Nombre.Contains(buscar) ||
                                        (p.Descripcion != null && p.Descripcion.Contains(buscar)));
            }

            var productos = await query.OrderBy(p => p.Nombre).ToListAsync();

            ViewBag.Categorias = new SelectList(
                await _context.Categorias.Where(c => c.Activo).OrderBy(c => c.Nombre).ToListAsync(),
                "Id", "Nombre", categoriaId);
            ViewBag.CategoriaId = categoriaId;
            ViewBag.Buscar = buscar;

            return View(productos);
        }

        // GET: Productos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var producto = await _context.Productos
                .Include(p => p.Categoria)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (producto == null)
            {
                return NotFound();
            }

            return View(producto);
        }

        // GET: Productos/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.CategoriaId = new SelectList(
                await _context.Categorias.Where(c => c.Activo).OrderBy(c => c.Nombre).ToListAsync(),
                "Id", "Nombre");
            return View();
        }

        // POST: Productos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Descripcion,Precio,Stock,CategoriaId")] Producto producto)
        {
            if (ModelState.IsValid)
            {
                // Verificar que la categoría existe y está activa
                var categoria = await _context.Categorias
                    .FirstOrDefaultAsync(c => c.Id == producto.CategoriaId && c.Activo);

                if (categoria == null)
                {
                    ModelState.AddModelError("CategoriaId", "La categoría seleccionada no es válida.");
                }
                else
                {
                    producto.FechaCreacion = DateTime.Now;
                    producto.Activo = true;
                    _context.Add(producto);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Producto creado exitosamente.";
                    return RedirectToAction(nameof(Index));
                }
            }

            ViewBag.CategoriaId = new SelectList(
                await _context.Categorias.Where(c => c.Activo).OrderBy(c => c.Nombre).ToListAsync(),
                "Id", "Nombre", producto.CategoriaId);
            return View(producto);
        }

        // GET: Productos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var producto = await _context.Productos.FindAsync(id);
            if (producto == null)
            {
                return NotFound();
            }

            ViewBag.CategoriaId = new SelectList(
                await _context.Categorias.Where(c => c.Activo).OrderBy(c => c.Nombre).ToListAsync(),
                "Id", "Nombre", producto.CategoriaId);
            return View(producto);
        }

        // POST: Productos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Descripcion,Precio,Stock,CategoriaId,FechaCreacion,Activo")] Producto producto)
        {
            if (id != producto.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                // Verificar que la categoría existe y está activa
                var categoria = await _context.Categorias
                    .FirstOrDefaultAsync(c => c.Id == producto.CategoriaId && c.Activo);

                if (categoria == null)
                {
                    ModelState.AddModelError("CategoriaId", "La categoría seleccionada no es válida.");
                }
                else
                {
                    try
                    {
                        _context.Update(producto);
                        await _context.SaveChangesAsync();
                        TempData["Success"] = "Producto actualizado exitosamente.";
                        return RedirectToAction(nameof(Index));
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!ProductoExists(producto.Id))
                        {
                            return NotFound();
                        }
                        else
                        {
                            throw;
                        }
                    }
                }
            }

            ViewBag.CategoriaId = new SelectList(
                await _context.Categorias.Where(c => c.Activo).OrderBy(c => c.Nombre).ToListAsync(),
                "Id", "Nombre", producto.CategoriaId);
            return View(producto);
        }

        // GET: Productos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var producto = await _context.Productos
                .Include(p => p.Categoria)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (producto == null)
            {
                return NotFound();
            }

            return View(producto);
        }

        // POST: Productos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto != null)
            {
                // Soft delete
                producto.Activo = false;
                _context.Update(producto);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Producto eliminado exitosamente.";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Productos/StockBajo
        public async Task<IActionResult> StockBajo()
        {
            var productos = await _context.Productos
                .Include(p => p.Categoria)
                .Where(p => p.Stock <= 5 && p.Activo)
                .OrderBy(p => p.Stock)
                .ThenBy(p => p.Nombre)
                .ToListAsync();

            return View(productos);
        }

        private bool ProductoExists(int id)
        {
            return _context.Productos.Any(e => e.Id == id);
        }
    }
}