using AutoMapper;
using Store.Data.Entities;
using Store.Data.Entities.OrderEntities;
using Store.Repositories.Interfaces;
using Store.Repositories.Specification.Order_Svc;
using Store.Services.Services.BasketService;
using Store.Services.Services.OrderService.Dtos;
using Store.Services.Services.PaymentService;

namespace Store.Services.Services.OrderService
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork; 
        private readonly IBasketService _basketService;
        private readonly IPaymentService _paymentService;
        private readonly IMapper _mapper;
        public OrderService(
            IUnitOfWork unitOfWork,
            IBasketService basketService,
            IPaymentService paymentService,
            IMapper mapper
            )
        {
            _unitOfWork = unitOfWork;
            _basketService = basketService;
            _paymentService = paymentService;
            _mapper = mapper;
        }
        public async Task<OrderResultDto> CreateOrderAsync(OrderDto input)
        {
            // Get Basket 
            var basket = await _basketService.GetBasketAsync(input.BasketId);
            if (basket == null)
                throw new Exception("Basket not Exist");

            // fill orderItems from basket items 
            var orderItems = new List<OrderItemDto>();

            foreach(var basketItem in basket.BasketItems)
            {
                // Get the product from the product repo
                var productItem = await _unitOfWork.Repository<Product, int>().GetByIdAsync(basketItem.ProductId);
                // Check if the product is exist
                if (productItem == null)
                    throw new Exception($"Product with Id : {basketItem.ProductId} Not Exist");

                var itemOrdered = new ProductItemOrdered
                {
                    ProductItemId = productItem.Id,
                    ProductName = productItem.Name,
                    PictureUrl = productItem.PictureUrl
                };

                var orderItem = new OrderItem
                {
                    Price = productItem.Price,
                    Quantity = basketItem.Quantity,
                    ItemOrdered = itemOrdered
                };

                var mappedOrderItem = _mapper.Map<OrderItemDto>(orderItem);
                orderItems.Add(mappedOrderItem);
            }

            // Get Delivery Method 
            var deliveryMethod = await _unitOfWork.Repository<DeliveryMethod, int>().GetByIdAsync(input.DeliveryMethodId);
            if (deliveryMethod == null)
                throw new Exception($"Delivery Method not provided");

            // calculate SubTotal
            var subTotal = orderItems.Sum(item => item.Quantity * item.Price);


            // To Do => check if order is exist 
            var spec = new OrderWithPaymentIntentSpecification(basket.PaymentIntentId);
            var existingOrder = await _unitOfWork.Repository<Order, Guid>().GetByIdWithSpecificationAsync(spec);
            if (existingOrder != null)
            {
                _unitOfWork.Repository<Order, Guid>().DeleteAsync(existingOrder);
                await _paymentService.CreateOrUpdatePaymentIntentForExistingOrder(basket);
            }
            else
            {
                await _paymentService.CreateOrUpdatePaymentIntentForNewOrder(basket.Id);
            }

            

            // Map Shipping Address
            var mappedShippedAddress = _mapper.Map<ShippingAddress>(input.ShippingAddress);

            // Map Order Items
            var mappedOrderItems = _mapper.Map<List<OrderItem>>(orderItems);

            // Create Order 
            var order = new Order
            {
                DeliveryMethodId = deliveryMethod.Id,
                ShippingAddress = mappedShippedAddress,
                BuyerEmail = input.BuyerEmail,
                OrderItems = mappedOrderItems,
                Subtotal = subTotal,
                BasketId = basket.Id,
                PaymentIntentId = basket.PaymentIntentId
            };

            await _unitOfWork.Repository<Order , Guid>().AddAsync(order);

            await _unitOfWork.CompleteAsync();

            var mappedOrder = _mapper.Map<OrderResultDto>(order);
            return mappedOrder;

        }

        public async Task<IReadOnlyList<DeliveryMethod>> GetAllDeliveryMethodsAsync()
            => await _unitOfWork.Repository<DeliveryMethod , int>().GetAllAsync();

        public async Task<IReadOnlyList<OrderResultDto>> GetAllOrderForUserAsync(string buyerEmail)
        {
            var specs = new OrderWithItemsSpecification(buyerEmail);
            var orders = await _unitOfWork.Repository<Order , Guid >().GetAllWithSpecificationAsync(specs);
            if(orders is { Count : <= 0})
                throw new Exception("No Orders Found for this User");

            var mappedOrders = _mapper.Map<List<OrderResultDto>>(orders);
            return mappedOrders;
        }

        public async Task<OrderResultDto> GetOrderByIdAsync(Guid id, string buyerEmail)
        {
            var specs = new OrderWithItemsSpecification(id , buyerEmail);
            var order = await _unitOfWork.Repository<Order , Guid>().GetByIdWithSpecificationAsync(specs);
            if(order == null)
                throw new Exception("No Order Found with this Id for this User");
            var mappedOrder = _mapper.Map<OrderResultDto>(order);
            return mappedOrder;
        }
    }
}
