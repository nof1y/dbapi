
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharmacy.Api.Interfaces;
using Pharmacy.Data.Data;
using Pharmacy.Data.DTO;
using Pharmacy.Data.Models;

namespace Pharmacy.Api.Services;

public class CategoryService : ICategoryService
{
    private readonly PharmacyDbContext _context;

    public CategoryService(PharmacyDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> GetAll()
    {
        var categories = await _context.Categories.ToListAsync();
        return new OkObjectResult(categories);
    }

    public async Task<IActionResult> GetById(Guid id)
    {
        var category = await _context.Categories.FindAsync(id);

        if (category == null)
        {
            return new NotFoundResult();
        }

        return new OkObjectResult(category);
    }

    public async Task<IActionResult> Create(CategoryDTO category)
    {
        var newCategory = new Category
        {
            Id = Guid.NewGuid(),
            Name = category.Name,
            Description = category.Description
        };

        _context.Categories.Add(newCategory);
        await _context.SaveChangesAsync();

        return new OkObjectResult(newCategory);
    }

    public async Task<IActionResult> Update(Guid id, CategoryDTO category)
    {
        var exCategory = await _context.Categories.FindAsync(id);

        if (exCategory == null)
        {
            return new NotFoundResult();
        }

        exCategory.Name = category.Name;
        exCategory.Description = category.Description;

        await _context.SaveChangesAsync();

        return new OkObjectResult(exCategory);
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var category = await _context.Categories.FindAsync(id);

        if (category == null)
        {
            return new NotFoundResult();
        }

        var hasMed = await _context.Medicines.AnyAsync(m => m.CategoryId == id);

        if (hasMed)
        {
            return new ConflictObjectResult("Нельзя удалить категорию в которой есть лекарства");
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        return new OkObjectResult("Категория удалена");
    }
}
