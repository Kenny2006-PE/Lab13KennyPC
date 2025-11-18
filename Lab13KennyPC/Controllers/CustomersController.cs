using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Lab13KennyPC.Models;
using Lab13KennyPC.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Lab13KennyPC.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly Context _context;

        public CustomersController(Context context)
        {
            _context = context;
        }

        // GET: Listar todos los clientes activos
        [HttpGet]
        public IActionResult GetAll()
        {
            var customers = _context.Customers
                .Where(c => c.Active)
                .Select(c => new
                {
                    c.idCustomers,
                    c.FirstName,
                    c.LastName,
                    c.DocumentNumber,
                    c.Email,
                    c.Active
                })
                .ToList();
            return Ok(customers);
        }

        // GET: Obtener cliente por ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var customer = _context.Customers
                .Where(c => c.idCustomers == id && c.Active)
                .Select(c => new
                {
                    c.idCustomers,
                    c.FirstName,
                    c.LastName,
                    c.DocumentNumber,
                    c.Email,
                    c.Active
                })
                .FirstOrDefault();
            
            if (customer == null)
            {
                return NotFound(new { message = "Cliente no encontrado" });
            }
            return Ok(customer);
        }

        // POST: Crear nuevo cliente
        [HttpPost]
        public IActionResult Insert([FromBody] CustomerCreateDto customerDto)
        {
            if (customerDto == null)
            {
                return BadRequest(new { message = "Datos inválidos" });
            }

            var customer = new Customers
            {
                FirstName = customerDto.FirstName,
                LastName = customerDto.LastName,
                DocumentNumber = customerDto.DocumentNumber,
                Email = customerDto.Email,
                Active = true
            };

            _context.Customers.Add(customer);
            _context.SaveChanges();
            
            return Ok(new { 
                message = "Cliente creado exitosamente", 
                id = customer.idCustomers,
                data = new
                {
                    customer.idCustomers,
                    customer.FirstName,
                    customer.LastName,
                    customer.DocumentNumber,
                    customer.Email,
                    customer.Active
                }
            });
        }

        // PUT: Actualizar cliente
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] CustomerUpdateDto customerDto)
        {
            if (id != customerDto.idCustomers)
            {
                return BadRequest(new { message = "ID no coincide" });
            }

            var existingCustomer = _context.Customers
                .FirstOrDefault(c => c.idCustomers == id && c.Active);

            if (existingCustomer == null)
            {
                return NotFound(new { message = "Cliente no encontrado" });
            }

            existingCustomer.FirstName = customerDto.FirstName;
            existingCustomer.LastName = customerDto.LastName;
            existingCustomer.DocumentNumber = customerDto.DocumentNumber;
            existingCustomer.Email = customerDto.Email;

            _context.SaveChanges();
            
            return Ok(new { 
                message = "Cliente actualizado exitosamente",
                data = new
                {
                    existingCustomer.idCustomers,
                    existingCustomer.FirstName,
                    existingCustomer.LastName,
                    existingCustomer.DocumentNumber,
                    existingCustomer.Email,
                    existingCustomer.Active
                }
            });
        }

        // DELETE: Eliminación lógica
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var customer = _context.Customers
                .IgnoreQueryFilters()
                .FirstOrDefault(c => c.idCustomers == id);

            if (customer == null)
            {
                return NotFound(new { message = "Cliente no encontrado" });
            }

            if (!customer.Active)
            {
                return BadRequest(new { message = "El cliente ya está inactivo" });
            }

            customer.Active = false;
            _context.SaveChanges();
            
            return Ok(new { message = "Cliente eliminado (inactivado) exitosamente" });
        }

        // GET: Listar clientes inactivos
        [HttpGet]
        public IActionResult GetInactive()
        {
            var customers = _context.Customers
                .IgnoreQueryFilters()
                .Where(c => !c.Active)
                .Select(c => new
                {
                    c.idCustomers,
                    c.FirstName,
                    c.LastName,
                    c.DocumentNumber,
                    c.Email,
                    c.Active
                })
                .ToList();
            return Ok(customers);
        }

        // PUT: Reactivar cliente
        [HttpPut("{id}")]
        public IActionResult Reactivate(int id)
        {
            var customer = _context.Customers
                .IgnoreQueryFilters()
                .FirstOrDefault(c => c.idCustomers == id);

            if (customer == null)
            {
                return NotFound(new { message = "Cliente no encontrado" });
            }

            if (customer.Active)
            {
                return BadRequest(new { message = "El cliente ya está activo" });
            }

            customer.Active = true;
            _context.SaveChanges();
            
            return Ok(new { 
                message = "Cliente reactivado exitosamente",
                data = new
                {
                    customer.idCustomers,
                    customer.FirstName,
                    customer.LastName,
                    customer.DocumentNumber,
                    customer.Email,
                    customer.Active
                }
            });
        }

        // GET: Buscar clientes por nombre, apellido o email (ordenado descendente por apellido)
        [HttpGet]
        public IActionResult Search([FromQuery] string? firstName, [FromQuery] string? lastName, [FromQuery] string? email)
        {
            var query = _context.Customers
                .Where(c => c.Active)
                .AsQueryable();

            if (!string.IsNullOrEmpty(firstName))
            {
                query = query.Where(c => c.FirstName!.Contains(firstName));
            }

            if (!string.IsNullOrEmpty(lastName))
            {
                query = query.Where(c => c.LastName!.Contains(lastName));
            }

            if (!string.IsNullOrEmpty(email))
            {
                query = query.Where(c => c.Email!.Contains(email));
            }

            var customers = query
                .OrderByDescending(c => c.LastName)
                .Select(c => new
                {
                    c.idCustomers,
                    c.FirstName,
                    c.LastName,
                    c.DocumentNumber,
                    c.Email,
                    c.Active
                })
                .ToList();

            return Ok(customers);
        }
    }
}
