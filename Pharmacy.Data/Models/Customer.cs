namespace Pharmacy.Data.Models;

using System.ComponentModel.DataAnnotations;

public class Customer
{
    [Key]
    public Guid  Id { get; set; }
    public string Fname { get; set; }
    public string Name { get; set; }
    public string Mname { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public bool SaleCart { get; set; }
  
}