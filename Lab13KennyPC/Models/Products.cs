using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab13KennyPC.Models
{
    public class Products
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int idProducts { get; set; }

        [MaxLength(45)]
        public string? Name { get; set; }

        public float Price { get; set; }

        // Campo para eliminación lógica
        public bool Active { get; set; } = true;

        // Relación con Details (Un producto puede estar en muchos detalles)
        public ICollection<Details>? Details { get; set; }
    }
}
