namespace Pharmacy.Data.Models;


using System.ComponentModel.DataAnnotations;

public class Category
{
    [Key]
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
}