using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Lab13KennyPC.Models;
using Lab13KennyPC.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Lab13KennyPC.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class InvoicesController : ControllerBase
    {
        private readonly Context _context;

        public InvoicesController(Context context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var invoices = _context.Invoices
                .Include(i => i.Customers)
                .Select(i => new
                {
                    i.idInvoices,
                    i.Customers_idCustomers,
                    i.Date,
                    i.InvoiceNumber,
                    i.Total,
                    Customer = new
                    {
                        i.Customers!.idCustomers,
                        i.Customers.FirstName,
                        i.Customers.LastName,
                        i.Customers.Email
                    }
                })
                .ToList();
            return Ok(invoices);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var invoice = _context.Invoices
                .Include(i => i.Customers)
                .Include(i => i.Details)
                    .ThenInclude(d => d!.Products)
                .Where(i => i.idInvoices == id)
                .Select(i => new
                {
                    i.idInvoices,
                    i.Customers_idCustomers,
                    i.Date,
                    i.InvoiceNumber,
                    i.Total,
                    Customer = new
                    {
                        i.Customers!.idCustomers,
                        i.Customers.FirstName,
                        i.Customers.LastName,
                        i.Customers.Email
                    },
                    Details = i.Details!.Select(d => new
                    {
                        d.idDetails,
                        d.Products_idProducts,
                        d.Amount,
                        d.Price,
                        d.SubTotal,
                        Product = new
                        {
                            d.Products!.idProducts,
                            d.Products.Name,
                            d.Products.Price
                        }
                    })
                })
                .FirstOrDefault();
            
            if (invoice == null)
            {
                return NotFound(new { message = "Factura no encontrada" });
            }
            return Ok(invoice);
        }

        [HttpPost]
        public IActionResult Insert([FromBody] InvoiceCreateDto invoiceDto)
        {
            if (invoiceDto == null)
            {
                return BadRequest(new { message = "Datos inválidos" });
            }

            // Verificar que el cliente existe
            var customerExists = _context.Customers.Any(c => c.idCustomers == invoiceDto.Customers_idCustomers);
            if (!customerExists)
            {
                return BadRequest(new { message = "El cliente especificado no existe" });
            }

            var invoice = new Invoices
            {
                Customers_idCustomers = invoiceDto.Customers_idCustomers,
                Date = invoiceDto.Date,
                InvoiceNumber = invoiceDto.InvoiceNumber,
                Total = invoiceDto.Total
            };

            _context.Invoices.Add(invoice);
            _context.SaveChanges();

            return Ok(new
            {
                message = "Factura creada exitosamente",
                id = invoice.idInvoices,
                data = new
                {
                    invoice.idInvoices,
                    invoice.Customers_idCustomers,
                    invoice.Date,
                    invoice.InvoiceNumber,
                    invoice.Total
                }
            });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] InvoiceUpdateDto invoiceDto)
        {
            if (id != invoiceDto.idInvoices)
            {
                return BadRequest(new { message = "ID no coincide" });
            }

            var existingInvoice = _context.Invoices.Find(id);
            if (existingInvoice == null)
            {
                return NotFound(new { message = "Factura no encontrada" });
            }

            // Verificar que el cliente existe
            var customerExists = _context.Customers.Any(c => c.idCustomers == invoiceDto.Customers_idCustomers);
            if (!customerExists)
            {
                return BadRequest(new { message = "El cliente especificado no existe" });
            }

            existingInvoice.Customers_idCustomers = invoiceDto.Customers_idCustomers;
            existingInvoice.Date = invoiceDto.Date;
            existingInvoice.InvoiceNumber = invoiceDto.InvoiceNumber;
            existingInvoice.Total = invoiceDto.Total;

            _context.SaveChanges();
            
            return Ok(new
            {
                message = "Factura actualizada exitosamente",
                data = new
                {
                    existingInvoice.idInvoices,
                    existingInvoice.Customers_idCustomers,
                    existingInvoice.Date,
                    existingInvoice.InvoiceNumber,
                    existingInvoice.Total
                }
            });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var invoice = _context.Invoices.Find(id);
            if (invoice == null)
            {
                return NotFound(new { message = "Factura no encontrada" });
            }

            _context.Invoices.Remove(invoice);
            _context.SaveChanges();
            return Ok(new { message = "Factura eliminada exitosamente" });
        }

        // GET: Buscar facturas por nombre de cliente (ordenado descendente por nombre del cliente)
        [HttpGet]
        public IActionResult SearchByCustomer([FromQuery] string customerName)
        {
            if (string.IsNullOrEmpty(customerName))
            {
                return BadRequest(new { message = "Debe proporcionar un nombre de cliente" });
            }

            var invoices = _context.Invoices
                .Include(i => i.Customers)
                .Include(i => i.Details)
                .Where(i => i.Customers!.FirstName!.Contains(customerName) || 
                           i.Customers!.LastName!.Contains(customerName))
                .OrderByDescending(i => i.Customers!.FirstName)
                .Select(i => new
                {
                    // Datos de la factura
                    InvoiceId = i.idInvoices,
                    InvoiceNumber = i.InvoiceNumber,
                    Date = i.Date,
                    Total = i.Total,
                    
                    // Datos del cliente
                    Customer = new
                    {
                        CustomerId = i.Customers!.idCustomers,
                        FirstName = i.Customers.FirstName,
                        LastName = i.Customers.LastName,
                        Email = i.Customers.Email,
                        DocumentNumber = i.Customers.DocumentNumber
                    },
                    
                    // Detalles
                    DetailsCount = i.Details!.Count()
                })
                .ToList();

            return Ok(invoices);
        }
    }
}
