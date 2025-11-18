namespace Lab13KennyPC.Models.DTOs
{
    public class CustomerCreateDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? DocumentNumber { get; set; }
        public string? Email { get; set; }
    }

    public class CustomerUpdateDto
    {
        public int idCustomers { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? DocumentNumber { get; set; }
        public string? Email { get; set; }
    }
}
