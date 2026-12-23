using Pharmacy.Data.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Pharmacy.Api.Interfaces;

public interface ICategoryService
{
    Task<IActionResult> Create(CategoryDTO category);
    Task<IActionResult> GetAll();
    Task<IActionResult> GetById(Guid id);
    Task<IActionResult> Update(Guid id, CategoryDTO category);
    Task<IActionResult> Delete(Guid id);
}