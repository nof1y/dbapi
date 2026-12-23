using Pharmacy.Data.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Pharmacy.Api.Interfaces;

public interface IMedicineService
{
    Task<IActionResult> Create(MedicineDTO medicine);
    Task<IActionResult> GetAll(Guid? categoryId, bool? requires);
    Task<IActionResult> GetById(Guid id);
    Task<IActionResult> Update(Guid id, MedicineDTO medicine);
    Task<IActionResult> Delete(Guid id);
}