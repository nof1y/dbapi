using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Data.Models;

public class Sale
{
    public Guid Id { get; set; }
    public DateTime Date { get; set; }
    public decimal Price { get; set; }
    public string PaymentMethod { get; set; }
    
    [ForeignKey(nameof(Customer))]
    public Guid CustomerId { get; set; }
    public Customer Customer { get; set; }
    
}