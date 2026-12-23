
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharmacy.Api.Interfaces;
using Pharmacy.Data.Data;
using Pharmacy.Data.DTO;
using Pharmacy.Data.Models;

namespace Pharmacy.Api.Services;

public class SupplierService : ISupplierService
{
    private readonly PharmacyDbContext _context;

    public SupplierService(PharmacyDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> GetAll()
    {
        var suppliers = await _context.Suppliers.ToListAsync();
        return new OkObjectResult(suppliers);
    }

    public async Task<IActionResult> GetById(Guid id)
    {
        var supplier = await _context.Suppliers.FindAsync(id);

        if (supplier == null)
        {
            return new NotFoundResult();
        }

        return new OkObjectResult(supplier);
    }

    public async Task<IActionResult> Create(SupplierDTO supplier)
    {
        var newSupplier = new Supplier
        {
            Id = Guid.NewGuid(),
            Name = supplier.Name,
            INN = supplier.INN,
            Phone = supplier.Phone,
            Email = supplier.Email
        };

        _context.Suppliers.Add(newSupplier);
        await _context.SaveChangesAsync();

        return new OkObjectResult(newSupplier);
    }

    public async Task<IActionResult> Update(Guid id, SupplierDTO supplier)
    {
        var exSupplier = await _context.Suppliers.FindAsync(id);

        if (exSupplier == null)
        {
            return new NotFoundResult();
        }

        exSupplier.Name = supplier.Name;
        exSupplier.INN = supplier.INN;
        exSupplier.Phone = supplier.Phone;
        exSupplier.Email = supplier.Email;

        await _context.SaveChangesAsync();

        return new OkObjectResult(exSupplier);
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var supplier = await _context.Suppliers.FindAsync(id);

        if (supplier == null)
        {
            return new NotFoundResult();
        }

        var hasSup = await _context.Supplies.AnyAsync(s => s.SupplierId == id);

        if (hasSup)
        {
            return new ConflictObjectResult("Нельзя удалить поставщикаv у которого есть поставки");
        }

        _context.Suppliers.Remove(supplier);
        await _context.SaveChangesAsync();

        return new OkObjectResult("Поставщик удалён");
    }
}
