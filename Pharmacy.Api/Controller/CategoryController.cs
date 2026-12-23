using Microsoft.AspNetCore.Mvc;
using Pharmacy.Api.Interfaces;
using Pharmacy.Data.DTO;

namespace Pharmacy.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoryController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return await _categoryService.GetAll();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        return await _categoryService.GetById(id);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CategoryDTO category)
    {
        return await _categoryService.Create(category);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] CategoryDTO category)
    {
        return await _categoryService.Update(id, category);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        return await _categoryService.Delete(id);
    }
}