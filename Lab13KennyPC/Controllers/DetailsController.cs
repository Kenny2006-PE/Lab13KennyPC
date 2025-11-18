using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Lab13KennyPC.Models;
using Lab13KennyPC.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Lab13KennyPC.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class DetailsController : ControllerBase
    {
        private readonly Context _context;

        public DetailsController(Context context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var details = _context.Details
                .Include(d => d.Products)
                .Include(d => d.Invoices)
                .Select(d => new
                {
                    d.idDetails,
                    d.Products_idProducts,
                    d.Invoices_idInvoices,
                    d.Amount,
                    d.Price,
                    d.SubTotal,
                    Product = new
                    {
                        d.Products!.idProducts,
                        d.Products.Name,
                        d.Products.Price
                    },
                    Invoice = new
                    {
                        d.Invoices!.idInvoices,
                        d.Invoices.InvoiceNumber,
                        d.Invoices.Date
                    }
                })
                .ToList();
            return Ok(details);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var detail = _context.Details
                .Include(d => d.Products)
                .Include(d => d.Invoices)
                .Where(d => d.idDetails == id)
                .Select(d => new
                {
                    d.idDetails,
                    d.Products_idProducts,
                    d.Invoices_idInvoices,
                    d.Amount,
                    d.Price,
                    d.SubTotal,
                    Product = new
                    {
                        d.Products!.idProducts,
                        d.Products.Name,
                        d.Products.Price
                    },
                    Invoice = new
                    {
                        d.Invoices!.idInvoices,
                        d.Invoices.InvoiceNumber,
                        d.Invoices.Date
                    }
                })
                .FirstOrDefault();
            
            if (detail == null)
            {
                return NotFound(new { message = "Detalle no encontrado" });
            }
            return Ok(detail);
        }

        [HttpPost]
        public IActionResult Insert([FromBody] DetailCreateDto detailDto)
        {
            if (detailDto == null)
            {
                return BadRequest(new { message = "Datos inválidos" });
            }

            // Verificar que el producto existe
            var productExists = _context.Products.Any(p => p.idProducts == detailDto.Products_idProducts);
            if (!productExists)
            {
                return BadRequest(new { message = "El producto especificado no existe" });
            }

            // Verificar que la factura existe
            var invoiceExists = _context.Invoices.Any(i => i.idInvoices == detailDto.Invoices_idInvoices);
            if (!invoiceExists)
            {
                return BadRequest(new { message = "La factura especificada no existe" });
            }

            var detail = new Details
            {
                Products_idProducts = detailDto.Products_idProducts,
                Invoices_idInvoices = detailDto.Invoices_idInvoices,
                Amount = detailDto.Amount,
                Price = detailDto.Price,
                SubTotal = detailDto.SubTotal
            };

            _context.Details.Add(detail);
            _context.SaveChanges();

            return Ok(new
            {
                message = "Detalle creado exitosamente",
                id = detail.idDetails,
                data = new
                {
                    detail.idDetails,
                    detail.Products_idProducts,
                    detail.Invoices_idInvoices,
                    detail.Amount,
                    detail.Price,
                    detail.SubTotal
                }
            });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] DetailUpdateDto detailDto)
        {
            if (id != detailDto.idDetails)
            {
                return BadRequest(new { message = "ID no coincide" });
            }

            var existingDetail = _context.Details.Find(id);
            if (existingDetail == null)
            {
                return NotFound(new { message = "Detalle no encontrado" });
            }

            // Verificar que el producto existe
            var productExists = _context.Products.Any(p => p.idProducts == detailDto.Products_idProducts);
            if (!productExists)
            {
                return BadRequest(new { message = "El producto especificado no existe" });
            }

            // Verificar que la factura existe
            var invoiceExists = _context.Invoices.Any(i => i.idInvoices == detailDto.Invoices_idInvoices);
            if (!invoiceExists)
            {
                return BadRequest(new { message = "La factura especificada no existe" });
            }

            existingDetail.Products_idProducts = detailDto.Products_idProducts;
            existingDetail.Invoices_idInvoices = detailDto.Invoices_idInvoices;
            existingDetail.Amount = detailDto.Amount;
            existingDetail.Price = detailDto.Price;
            existingDetail.SubTotal = detailDto.SubTotal;

            _context.SaveChanges();
            
            return Ok(new
            {
                message = "Detalle actualizado exitosamente",
                data = new
                {
                    existingDetail.idDetails,
                    existingDetail.Products_idProducts,
                    existingDetail.Invoices_idInvoices,
                    existingDetail.Amount,
                    existingDetail.Price,
                    existingDetail.SubTotal
                }
            });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var detail = _context.Details.Find(id);
            if (detail == null)
            {
                return NotFound(new { message = "Detalle no encontrado" });
            }

            _context.Details.Remove(detail);
            _context.SaveChanges();
            return Ok(new { message = "Detalle eliminado exitosamente" });
        }

        // GET: Buscar detalles por número de factura (ordenado por nombre de cliente, número de factura)
        [HttpGet]
        public IActionResult SearchByInvoiceNumber([FromQuery] string invoiceNumber)
        {
            if (string.IsNullOrEmpty(invoiceNumber))
            {
                return BadRequest(new { message = "Debe proporcionar un número de factura" });
            }

            var details = _context.Details
                .Include(d => d.Invoices)
                    .ThenInclude(i => i!.Customers)
                .Include(d => d.Products)
                .Where(d => d.Invoices!.InvoiceNumber!.Contains(invoiceNumber))
                .OrderBy(d => d.Invoices!.Customers!.FirstName)
                .ThenBy(d => d.Invoices!.InvoiceNumber)
                .Select(d => new
                {
                    // Datos del detalle
                    DetailId = d.idDetails,
                    Amount = d.Amount,
                    Price = d.Price,
                    SubTotal = d.SubTotal,
                    
                    // Datos de la factura
                    Invoice = new
                    {
                        InvoiceId = d.Invoices!.idInvoices,
                        InvoiceNumber = d.Invoices.InvoiceNumber,
                        Date = d.Invoices.Date,
                        Total = d.Invoices.Total
                    },
                    
                    // Datos del cliente
                    Customer = new
                    {
                        CustomerId = d.Invoices.Customers!.idCustomers,
                        FirstName = d.Invoices.Customers.FirstName,
                        LastName = d.Invoices.Customers.LastName,
                        Email = d.Invoices.Customers.Email,
                        DocumentNumber = d.Invoices.Customers.DocumentNumber
                    },
                    
                    // Datos del producto
                    Product = new
                    {
                        ProductId = d.Products!.idProducts,
                        Name = d.Products.Name,
                        Price = d.Products.Price
                    }
                })
                .ToList();

            return Ok(details);
        }

        // GET: Buscar detalles por rango de fechas (ordenado por fecha y luego por producto)
        [HttpGet]
        public IActionResult SearchByDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            if (startDate == default || endDate == default)
            {
                return BadRequest(new { message = "Debe proporcionar fecha de inicio y fin" });
            }

            if (startDate > endDate)
            {
                return BadRequest(new { message = "La fecha de inicio debe ser menor a la fecha de fin" });
            }

            var details = _context.Details
                .Include(d => d.Invoices)
                    .ThenInclude(i => i!.Customers)
                .Include(d => d.Products)
                .Where(d => d.Invoices!.Date >= startDate && d.Invoices.Date <= endDate)
                .OrderBy(d => d.Invoices!.Date)
                .ThenBy(d => d.Products!.Name)
                .Select(d => new
                {
                    // Datos del detalle
                    DetailId = d.idDetails,
                    Amount = d.Amount,
                    Price = d.Price,
                    SubTotal = d.SubTotal,
                    
                    // Datos de la factura
                    Invoice = new
                    {
                        InvoiceId = d.Invoices!.idInvoices,
                        InvoiceNumber = d.Invoices.InvoiceNumber,
                        Date = d.Invoices.Date,
                        Total = d.Invoices.Total
                    },
                    
                    // Datos del producto
                    Product = new
                    {
                        ProductId = d.Products!.idProducts,
                        Name = d.Products.Name,
                        Price = d.Products.Price
                    },
                    
                    // Datos del cliente
                    Customer = new
                    {
                        CustomerId = d.Invoices.Customers!.idCustomers,
                        FirstName = d.Invoices.Customers.FirstName,
                        LastName = d.Invoices.Customers.LastName
                    }
                })
                .ToList();

            return Ok(details);
        }
    }
}
