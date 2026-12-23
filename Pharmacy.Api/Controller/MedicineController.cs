using Microsoft.AspNetCore.Mvc;
using Pharmacy.Api.Interfaces;
using Pharmacy.Data.DTO;

namespace Pharmacy.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MedicineController : ControllerBase
{
    private readonly IMedicineService _medicineService;

    public MedicineController(IMedicineService medicineService)
    {
        _medicineService = medicineService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] Guid? categoryId, [FromQuery] bool? requires)
    {
        return await _medicineService.GetAll(categoryId, requires);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        return await _medicineService.GetById(id);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] MedicineDTO medicine)
    {
        return await _medicineService.Create(medicine);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] MedicineDTO medicine)
    {
        return await _medicineService.Update(id, medicine);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        return await _medicineService.Delete(id);
    }
}