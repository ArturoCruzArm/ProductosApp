using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductosApp.Data;
using ProductosApp.Models;

namespace ProductosApp.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CategoriasApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/CategoriasApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Categoria>>> GetCategorias()
        {
            var categorias = await _context.Categorias
                .Where(c => c.Activo)
                .OrderBy(c => c.Nombre)
                .ToListAsync();

            return Ok(categorias);
        }

        // GET: api/CategoriasApi/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Categoria>> GetCategoria(int id)
        {
            var categoria = await _context.Categorias
                .FirstOrDefaultAsync(c => c.Id == id);

            if (categoria == null)
            {
                return NotFound(new { message = "Categoría no encontrada" });
            }

            return Ok(categoria);
        }

        // GET: api/CategoriasApi/5/productos
        [HttpGet("{id}/productos")]
        public async Task<ActionResult<IEnumerable<Producto>>> GetProductosPorCategoria(int id)
        {
            var categoria = await _context.Categorias
                .FirstOrDefaultAsync(c => c.Id == id && c.Activo);

            if (categoria == null)
            {
                return NotFound(new { message = "Categoría no encontrada" });
            }

            var productos = await _context.Productos
                .Where(p => p.CategoriaId == id && p.Activo)
                .Include(p => p.Categoria)
                .OrderBy(p => p.Nombre)
                .ToListAsync();

            return Ok(productos);
        }

        // POST: api/CategoriasApi
        [HttpPost]
        public async Task<ActionResult<Categoria>> PostCategoria(Categoria categoria)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                categoria.Activo = true;
                _context.Categorias.Add(categoria);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetCategoria),
                    new { id = categoria.Id }, categoria);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error al crear la categoría", error = ex.Message });
            }
        }

        // PUT: api/CategoriasApi/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCategoria(int id, Categoria categoria)
        {
            if (id != categoria.Id)
            {
                return BadRequest(new { message = "ID de categoría no coincide" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var categoriaExistente = await _context.Categorias
                .FirstOrDefaultAsync(c => c.Id == id);

            if (categoriaExistente == null)
            {
                return NotFound(new { message = "Categoría no encontrada" });
            }

            try
            {
                categoriaExistente.Nombre = categoria.Nombre;
                categoriaExistente.Descripcion = categoria.Descripcion;

                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error al actualizar la categoría", error = ex.Message });
            }
        }

        // DELETE: api/CategoriasApi/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategoria(int id)
        {
            var categoria = await _context.Categorias
                .FirstOrDefaultAsync(c => c.Id == id);

            if (categoria == null)
            {
                return NotFound(new { message = "Categoría no encontrada" });
            }

            // Verificar si hay productos asociados
            var tieneProductos = await _context.Productos
                .AnyAsync(p => p.CategoriaId == id && p.Activo);

            if (tieneProductos)
            {
                return BadRequest(new { message = "No se puede eliminar la categoría porque tiene productos asociados" });
            }

            try
            {
                // Soft delete
                categoria.Activo = false;
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error al eliminar la categoría", error = ex.Message });
            }
        }
    }
}