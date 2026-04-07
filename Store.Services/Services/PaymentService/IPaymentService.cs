using Store.Services.Services.BasketService.Dtos;
using Store.Services.Services.OrderService.Dtos;

namespace Store.Services.Services.PaymentService
{
    public interface IPaymentService
    {
        Task<CustomerBasketDto> CreateOrUpdatePaymentIntentForExistingOrder(CustomerBasketDto basket);
        Task<CustomerBasketDto> CreateOrUpdatePaymentIntentForNewOrder(string basketId);
        Task<OrderResultDto> UpdateOrderPaymentSucceeded(string paymentIntentId );
        Task<OrderResultDto> UpdateOrderPaymentFailed(string paymentIntentId);
    } 
}
