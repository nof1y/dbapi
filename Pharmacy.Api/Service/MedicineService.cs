using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharmacy.Api.Interfaces;
using Pharmacy.Data.Data;
using Pharmacy.Data.DTO;
using Pharmacy.Data.Models;

namespace Pharmacy.Api.Services;

public class MedicineService : IMedicineService
{
    private readonly PharmacyDbContext _context;

    public MedicineService(PharmacyDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> GetAll(Guid? categoryId, bool? requires)
    {
        var medicines = _context.Medicines.AsQueryable();

        if (categoryId.HasValue)
        {
            medicines = medicines.Where(m => m.CategoryId == categoryId.Value);
        }

        if (requires.HasValue)
        {
            medicines = medicines.Where(m => m.Requires == requires.Value);
        }

        return new OkObjectResult(await medicines.ToListAsync());
    }

    public async Task<IActionResult> GetById(Guid id)
    {
        var medicine = await _context.Medicines.FindAsync(id);

        if (medicine == null)
        {
            return new NotFoundResult();
        }

        return new OkObjectResult(medicine);
    }

    public async Task<IActionResult> Create(MedicineDTO medicine)
    {
        var category = await _context.Categories.FindAsync(medicine.CategoryId);

        if (category == null)
        {
            return new BadRequestObjectResult("Указанная категория не сущ");
        }

        if (medicine.Price < 0 || medicine.StockQuantity < 0)
        {
            return new BadRequestObjectResult("Цена и количество не могут быть отриц");
        }

        var newMedicine = new Medicine
        {
            Id = Guid.NewGuid(),
            Name = medicine.Name,
            ActiveIngredient = medicine.ActiveIngredient,
            Price = medicine.Price,
            StockQuantity = medicine.StockQuantity,
            Requires = medicine.Requires,
            CategoryId = medicine.CategoryId
        };

        _context.Medicines.Add(newMedicine);
        await _context.SaveChangesAsync();

        return new OkObjectResult(newMedicine);
    }

    public async Task<IActionResult> Update(Guid id, MedicineDTO medicine)
    {
        var exMedicine = await _context.Medicines.FindAsync(id);

        if (exMedicine == null)
        {
            return new NotFoundResult();
        }

        var category = await _context.Categories.FindAsync(medicine.CategoryId);

        if (category == null)
        {
            return new BadRequestObjectResult("Указанная категория не существует");
        }

        if (medicine.Price < 0 || medicine.StockQuantity < 0)
        {
            return new BadRequestObjectResult("Цена и количество не могут быть отрицательными");
        }

        exMedicine.Name = medicine.Name;
        exMedicine.ActiveIngredient = medicine.ActiveIngredient;
        exMedicine.Price = medicine.Price;
        exMedicine.StockQuantity = medicine.StockQuantity;
        exMedicine.Requires = medicine.Requires;
        exMedicine.CategoryId = medicine.CategoryId;

        await _context.SaveChangesAsync();

        return new OkObjectResult(exMedicine);
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var medicine = await _context.Medicines.FindAsync(id);

        if (medicine == null)
        {
            return new NotFoundResult();
        }

        var hasSal = await _context.SaleItems.AnyAsync(s => s.MedicineId == id);
        var hasSup = await _context.Supplies.AnyAsync(s => s.MedicineId == id);
        var hasPresc = await _context.Prescriptions.AnyAsync(p => p.MedicineId == id);

        if (hasSal || hasSup || hasPresc)
        {
            return new ConflictObjectResult("Нельзя удалить лекарство которое используется в других ");
        }

        _context.Medicines.Remove(medicine);
        await _context.SaveChangesAsync();

        return new OkObjectResult("Лекарство удалено");
    }
}
