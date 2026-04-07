using Store.Data.Entities.OrderEntities;

namespace Store.Repositories.Specification.Order_Svc
{
    public class OrderWithPaymentIntentSpecification : BaseSpecification<Order>
    {
        public OrderWithPaymentIntentSpecification(string? paymentIntentId)
            : base(order => order.PaymentIntentId == paymentIntentId)
        {
            
        }
    }
}
