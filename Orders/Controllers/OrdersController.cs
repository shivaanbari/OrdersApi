using Microsoft.AspNetCore.Mvc;
using Orders.Application.DTOs;
using Orders.Domain.Enums;
using Orders.Interfaces;

namespace Orders.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _service;


        public OrdersController(IOrderService service)
        {
            _service = service;
        }


        [HttpPost]
        public async Task<IActionResult> Create(CreateOrderDto dto)
        {
            var id = await _service.CreateOrderAsync(dto);
            return Ok(new { OrderId = id });
        }


        [HttpGet("customer/{customerId}")]
        public async Task<IActionResult> GetByCustomer(int customerId)
        {
            return Ok(await _service.GetOrdersByCustomerAsync(customerId));
        }


        [HttpPut("{orderId}/status")]
        public async Task<IActionResult> ChangeStatus(int orderId, [FromQuery] OrderStatus status)
        {
            await _service.ChangeOrderStatusAsync(orderId, status);
            return NoContent();
        }
    }
}
