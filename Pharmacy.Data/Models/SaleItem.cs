using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Data.Models;

public class SaleItem
{
    [Key]
    public Guid Id { get; set; }

    public int Quantity { get; set; }

    public decimal Price { get; set; }

    
    [ForeignKey(nameof(Sale))]
    
    public Guid SaleId { get; set; }
    
    public Sale? Sale { get; set; }

   

    [ForeignKey(nameof(Medicine))]
    public Guid MedicineId { get; set; }
    public Medicine? Medicine { get; set; }

  

    [ForeignKey(nameof(Prescription))]
    public Guid ? PrescriptionId { get; set; }
    public Prescription? Prescription { get; set; }
}