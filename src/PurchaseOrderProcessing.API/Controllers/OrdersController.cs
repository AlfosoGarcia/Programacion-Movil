using Microsoft.AspNetCore.Mvc;
using PurchaseOrderProcessing.Application.DTOs.Orders;
using PurchaseOrderProcessing.Application.Interfaces;

namespace PurchaseOrderProcessing.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _service;

    public OrdersController(IOrderService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<OrderResponseDto>>> GetAll()
    {
        var orders = await _service.GetAllAsync();

        return Ok(orders);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderResponseDto>> GetById(
        int id)
    {
        var order = await _service.GetByIdAsync(id);

        if (order is null)
        {
            return NotFound(new
            {
                message = $"No se encontró la orden con ID {id}."
            });
        }

        return Ok(order);
    }

    [HttpPost]
    public async Task<ActionResult<OrderResponseDto>> Create(
        CreateOrderDto dto)
    {
        try
        {
            var order = await _service.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = order.Id },
                order);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }
}