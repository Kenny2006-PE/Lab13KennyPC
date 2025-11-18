using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab13KennyPC.Models
{
    public class Invoices
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int idInvoices { get; set; }

        // Llave foránea hacia Customers
        public int Customers_idCustomers { get; set; }

        public DateTime Date { get; set; }

        [MaxLength(45)]
        public string? InvoiceNumber { get; set; }

        public float Total { get; set; }

        // Relación con Customers (Muchas facturas pertenecen a un cliente)
        [ForeignKey("Customers_idCustomers")]
        public Customers? Customers { get; set; }

        // Relación con Details (Una factura puede tener muchos detalles)
        public ICollection<Details>? Details { get; set; }
    }
}
