using AutoMapper;
using Microsoft.Extensions.Configuration;
using Store.Data.Entities;
using Store.Data.Entities.OrderEntities;
using Store.Repositories.Interfaces;
using Store.Repositories.Specification.Order_Svc;
using Store.Services.Services.BasketService;
using Store.Services.Services.BasketService.Dtos;
using Store.Services.Services.OrderService.Dtos;
using Stripe;

namespace Store.Services.Services.PaymentService
{

    public class PaymentService : IPaymentService
    {
        private readonly IConfiguration _configuration;
        private readonly IBasketService _basketService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public PaymentService(
            IConfiguration configuration,
            IBasketService basketService,
            IUnitOfWork unitOfWork ,
            IMapper mapper)
        {
            _configuration = configuration;
            _basketService = basketService;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<CustomerBasketDto> CreateOrUpdatePaymentIntentForExistingOrder(CustomerBasketDto basket)
        {
            StripeConfiguration.ApiKey = _configuration["Stripe:SecretKey"];
            if(basket == null) 
                throw new Exception("Basket not found");

            // get delivery method from db
            // shippingPrice = deliveryMethod.Price;
            var deliveryMethod = await _unitOfWork.Repository<DeliveryMethod,int>().GetByIdAsync(basket.DeliveryMethodId.Value);
            var shippingPrice = deliveryMethod.Price;
            
            foreach(var item in basket.BasketItems)
            {
                // get product from db
                var product = await _unitOfWork.Repository<Data.Entities.Product,int>().GetByIdAsync(item.ProductId);
                if(item.Price != product.Price)
                {
                    item.Price = product.Price;
                }
            }

            var service = new PaymentIntentService();
            PaymentIntent paymentIntent;

            if(string.IsNullOrEmpty(basket.PaymentIntentId))
            {
                var options = new PaymentIntentCreateOptions
                {
                    Amount = (long)((basket.BasketItems.Sum(i => i.Quantity * i.Price) + shippingPrice) * 100),
                    Currency = "usd",
                    PaymentMethodTypes = new List<string> { "card" }
                };
                paymentIntent = await service.CreateAsync(options);
                basket.PaymentIntentId = paymentIntent.Id;
                basket.ClientSecret = paymentIntent.ClientSecret;
            }
            else
            {
                var options = new PaymentIntentUpdateOptions
                {
                    Amount = (long)((basket.BasketItems.Sum(i => i.Quantity * i.Price) + shippingPrice) * 100)
                };
                await service.UpdateAsync(basket.PaymentIntentId, options);
            }
            await _basketService.UpdateBasketAsync(basket);
            return basket;
        }

        public async Task<CustomerBasketDto> CreateOrUpdatePaymentIntentForNewOrder(string basketId)
        {
            StripeConfiguration.ApiKey = _configuration["Stripe:SecretKey"];

            var basket = await _basketService.GetBasketAsync(basketId);
            if (basket == null) 
                throw new Exception("Basket not found");

            // get delivery method from db  
            // shippingPrice = deliveryMethod.Price;
            var deliveryMethod = await _unitOfWork.Repository<DeliveryMethod, int>().GetByIdAsync(basket.DeliveryMethodId.Value);
            var shippingPrice = deliveryMethod.Price;

            foreach (var item in basket.BasketItems)
            {
                // get product from db
                var product = await _unitOfWork.Repository<Data.Entities.Product, int>().GetByIdAsync(item.ProductId);
                if (item.Price != product.Price)
                    item.Price = product.Price;
                
            }

            var service = new PaymentIntentService();
            PaymentIntent paymentIntent;

            if (string.IsNullOrEmpty(basket.PaymentIntentId))
            {
                var options = new PaymentIntentCreateOptions
                {
                    Amount = (long)((basket.BasketItems.Sum(i => i.Quantity * i.Price) + shippingPrice) * 100),
                    Currency = "usd",
                    PaymentMethodTypes = new List<string> { "card" }
                };
                paymentIntent = await service.CreateAsync(options);
                basket.PaymentIntentId = paymentIntent.Id;
                basket.ClientSecret = paymentIntent.ClientSecret;
            }
            else
            {
                var options = new PaymentIntentUpdateOptions
                {
                    Amount = (long)((basket.BasketItems.Sum(i => i.Quantity * i.Price) + shippingPrice) * 100)
                };
                await service.UpdateAsync(basket.PaymentIntentId, options);
            }
            await _basketService.UpdateBasketAsync(basket);
            return basket;
        }

        public async Task<OrderResultDto> UpdateOrderPaymentFailed(string paymentIntentId)
        {
            var spec = new OrderWithPaymentIntentSpecification(paymentIntentId);
            var order = await _unitOfWork.Repository<Order, Guid>().GetByIdWithSpecificationAsync(spec);
            if(order == null)
                throw new Exception("Order not found for payment intent: " + paymentIntentId);

            order.PaymentStatus = OrderPaymentStatus.failed;
            _unitOfWork.Repository<Order, Guid>().UpdateAsync(order);
            await _unitOfWork.CompleteAsync();

            var mappedOrder = _mapper.Map<OrderResultDto>(order);
            return mappedOrder;
        }

        public async Task<OrderResultDto> UpdateOrderPaymentSucceeded(string paymentIntentId)
        {
            var spec = new OrderWithPaymentIntentSpecification(paymentIntentId);
            var order = await _unitOfWork.Repository<Order, Guid>().GetByIdWithSpecificationAsync(spec);
            if (order == null)
                throw new Exception("Order not found for payment intent: " + paymentIntentId);

            order.PaymentStatus = OrderPaymentStatus.Received;
            _unitOfWork.Repository<Order, Guid>().UpdateAsync(order);
            await _unitOfWork.CompleteAsync();

            await _basketService.DeleteBasketAsync(order.BasketId);
            var mappedOrder = _mapper.Map<OrderResultDto>(order);
            return mappedOrder;
        }
    }
}
