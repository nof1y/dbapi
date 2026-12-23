namespace Pharmacy.Data.Data;

using Microsoft.EntityFrameworkCore;
using Pharmacy.Data.Models;

public class PharmacyDbContext : DbContext
{
    public PharmacyDbContext() 
    {
    }

    public PharmacyDbContext(DbContextOptions<PharmacyDbContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=PharmacyDb;Username=postgres;Password=12345");
        }
    }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Medicine> Medicines { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Supply> Supplies { get; set; }
    public DbSet<Prescription> Prescriptions { get; set; }
    public DbSet<Sale> Sales { get; set; }
    public DbSet<SaleItem> SaleItems { get; set; }
}