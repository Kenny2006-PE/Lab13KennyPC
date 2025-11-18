using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab13KennyPC.Models
{
    public class Customers
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int idCustomers { get; set; }

        [MaxLength(45)]
        public string? FirstName { get; set; }

        [MaxLength(45)]
        public string? LastName { get; set; }

        [MaxLength(45)]
        public string? DocumentNumber { get; set; }

        [MaxLength(100)]
        public string? Email { get; set; }

        // Campo para eliminación lógica
        public bool Active { get; set; } = true;

        // Relación con Invoices (Un cliente puede tener muchas facturas)
        public ICollection<Invoices>? Invoices { get; set; }
    }
}
