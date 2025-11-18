namespace Lab13KennyPC.Models.DTOs
{
    public class InvoiceCreateDto
    {
        public int Customers_idCustomers { get; set; }
        public DateTime Date { get; set; }
        public string? InvoiceNumber { get; set; }
        public float Total { get; set; }
    }

    public class InvoiceUpdateDto
    {
        public int idInvoices { get; set; }
        public int Customers_idCustomers { get; set; }
        public DateTime Date { get; set; }
        public string? InvoiceNumber { get; set; }
        public float Total { get; set; }
    }
}
