namespace Pharmacy.Data.Models;

using System.ComponentModel.DataAnnotations;

public class Supplier
{
    [Key]
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string INN { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
}