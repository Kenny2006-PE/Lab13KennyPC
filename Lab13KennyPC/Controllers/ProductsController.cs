using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Lab13KennyPC.Models;
using Lab13KennyPC.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Lab13KennyPC.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly Context _context;

        public ProductsController(Context context)
        {
            _context = context;
        }

        // GET: Listar todos los productos activos
        [HttpGet]
        public IActionResult GetAll()
        {
            var products = _context.Products
                .Where(p => p.Active)
                .Select(p => new
                {
                    p.idProducts,
                    p.Name,
                    p.Price,
                    p.Active
                })
                .ToList();
            return Ok(products);
        }

        // GET: Obtener producto por ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var product = _context.Products
                .Where(p => p.idProducts == id && p.Active)
                .Select(p => new
                {
                    p.idProducts,
                    p.Name,
                    p.Price,
                    p.Active
                })
                .FirstOrDefault();
            
            if (product == null)
            {
                return NotFound(new { message = "Producto no encontrado" });
            }
            return Ok(product);
        }

        // POST: Crear nuevo producto
        [HttpPost]
        public IActionResult Insert([FromBody] ProductCreateDto productDto)
        {
            if (productDto == null)
            {
                return BadRequest(new { message = "Datos inválidos" });
            }

            var product = new Products
            {
                Name = productDto.Name,
                Price = productDto.Price,
                Active = true
            };

            _context.Products.Add(product);
            _context.SaveChanges();
            
            return Ok(new { 
                message = "Producto creado exitosamente", 
                id = product.idProducts,
                data = new
                {
                    product.idProducts,
                    product.Name,
                    product.Price,
                    product.Active
                }
            });
        }

        // PUT: Actualizar producto
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] ProductUpdateDto productDto)
        {
            if (id != productDto.idProducts)
            {
                return BadRequest(new { message = "ID no coincide" });
            }

            var existingProduct = _context.Products
                .FirstOrDefault(p => p.idProducts == id && p.Active);

            if (existingProduct == null)
            {
                return NotFound(new { message = "Producto no encontrado" });
            }

            existingProduct.Name = productDto.Name;
            existingProduct.Price = productDto.Price;

            _context.SaveChanges();
            
            return Ok(new { 
                message = "Producto actualizado exitosamente",
                data = new
                {
                    existingProduct.idProducts,
                    existingProduct.Name,
                    existingProduct.Price,
                    existingProduct.Active
                }
            });
        }

        // DELETE: Eliminación lógica
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var product = _context.Products
                .IgnoreQueryFilters()
                .FirstOrDefault(p => p.idProducts == id);

            if (product == null)
            {
                return NotFound(new { message = "Producto no encontrado" });
            }

            if (!product.Active)
            {
                return BadRequest(new { message = "El producto ya está inactivo" });
            }

            product.Active = false;
            _context.SaveChanges();
            
            return Ok(new { message = "Producto eliminado (inactivado) exitosamente" });
        }

        // GET: Listar productos inactivos
        [HttpGet]
        public IActionResult GetInactive()
        {
            var products = _context.Products
                .IgnoreQueryFilters()
                .Where(p => !p.Active)
                .Select(p => new
                {
                    p.idProducts,
                    p.Name,
                    p.Price,
                    p.Active
                })
                .ToList();
            return Ok(products);
        }

        // PUT: Reactivar producto
        [HttpPut("{id}")]
        public IActionResult Reactivate(int id)
        {
            var product = _context.Products
                .IgnoreQueryFilters()
                .FirstOrDefault(p => p.idProducts == id);

            if (product == null)
            {
                return NotFound(new { message = "Producto no encontrado" });
            }

            if (product.Active)
            {
                return BadRequest(new { message = "El producto ya está activo" });
            }

            product.Active = true;
            _context.SaveChanges();
            
            return Ok(new { 
                message = "Producto reactivado exitosamente",
                data = new
                {
                    product.idProducts,
                    product.Name,
                    product.Price,
                    product.Active
                }
            });
        }
    }
}
