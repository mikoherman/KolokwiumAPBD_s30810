using Kolokwium.Entities;
using Kolokwium.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Kolokwium.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrdersController : ControllerBase
{
    private readonly IDbService _dbService;

    public OrdersController(IDbService dbService)
    {
        _dbService = dbService;
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetOrderInformationById([FromRoute] int id)
    {
        try
        {
            var res = await _dbService.GetOrderInformationById(id);
            if (res is not null)
                return Ok(res);
            return NotFound();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    public async Task<IActionResult> UpdateOrder([FromBody] Order order)
    {
        try
        {
            var res = _dbService.UpdateOrder(order);
            return NoContent();
        }
        catch(Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}

