using Microsoft.AspNetCore.Mvc;
using OrderManagement.Api.Application.Interfaces;
using OrderManagement.Api.Application.DTOS;

namespace OrderManagement.Api.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrderControllers : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderControllers(IOrderService orderService) 
        {
            _orderService = orderService;
        }

        [HttpPost]
        public IActionResult CreateOrder([FromBody] CreateOrderRequest request)
        {
            if(request.TotalAmount <= 0)
            {
                return BadRequest("Total amount must be greater than zero");
            }

            var result = _orderService.CreateOrder(request);
            return Ok(result);
        }
    }
}
