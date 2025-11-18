using Microsoft.EntityFrameworkCore;

namespace Lab13KennyPC.Models
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options)
        {
        }

        public DbSet<Customers> Customers { get; set; }
        public DbSet<Products> Products { get; set; }
        public DbSet<Invoices> Invoices { get; set; }
        public DbSet<Details> Details { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relación Customers -> Invoices (1:N)
            modelBuilder.Entity<Invoices>()
                .HasOne(i => i.Customers)
                .WithMany(c => c.Invoices)
                .HasForeignKey(i => i.Customers_idCustomers)
                .OnDelete(DeleteBehavior.Cascade);

            // Relación Invoices -> Details (1:N)
            modelBuilder.Entity<Details>()
                .HasOne(d => d.Invoices)
                .WithMany(i => i.Details)
                .HasForeignKey(d => d.Invoices_idInvoices)
                .OnDelete(DeleteBehavior.Cascade);

            // Relación Products -> Details (1:N)
            modelBuilder.Entity<Details>()
                .HasOne(d => d.Products)
                .WithMany(p => p.Details)
                .HasForeignKey(d => d.Products_idProducts)
                .OnDelete(DeleteBehavior.Cascade);

            // Filtros globales para eliminación lógica
            modelBuilder.Entity<Customers>()
                .HasQueryFilter(c => c.Active);

            modelBuilder.Entity<Products>()
                .HasQueryFilter(p => p.Active);
        }
    }
}
