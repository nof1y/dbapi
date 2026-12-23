using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Data.Models;

using System.ComponentModel.DataAnnotations;

public class Medicine
{
    [Key]
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ActiveIngredient { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity  { get; set; }
    public bool Requires{ get; set; }
    
    [ForeignKey(nameof(Category))]
    public Guid CategoryId { get; set; }
    public Category? Category { get; set; }
}