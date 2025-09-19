using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductosApp.Data;
using ProductosApp.Models;

namespace ProductosApp.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductosApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/ProductosApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetProductos(
            [FromQuery] int? categoriaId = null,
            [FromQuery] string? buscar = null,
            [FromQuery] bool stockBajo = false,
            [FromQuery] int stockMinimo = 5)
        {
            var query = _context.Productos
                .Where(p => p.Activo)
                .Include(p => p.Categoria)
                .AsQueryable();

            // Filtrar por categoría
            if (categoriaId.HasValue)
            {
                query = query.Where(p => p.CategoriaId == categoriaId.Value);
            }

            // Filtrar por búsqueda
            if (!string.IsNullOrEmpty(buscar))
            {
                query = query.Where(p => p.Nombre.Contains(buscar) ||
                                        (p.Descripcion != null && p.Descripcion.Contains(buscar)));
            }

            // Filtrar por stock bajo
            if (stockBajo)
            {
                query = query.Where(p => p.Stock <= stockMinimo);
            }

            var productos = await query
                .OrderBy(p => p.Nombre)
                .Select(p => new
                {
                    p.Id,
                    p.Nombre,
                    p.Descripcion,
                    p.Precio,
                    p.Stock,
                    p.CategoriaId,
                    CategoriaNombre = p.Categoria!.Nombre,
                    p.FechaCreacion,
                    p.Activo
                })
                .ToListAsync();

            return Ok(productos);
        }

        // GET: api/ProductosApi/5
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetProducto(int id)
        {
            var producto = await _context.Productos
                .Include(p => p.Categoria)
                .Where(p => p.Id == id)
                .Select(p => new
                {
                    p.Id,
                    p.Nombre,
                    p.Descripcion,
                    p.Precio,
                    p.Stock,
                    p.CategoriaId,
                    CategoriaNombre = p.Categoria!.Nombre,
                    p.FechaCreacion,
                    p.Activo
                })
                .FirstOrDefaultAsync();

            if (producto == null)
            {
                return NotFound(new { message = "Producto no encontrado" });
            }

            return Ok(producto);
        }

        // POST: api/ProductosApi
        [HttpPost]
        public async Task<ActionResult<Producto>> PostProducto(Producto producto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verificar que la categoría existe y está activa
            var categoria = await _context.Categorias
                .FirstOrDefaultAsync(c => c.Id == producto.CategoriaId && c.Activo);

            if (categoria == null)
            {
                return BadRequest(new { message = "La categoría especificada no existe o no está activa" });
            }

            try
            {
                producto.FechaCreacion = DateTime.Now;
                producto.Activo = true;

                _context.Productos.Add(producto);
                await _context.SaveChangesAsync();

                // Cargar la categoría para la respuesta
                await _context.Entry(producto)
                    .Reference(p => p.Categoria)
                    .LoadAsync();

                return CreatedAtAction(nameof(GetProducto),
                    new { id = producto.Id }, producto);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error al crear el producto", error = ex.Message });
            }
        }

        // PUT: api/ProductosApi/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProducto(int id, Producto producto)
        {
            if (id != producto.Id)
            {
                return BadRequest(new { message = "ID de producto no coincide" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var productoExistente = await _context.Productos
                .FirstOrDefaultAsync(p => p.Id == id);

            if (productoExistente == null)
            {
                return NotFound(new { message = "Producto no encontrado" });
            }

            // Verificar que la categoría existe y está activa
            var categoria = await _context.Categorias
                .FirstOrDefaultAsync(c => c.Id == producto.CategoriaId && c.Activo);

            if (categoria == null)
            {
                return BadRequest(new { message = "La categoría especificada no existe o no está activa" });
            }

            try
            {
                productoExistente.Nombre = producto.Nombre;
                productoExistente.Descripcion = producto.Descripcion;
                productoExistente.Precio = producto.Precio;
                productoExistente.Stock = producto.Stock;
                productoExistente.CategoriaId = producto.CategoriaId;

                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error al actualizar el producto", error = ex.Message });
            }
        }

        // PATCH: api/ProductosApi/5/stock
        [HttpPatch("{id}/stock")]
        public async Task<IActionResult> ActualizarStock(int id, [FromBody] int nuevoStock)
        {
            if (nuevoStock < 0)
            {
                return BadRequest(new { message = "El stock no puede ser negativo" });
            }

            var producto = await _context.Productos
                .FirstOrDefaultAsync(p => p.Id == id && p.Activo);

            if (producto == null)
            {
                return NotFound(new { message = "Producto no encontrado o no está activo" });
            }

            try
            {
                producto.Stock = nuevoStock;
                await _context.SaveChangesAsync();

                return Ok(new { message = "Stock actualizado correctamente", nuevoStock });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error al actualizar el stock", error = ex.Message });
            }
        }

        // DELETE: api/ProductosApi/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProducto(int id)
        {
            var producto = await _context.Productos
                .FirstOrDefaultAsync(p => p.Id == id);

            if (producto == null)
            {
                return NotFound(new { message = "Producto no encontrado" });
            }

            try
            {
                // Soft delete
                producto.Activo = false;
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error al eliminar el producto", error = ex.Message });
            }
        }

        // GET: api/ProductosApi/stock-bajo
        [HttpGet("stock-bajo")]
        public async Task<ActionResult<IEnumerable<object>>> GetProductosStockBajo([FromQuery] int stockMinimo = 5)
        {
            var productos = await _context.Productos
                .Where(p => p.Stock <= stockMinimo && p.Activo)
                .Include(p => p.Categoria)
                .OrderBy(p => p.Stock)
                .ThenBy(p => p.Nombre)
                .Select(p => new
                {
                    p.Id,
                    p.Nombre,
                    p.Descripcion,
                    p.Precio,
                    p.Stock,
                    p.CategoriaId,
                    CategoriaNombre = p.Categoria!.Nombre,
                    p.FechaCreacion,
                    p.Activo
                })
                .ToListAsync();

            return Ok(productos);
        }

        // POST: api/ProductosApi/corregir-codificacion
        [HttpPost("corregir-codificacion")]
        public async Task<IActionResult> CorregirCodificacion()
        {
            try
            {
                var resultados = new List<object>();

                // Corregir productos
                var productos = await _context.Productos.ToListAsync();
                foreach (var producto in productos)
                {
                    var nombreOriginal = producto.Nombre;
                    var descripcionOriginal = producto.Descripcion;
                    bool cambios = false;

                    // Corregir nombres con problemas de codificación
                    if (producto.Nombre.Contains("SofÃ¡"))
                    {
                        producto.Nombre = producto.Nombre.Replace("SofÃ¡", "Sofá");
                        cambios = true;
                    }
                    if (producto.Nombre.Contains("montaÃ±a"))
                    {
                        producto.Nombre = producto.Nombre.Replace("montaÃ±a", "montaña");
                        cambios = true;
                    }
                    if (producto.Nombre.Contains("fÃºtbol"))
                    {
                        producto.Nombre = producto.Nombre.Replace("fÃºtbol", "fútbol");
                        cambios = true;
                    }

                    // Corregir descripciones
                    if (producto.Descripcion != null)
                    {
                        if (producto.Descripcion.Contains("SofÃ¡"))
                        {
                            producto.Descripcion = producto.Descripcion.Replace("SofÃ¡", "Sofá");
                            cambios = true;
                        }
                        if (producto.Descripcion.Contains("cÃ³modo"))
                        {
                            producto.Descripcion = producto.Descripcion.Replace("cÃ³modo", "cómodo");
                            cambios = true;
                        }
                        if (producto.Descripcion.Contains("montaÃ±a"))
                        {
                            producto.Descripcion = producto.Descripcion.Replace("montaÃ±a", "montaña");
                            cambios = true;
                        }
                        if (producto.Descripcion.Contains("fÃºtbol"))
                        {
                            producto.Descripcion = producto.Descripcion.Replace("fÃºtbol", "fútbol");
                            cambios = true;
                        }
                    }

                    if (cambios)
                    {
                        resultados.Add(new {
                            tipo = "producto",
                            id = producto.Id,
                            nombreAnterior = nombreOriginal,
                            nombreNuevo = producto.Nombre
                        });
                    }
                }

                // Corregir categorías
                var categorias = await _context.Categorias.ToListAsync();
                foreach (var categoria in categorias)
                {
                    var nombreOriginal = categoria.Nombre;
                    bool cambios = false;

                    if (categoria.Nombre.Contains("ElectrÃ³nicos"))
                    {
                        categoria.Nombre = categoria.Nombre.Replace("ElectrÃ³nicos", "Electrónicos");
                        cambios = true;
                    }

                    if (categoria.Descripcion != null && categoria.Descripcion.Contains("electrÃ³nicos"))
                    {
                        categoria.Descripcion = categoria.Descripcion.Replace("electrÃ³nicos", "electrónicos");
                        cambios = true;
                    }
                    if (categoria.Descripcion != null && categoria.Descripcion.Contains("tecnolÃ³gicos"))
                    {
                        categoria.Descripcion = categoria.Descripcion.Replace("tecnolÃ³gicos", "tecnológicos");
                        cambios = true;
                    }

                    if (cambios)
                    {
                        resultados.Add(new {
                            tipo = "categoria",
                            id = categoria.Id,
                            nombreAnterior = nombreOriginal,
                            nombreNuevo = categoria.Nombre
                        });
                    }
                }

                if (resultados.Any())
                {
                    await _context.SaveChangesAsync();
                    return Ok(new {
                        message = "Codificación corregida exitosamente",
                        elementosCorregidos = resultados.Count,
                        detalles = resultados
                    });
                }

                return Ok(new { message = "No se encontraron elementos con problemas de codificación" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error al corregir codificación", error = ex.Message });
            }
        }
    }
}