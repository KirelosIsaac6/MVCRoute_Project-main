using Store.Data.Entities;
using Store.Services.Services.OrderService.Dtos;

namespace Store.Services.Services.OrderService
{
    public interface IOrderService
    {
        Task<OrderResultDto> CreateOrderAsync(OrderDto input);
        Task<IReadOnlyList<OrderResultDto>> GetAllOrderForUserAsync(string buyerEmail);
        Task<OrderResultDto> GetOrderByIdAsync(Guid id , string buyerEmail);

        Task<IReadOnlyList<DeliveryMethod>> GetAllDeliveryMethodsAsync();
    }
}
