using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab13KennyPC.Models
{
    public class Details
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int idDetails { get; set; }

        // Llave foránea hacia Products
        public int Products_idProducts { get; set; }

        // Llave foránea hacia Invoices
        public int Invoices_idInvoices { get; set; }

        public int Amount { get; set; }

        public float Price { get; set; }

        public float SubTotal { get; set; }

        // Relación con Products (Muchos detalles pertenecen a un producto)
        [ForeignKey("Products_idProducts")]
        public Products? Products { get; set; }

        // Relación con Invoices (Muchos detalles pertenecen a una factura)
        [ForeignKey("Invoices_idInvoices")]
        public Invoices? Invoices { get; set; }
    }
}
