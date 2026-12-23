using Microsoft.AspNetCore.Mvc;
using Pharmacy.Api.Interfaces;
using Pharmacy.Data.DTO;

namespace Pharmacy.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SupplierController : ControllerBase
{
    private readonly ISupplierService _supplierService;

    public SupplierController(ISupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return await _supplierService.GetAll();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        return await _supplierService.GetById(id);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SupplierDTO supplier)
    {
        return await _supplierService.Create(supplier);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] SupplierDTO supplier)
    {
        return await _supplierService.Update(id, supplier);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        return await _supplierService.Delete(id);
    }
}