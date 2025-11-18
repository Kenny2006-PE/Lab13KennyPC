namespace Lab13KennyPC.Models.DTOs
{
    public class ProductCreateDto
    {
        public string? Name { get; set; }
        public float Price { get; set; }
    }

    public class ProductUpdateDto
    {
        public int idProducts { get; set; }
        public string? Name { get; set; }
        public float Price { get; set; }
    }
}
