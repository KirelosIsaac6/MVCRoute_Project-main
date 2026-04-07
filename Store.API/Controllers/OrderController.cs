using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Store.Data.Entities;
using Store.Services.HandleResponses;
using Store.Services.Services.OrderService;
using Store.Services.Services.OrderService.Dtos;
using System.Security.Claims;

namespace Store.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }
    
        [HttpPost("create-order")]
        public async Task<ActionResult<OrderResultDto>> CreateOrder([FromBody] OrderDto orderDto)
        {
            var result = await _orderService.CreateOrderAsync(orderDto);
            if (result == null)
                return BadRequest(new Response(400 , "Error while Creating Your Order"));
            return Ok(result);
        }


        [HttpGet("get-all-orders-for-user")]
        public async Task<ActionResult<IReadOnlyList<OrderResultDto>>> GetAllOrdersForUser()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var orders = await _orderService.GetAllOrderForUserAsync(email);
            return Ok(orders);
        }
        [HttpGet("get-order-by-id-for-user")]
        public async Task<ActionResult<OrderResultDto>> GetOrderByIdForUser([FromQuery] Guid id)
        {
            var buyerEmail = User.FindFirstValue(ClaimTypes.Email);
            var order  = await _orderService.GetOrderByIdAsync(id , buyerEmail);
            return Ok(order);
        }
        [HttpGet("get-all-delivery-methods")]
        public async Task<ActionResult<IReadOnlyList<DeliveryMethod>>> GetAllDeliveryMethods()
            => Ok(await _orderService.GetAllDeliveryMethodsAsync());
    }
}
