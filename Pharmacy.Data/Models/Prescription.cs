using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Data.Models;

using System.ComponentModel.DataAnnotations;

public class Prescription
{
    [Key]
    public Guid Id { get; set; }
    public string FName { get; set; }
    public string Name { get; set; }
    public string MName { get; set; }
    public DateTime Date { get; set; }
    
    [ForeignKey(nameof(Customer))]
    public Guid CustomerId { get; set; }
    public Customer? Customer { get; set; }
    
    [ForeignKey(nameof(Medicine))]
    public Guid MedicineId { get; set; }
    public  Medicine? Medicine { get; set; }
    
}