using OrderManagement.Api.Application.DTOS;
using OrderManagement.Api.Application.Interfaces;
using OrderManagement.Api.Domain.Entities;

namespace OrderManagement.Api.Application.Services
{
    public class OrderService : IOrderService
    {
        public OrderResponse CreateOrder(CreateOrderRequest request)
        {
            var order = new Order
            {
                Id = new Random().Next(1, 1000),
                OrderNumber = $"ORD--{DateTime.UtcNow.Ticks}",
                TotalAmount = request.TotalAmount,
                Status = "CREATED"
            };

            return new OrderResponse
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                TotalAmount = order.TotalAmount,
                Status = order.Status
            };
        }
    }
}
