using OrderManagement.Api.Application.DTOS;

namespace OrderManagement.Api.Application.Interfaces
{
    public interface IOrderService
    {
        OrderResponse CreateOrder(CreateOrderRequest request);
    }
}
