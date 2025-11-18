namespace Lab13KennyPC.Models.DTOs
{
    public class DetailCreateDto
    {
        public int Products_idProducts { get; set; }
        public int Invoices_idInvoices { get; set; }
        public int Amount { get; set; }
        public float Price { get; set; }
        public float SubTotal { get; set; }
    }

    public class DetailUpdateDto
    {
        public int idDetails { get; set; }
        public int Products_idProducts { get; set; }
        public int Invoices_idInvoices { get; set; }
        public int Amount { get; set; }
        public float Price { get; set; }
        public float SubTotal { get; set; }
    }
}
