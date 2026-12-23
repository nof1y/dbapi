namespace Pharmacy.Data.DTO;

public class MedicineDTO
{
    public string Name { get; set; }
    public string ActiveIngredient { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public bool Requires {get; set;}
    public Guid CategoryId { get; set; }
}