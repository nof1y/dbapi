using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Data.Models;

using System.ComponentModel.DataAnnotations;

public class Supply
{
    [Key]
    public Guid Id { get; set; }
    public DateTime Date { get; set; }
    public int Count { get; set; }
    public decimal Price { get; set; }
    
    [ForeignKey(nameof(Supplier))]
    public Guid SupplierId { get; set; }
    public Supplier? Supplier { get; set; }
    
    [ForeignKey(nameof(Medicine))]
    public Guid MedicineId { get; set; }
    public Medicine? Medicine { get; set; }
    
    
}