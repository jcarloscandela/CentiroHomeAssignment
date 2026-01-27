using CentiroHomeAssignment.Application.DTOs;
using CentiroHomeAssignment.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CentiroHomeAssignment.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // GET: api/Orders
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetAllOrders()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            return Ok(orders);
        }

        // GET: api/Orders/{orderNumber}
        [HttpGet("{orderNumber}")]
        public async Task<ActionResult<OrderDto>> GetOrderByNumber(string orderNumber)
        {
            var order = await _orderService.GetOrderByNumberAsync(orderNumber);
            
            if (order == null)
                return NotFound($"Order {orderNumber} not found");

            return Ok(order);
        }

        // GET: api/Orders/customer/{customerNumber}
        [HttpGet("customer/{customerNumber}")]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetOrdersByCustomer(string customerNumber)
        {
            var orders = await _orderService.GetOrdersByCustomerAsync(customerNumber);
            return Ok(orders);
        }

        // POST: api/Orders
        [HttpPost]
        public async Task<ActionResult<OrderDto>> CreateOrder([FromBody] CreateOrderDto createOrderDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdOrder = await _orderService.CreateOrderAsync(createOrderDto);

            if (createdOrder == null)
            {
                return BadRequest(new { errors = new[] { "Failed to create order. Order may already exist or validation failed." } });
            }

            return CreatedAtAction(nameof(GetOrderByNumber), new { orderNumber = createdOrder.OrderNumber }, createdOrder);
        }

        // PUT: api/Orders/{orderNumber}
        [HttpPut("{orderNumber}")]
        public async Task<IActionResult> UpdateOrder(string orderNumber, [FromBody] CreateOrderDto updateOrderDto)
        {
            if (orderNumber != updateOrderDto.OrderNumber)
                return BadRequest("Order number mismatch");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var success = await _orderService.UpdateOrderAsync(orderNumber, updateOrderDto);

            if (!success)
                return NotFound($"Order {orderNumber} not found or validation failed");

            return NoContent();
        }

        // DELETE: api/Orders/{orderNumber}
        [HttpDelete("{orderNumber}")]
        public async Task<IActionResult> DeleteOrder(string orderNumber)
        {
            var success = await _orderService.DeleteOrderAsync(orderNumber);

            if (success)
                return NoContent();

            return NotFound($"Order {orderNumber} not found");
        }
    }
}
