using Pharmacy.Data.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Pharmacy.Api.Interfaces;

public interface ISupplierService
{
    Task<IActionResult> Create(SupplierDTO supplier);
    Task<IActionResult> GetAll();
    Task<IActionResult> GetById(Guid id);
    Task<IActionResult> Update(Guid id, SupplierDTO supplier);
    Task<IActionResult> Delete(Guid id);
}