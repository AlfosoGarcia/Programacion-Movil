using Microsoft.AspNetCore.Mvc;
using PurchaseOrderProcessing.Application.DTOs.Products;
using PurchaseOrderProcessing.Application.Interfaces;

namespace PurchaseOrderProcessing.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    public ProductsController(IProductService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductResponseDto>>> GetAll()
    {
        var products = await _service.GetAllAsync();

        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductResponseDto>> GetById(
        int id)
    {
        var product = await _service.GetByIdAsync(id);

        if (product is null)
            return NotFound(new
            {
                message = $"No se encontró el producto con ID {id}."
            });

        return Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<ProductResponseDto>> Create(
        CreateProductDto dto)
    {
        var product = await _service.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = product.Id },
            product);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProductResponseDto>> Update(
        int id,
        UpdateProductDto dto)
    {
        var product = await _service.UpdateAsync(id, dto);

        if (product is null)
            return NotFound(new
            {
                message = $"No se encontró el producto con ID {id}."
            });

        return Ok(product);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);

        if (!deleted)
            return NotFound(new
            {
                message = $"No se encontró el producto con ID {id}."
            });

        return NoContent();
    }
}